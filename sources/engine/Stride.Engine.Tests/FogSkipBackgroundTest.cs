// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Xunit;

using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Graphics.Regression;
using Stride.Rendering;
using Stride.Rendering.Images;

namespace Stride.Engine.Tests;

/// <summary>
/// Checks that <see cref="Fog.SkipBackground"/> can leave a sky drawn as a mesh unfogged, through
/// <see cref="Fog.BackgroundDistance"/>.
/// </summary>
public class FogSkipBackgroundTest : GameTestBase
{
    private const int TextureSize = 4;
    private const float NearPlane = 0.1f;
    private const float FarPlane = 2400f;

    // A 2000 m sky dome under a 2400 m far plane writes a depth just below the cleared 1.0.
    private const float SkyMeshDepth = 0.99999f;

    /// <summary>
    /// Proves that with SkipBackground a sky mesh at or beyond BackgroundDistance is not fogged, instead of
    /// taking the fog color like any other surface.
    /// </summary>
    [SkippableFact]
    public void SkipBackground_SkyMeshBeyondBackgroundDistance_NotFogged()
    {
        var pixel = RunFog(SkyMeshDepth, skipBackground: true, backgroundDistance: 1000f);

        AssertRed(pixel);
    }

    /// <summary>
    /// Proves that with SkipBackground the default BackgroundDistance still skips pixels at the cleared depth.
    /// </summary>
    [SkippableFact]
    public void SkipBackground_ClearedDepth_NotFogged()
    {
        var pixel = RunFog(1f, skipBackground: true);

        AssertRed(pixel);
    }

    /// <summary>
    /// Proves that the default BackgroundDistance keeps today's behaviour: a sky mesh is fogged like any other
    /// surface when SkipBackground is on and the user did not move the background closer.
    /// </summary>
    [SkippableFact]
    public void SkipBackground_DefaultDistance_SkyMeshStillFogged()
    {
        var pixel = RunFog(SkyMeshDepth, skipBackground: true);

        AssertWhite(pixel);
    }

    /// <summary>
    /// Proves that BackgroundDistance only applies to background pixels: with SkipBackground off a sky mesh keeps
    /// being fogged even when it is beyond the background distance.
    /// </summary>
    [SkippableFact]
    public void SkipBackground_Off_Fogs()
    {
        var pixel = RunFog(SkyMeshDepth, skipBackground: false, backgroundDistance: 1000f);

        AssertWhite(pixel);
    }

    /// <summary>
    /// Proves that a background distance that is NaN or not above zero is rejected instead of disabling the cutoff
    /// or skipping every pixel.
    /// </summary>
    [Theory]
    [InlineData(float.NaN)]
    [InlineData(0f)]
    [InlineData(-1f)]
    public void BackgroundDistance_Invalid_Throws(float backgroundDistance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fog { BackgroundDistance = backgroundDistance });
    }

    /// <summary>
    /// Draws the fog effect over a red texture with the given depth, and returns the resulting pixel.
    /// </summary>
    private Color4 RunFog(float depthValue, bool skipBackground, float backgroundDistance = float.PositiveInfinity)
    {
        var pixel = new Color4(9f, 9f, 9f, 9f);
        PerformDrawTest((game, context) => pixel = DrawFog(game, context, depthValue, skipBackground, backgroundDistance), takeSnapshot: false);
        return pixel;
    }

    /// <summary>
    /// Runs the fog effect over a red texture cleared with the given depth.
    /// </summary>
    private static Color4 DrawFog(GameTestBase game, RenderDrawContext context, float depthValue, bool skipBackground, float backgroundDistance)
    {
        var device = game.GraphicsDevice;
        var commandList = context.CommandList;

        using var color = Texture.New2D(device, TextureSize, TextureSize, PixelFormat.R32G32B32A32_Float, TextureFlags.RenderTarget | TextureFlags.ShaderResource);
        using var depth = Texture.New2D(device, TextureSize, TextureSize, PixelFormat.D32_Float, TextureFlags.DepthStencil | TextureFlags.ShaderResource);
        using var output = Texture.New2D(device, TextureSize, TextureSize, PixelFormat.R32G32B32A32_Float, TextureFlags.RenderTarget | TextureFlags.ShaderResource);

        commandList.Clear(color, new Color4(1f, 0f, 0f, 1f));
        commandList.Clear(depth, DepthStencilClearOptions.DepthBuffer, depthValue);
        commandList.ResourceBarrierTransition(depth, BarrierLayout.ShaderResource);

        using var fog = new Fog
        {
            Density = 1f,
            FogStart = 0f,
            Color = new Color3(1f),
            SkipBackground = skipBackground,
            BackgroundDistance = backgroundDistance,
        };
        fog.SetColorDepthInput(color, depth, NearPlane, FarPlane);
        fog.SetOutput(output);
        fog.Draw(context);

        return output.GetData<Color4>(commandList)[0];
    }

    private static void AssertRed(Color4 pixel)
    {
        Assert.Equal(1f, pixel.R, 3);
        Assert.Equal(0f, pixel.G, 3);
        Assert.Equal(0f, pixel.B, 3);
    }

    private static void AssertWhite(Color4 pixel)
    {
        Assert.Equal(1f, pixel.R, 3);
        Assert.Equal(1f, pixel.G, 3);
        Assert.Equal(1f, pixel.B, 3);
    }
}
