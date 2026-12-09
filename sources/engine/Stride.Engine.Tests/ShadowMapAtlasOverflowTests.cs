// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Generic;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Lights;
using Stride.Rendering.Shadows;
using Xunit;

namespace Stride.Engine.Tests;

/// <summary>
/// A shadow map that does not fit in the single shadow atlas is not registered for its light, so consumers never read null shader data.
/// </summary>
public class ShadowMapAtlasOverflowTests : IDisposable
{
    private readonly GraphicsDevice graphicsDevice = GraphicsDevice.New(DeviceCreationFlags.Debug);
    private readonly RenderContext context;

    public ShadowMapAtlasOverflowTests()
    {
        var services = new ServiceRegistry();
        services.AddService<IGraphicsDeviceService>(new GraphicsDeviceServiceLocal(graphicsDevice));
        services.AddService(new EffectSystem(services));
        services.AddService(new GraphicsContext(graphicsDevice));
        context = RenderContext.GetShared(services);
        context.RenderSystem = new RenderSystem();
        context.RenderSystem.Initialize(context);
        context.VisibilityGroup = new VisibilityGroup(context.RenderSystem);
    }

    public void Dispose()
    {
        context.VisibilityGroup.Dispose();
        graphicsDevice.Dispose();
    }

    /// <summary>
    /// Proves that a light whose shadow map does not fit the atlas has no shadow map, and that every shadow map left has its atlas and shader data.
    /// </summary>
    [Fact]
    public void LightThatDoesNotFitHasNoShadowMap()
    {
        var (view, lights) = CreatePointLights(4);
        var shadowMapRenderer = CreateShadowMapRenderer();
        shadowMapRenderer.RenderViewsWithShadows.Add(view);
        var viewLightData = new ForwardLightingRenderFeature.RenderViewLightData();
        viewLightData.VisibleLightsWithShadows.AddRange(lights);

        shadowMapRenderer.Collect(context, new Dictionary<RenderView, ForwardLightingRenderFeature.RenderViewLightData> { [view] = viewLightData });

        // The atlas holds one XLarge cube map, so the other lights overflow
        Assert.Contains(lights, light => shadowMapRenderer.FindShadowMap(view, light) == null);
        foreach (var light in lights)
        {
            var shadowMap = shadowMapRenderer.FindShadowMap(view, light);
            if (shadowMap == null)
                continue;

            Assert.NotNull(shadowMap.Atlas);
            Assert.NotNull(shadowMap.ShaderData);
        }
    }

    /// <summary>
    /// Proves that reusing a pooled shadow map texture from an earlier frame clears its shader data.
    /// </summary>
    [Fact]
    public void PooledShadowMapTextureResetsShaderData()
    {
        var (view, lights) = CreatePointLights(1);
        var renderer = new LightPointShadowMapRendererCubeMap { ShadowCasterRenderStage = new RenderStage("ShadowMapCaster", "ShadowMapCaster") };
        var light = (LightPoint)lights[0].Type;

        var firstTexture = renderer.CreateShadowMapTexture(view, lights[0], light, 1024);
        firstTexture.ShaderData = new TestShaderData();

        renderer.Reset(context);
        var pooledTexture = renderer.CreateShadowMapTexture(view, lights[0], light, 1024);

        Assert.Same(firstTexture, pooledTexture);
        Assert.Null(pooledTexture.ShaderData);
    }

    private ShadowMapRenderer CreateShadowMapRenderer()
    {
        var shadowMapRenderer = new ShadowMapRenderer { RenderSystem = context.RenderSystem };
        shadowMapRenderer.Renderers.Add(new LightPointShadowMapRendererCubeMap { ShadowCasterRenderStage = new RenderStage("ShadowMapCaster", "ShadowMapCaster") });
        return shadowMapRenderer;
    }

    private (RenderView View, RenderLight[] Lights) CreatePointLights(int count)
    {
        var view = new RenderView
        {
            ViewProjection = Matrix.Identity,
            ViewSize = new Vector2(1024, 1024),
        };
        // Mark the view as collected, so Collect keeps the distances below instead of culling an empty visibility group
        context.VisibilityGroup.TryCollect(view);
        view.MinimumDistance = 1.0f;
        view.MaximumDistance = 100.0f;

        var lights = new RenderLight[count];
        for (var i = 0; i < count; i++)
        {
            var pointLight = new LightPoint
            {
                // Wider than the camera distance, so the light covers the whole view and gets the largest shadow map
                Radius = 10.0f,
                Shadow = new LightPointShadowMap
                {
                    Enabled = true,
                    Size = LightShadowMapSize.XLarge,
                    Type = LightPointShadowMapType.CubeMap,
                },
            };
            lights[i] = new RenderLight { Type = pointLight };
        }

        return (view, lights);
    }

    private sealed class TestShaderData : ILightShadowMapShaderData
    {
    }
}
