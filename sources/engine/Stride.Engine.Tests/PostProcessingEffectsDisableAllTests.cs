// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Reflection;
using System.Threading.Tasks;
using Xunit;

using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Graphics.Regression;
using Stride.Rendering;
using Stride.Rendering.Compositing;
using Stride.Rendering.Images;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using Stride.Rendering.ProceduralModels;

namespace Stride.Engine.Tests;

/// <summary>
/// <see cref="PostProcessingEffects.DisableAll"/>: it turns off the effects a user can see, and leaves the private
/// passes that the other effects need alone.
/// </summary>
public class PostProcessingEffectsDisableAllTests
{
    /// <summary>
    /// Proves that <see cref="PostProcessingEffects.DisableAll"/> keeps the private range passes enabled, which
    /// antialiasing draws through.
    /// </summary>
    [Fact]
    public void DisableAll_KeepsInternalRangePassesEnabled()
    {
        var postProcessing = new PostProcessingEffects();

        postProcessing.DisableAll();

        Assert.True(RangePass(postProcessing, "rangeCompress").Enabled);
        Assert.True(RangePass(postProcessing, "rangeDecompress").Enabled);
    }

    /// <summary>
    /// Proves that <see cref="PostProcessingEffects.DisableAll"/> still turns off every effect a user can enable.
    /// </summary>
    [Fact]
    public void DisableAll_DisablesUserEffects()
    {
        var postProcessing = new PostProcessingEffects();

        postProcessing.DisableAll();

        Assert.False(postProcessing.Bloom.Enabled);
        Assert.False(postProcessing.Antialiasing.Enabled);
        Assert.False(postProcessing.AmbientOcclusion.Enabled);
        Assert.False(postProcessing.DepthOfField.Enabled);
        Assert.False(postProcessing.LightStreak.Enabled);
        Assert.False(postProcessing.LensFlare.Enabled);
        Assert.False(postProcessing.Fog.Enabled);
        Assert.False(postProcessing.Outline.Enabled);
        Assert.False(postProcessing.LocalReflections.Enabled);
    }

    private static ImageEffectShader RangePass(PostProcessingEffects postProcessing, string fieldName)
    {
        var field = typeof(PostProcessingEffects).GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(field);
        return Assert.IsType<ImageEffectShader>(field.GetValue(postProcessing));
    }
}

/// <summary>
/// FXAA over the compositor of <see cref="GraphicsCompositorHelper.CreateDefault"/>: the anti-aliased frame keeps the
/// brightness of the same frame without it, because the range passes antialiasing draws through stay enabled.
/// </summary>
public class PostProcessingFxaaDefaultCompositorTest : EngineTestBase
{
    private const float PlaneLuma = 0.45f;

    private readonly bool antialiasing;
    private float luma = -1;

    public PostProcessingFxaaDefaultCompositorTest()
        : this(antialiasing: true)
    {
    }

    private PostProcessingFxaaDefaultCompositorTest(bool antialiasing)
    {
        this.antialiasing = antialiasing;

        GraphicsDeviceManager.PreferredGraphicsProfile = [GraphicsProfile.Level_10_0];
    }

    protected override async Task LoadContent()
    {
        await base.LoadContent();

        var compositor = GraphicsCompositorHelper.CreateDefault(enablePostEffects: true, camera: CameraComponent);
        SceneSystem.GraphicsCompositor = compositor;

        var postProcessing = (PostProcessingEffects)((ForwardRenderer)compositor.SingleView).PostEffects;
        postProcessing.Antialiasing.Enabled = antialiasing;

        // A mid gray plane that fills the view, emissive so that lighting does not change its brightness
        var material = Material.New(GraphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Emissive = new MaterialEmissiveMapFeature(new ComputeColor(new Color4(PlaneLuma, PlaneLuma, PlaneLuma, 1.0f))),
            },
        }, Content);
        var plane = new Entity
        {
            new ModelComponent(new ProceduralModelDescriptor(new PlaneProceduralModel { Size = new Vector2(20), MaterialInstance = { Material = material } }).GenerateModel(Services)),
        };
        plane.Transform.Position = new Vector3(0, 0, 3);
        plane.Transform.Rotation = Quaternion.RotationX(MathUtil.PiOverTwo);
        Scene.Entities.Add(plane);
    }

    protected override void RegisterTests()
    {
        base.RegisterTests();

        FrameGameSystem.Draw(2, () => luma = ReadLuma());
    }

    /// <summary>
    /// Proves that enabling FXAA on the default compositor keeps the frame as bright as it is without it, where the
    /// garbage frame of a disabled range pass would be much darker.
    /// </summary>
    [Fact]
    public void FxaaKeepsFrameBrightness()
    {
        var withoutAntialiasing = new PostProcessingFxaaDefaultCompositorTest(antialiasing: false);
        RunGameTest(withoutAntialiasing);
        var withAntialiasing = new PostProcessingFxaaDefaultCompositorTest(antialiasing: true);
        RunGameTest(withAntialiasing);

        Assert.True(withoutAntialiasing.luma > 0.2f, $"The frame without antialiasing has a mean luma of {withoutAntialiasing.luma}.");
        Assert.InRange(withAntialiasing.luma, withoutAntialiasing.luma - 0.05f, withoutAntialiasing.luma + 0.05f);
    }

    /// <summary>
    /// Gets the mean brightness of the rendered frame, in the range 0 to 1.
    /// </summary>
    private float ReadLuma()
    {
        using var image = GraphicsDevice.Presenter.BackBuffer.GetDataAsImage(GraphicsContext.CommandList);
        var pixels = image.PixelBuffer[0].GetPixels<Color>();
        var sum = 0f;
        foreach (var pixel in pixels)
        {
            sum += (pixel.R + pixel.G + pixel.B) / 3f;
        }
        return sum / pixels.Length / 255f;
    }
}
