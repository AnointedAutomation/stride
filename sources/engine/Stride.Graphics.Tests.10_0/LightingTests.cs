// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Graphics;
using Stride.Graphics.Regression;
using Stride.Rendering.Compositing;
using Stride.Rendering.Lights;

namespace Stride.Graphics.Tests
{
    /// <summary>
    /// Test lighting and shadows.
    /// </summary>
    public class LightingTests : GameTestBase
    {
        public Action<LightingTests> SetupLighting { get; set; }

        public bool AmbientLight { get; set; } = true;

        public bool PointLight { get; set; }

        public bool PointLightShadowCubeMap { get; set; }

        public bool PointLightShadowParaboloid { get; set; }

        public bool SpotLight { get; set; }

        public bool SpotLightShadow { get; set; }

        public bool DirectionalLight { get; set; }

        public bool DirectionalLightShadowOneCascade { get; set; }

        public bool DirectionalLightShadowOneCascade2 { get; set; }

        public bool DirectionalLightShadowFourCascades { get; set; }

        public bool DirectionalLightShadowOneCascadePCF { get; set; }

        public bool Skybox { get; set; }

        public bool SkyboxRotated { get; set; }

        /// <summary>
        /// Gets or sets the frame at which the test takes its screenshot.
        /// </summary>
        public int ScreenshotFrame { get; set; }

        public LightingTests()
        {
            GraphicsDeviceManager.PreferredGraphicsProfile = new[] { GraphicsProfile.Level_10_0 };
        }

        protected override void PrepareContext()
        {
            base.PrepareContext();

            // Override initial scene
            SceneSystem.InitialSceneUrl = "LightingTests/LightingScene";
        }

        protected override async Task LoadContent()
        {
            await base.LoadContent();

            // Load default graphics compositor
            SceneSystem.GraphicsCompositor = Content.Load<GraphicsCompositor>("GraphicsCompositor");

            // Setup camera script
            var camera = SceneSystem.SceneInstance.First(x => x.Name == "Camera");
            if (camera != null)
            {
                var cameraScript = new FpsTestCamera();
                camera.Add(cameraScript);
            }

            SetupLighting?.Invoke(this);

            // Setup lights
            SceneSystem.SceneInstance.First(x => x.Name == nameof(AmbientLight)).Get<LightComponent>().Enabled = AmbientLight;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(PointLight)).Get<LightComponent>().Enabled = PointLight;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(PointLightShadowCubeMap)).Get<LightComponent>().Enabled = PointLightShadowCubeMap;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(PointLightShadowParaboloid)).Get<LightComponent>().Enabled = PointLightShadowParaboloid;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(SpotLight)).Get<LightComponent>().Enabled = SpotLight;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(SpotLightShadow)).Get<LightComponent>().Enabled = SpotLightShadow;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(DirectionalLight)).Get<LightComponent>().Enabled = DirectionalLight;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(DirectionalLightShadowOneCascade)).Get<LightComponent>().Enabled = DirectionalLightShadowOneCascade;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(DirectionalLightShadowOneCascade2)).Get<LightComponent>().Enabled = DirectionalLightShadowOneCascade2;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(DirectionalLightShadowFourCascades)).Get<LightComponent>().Enabled = DirectionalLightShadowFourCascades;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(DirectionalLightShadowOneCascadePCF)).Get<LightComponent>().Enabled = DirectionalLightShadowOneCascadePCF;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(Skybox)).Get<LightComponent>().Enabled = Skybox;
            SceneSystem.SceneInstance.First(x => x.Name == nameof(SkyboxRotated)).Get<LightComponent>().Enabled = SkyboxRotated;
        }

        protected override void RegisterTests()
        {
            base.RegisterTests();

            FrameGameSystem.TakeScreenshot(ScreenshotFrame);
        }

        [Fact]
        public void SceneNoLighting()
        {
            RunGameTest(new LightingTests { AmbientLight = false, TestName = nameof(SceneNoLighting) });
        }

        [Fact]
        public void SceneAmbientLight()
        {
            RunGameTest(new LightingTests { TestName = nameof(SceneAmbientLight) });
        }

        [Fact]
        public void ScenePointLight()
        {
            RunGameTest(new LightingTests { PointLight = true, TestName = nameof(ScenePointLight) });
        }

        [Fact]
        public void ScenePointLightShadowCubeMap()
        {
            RunGameTest(new LightingTests { PointLightShadowCubeMap = true, TestName = nameof(ScenePointLightShadowCubeMap) });
        }

        [Fact]
        public void ScenePointLightShadowParaboloid()
        {
            RunGameTest(new LightingTests { PointLightShadowParaboloid = true, TestName = nameof(ScenePointLightShadowParaboloid) });
        }

        [Fact]
        public void SceneSpotLight()
        {
            RunGameTest(new LightingTests { SpotLight = true, TestName = nameof(SceneSpotLight) });
        }

        [Fact]
        public void SceneSpotLightShadow()
        {
            RunGameTest(new LightingTests { SpotLightShadow = true, TestName = nameof(SceneSpotLightShadow) });
        }

        [Fact]
        public void SceneDirectionalLight()
        {
            RunGameTest(new LightingTests { DirectionalLight = true, TestName = nameof(SceneDirectionalLight) });
        }

        [Fact]
        public void SceneDirectionalLightShadowOneCascade()
        {
            RunGameTest(new LightingTests { DirectionalLightShadowOneCascade = true, TestName = nameof(SceneDirectionalLightShadowOneCascade) });
        }

        [Fact]
        public void SceneTwoDirectionalLightShadowOneCascade()
        {
            RunGameTest(new LightingTests { DirectionalLightShadowOneCascade = true, DirectionalLightShadowOneCascade2 = true, TestName = nameof(SceneTwoDirectionalLightShadowOneCascade) });
        }

        [Fact]
        public void SceneDirectionalLightShadowOneFourCascade()
        {
            RunGameTest(new LightingTests { DirectionalLightShadowOneCascade = true, DirectionalLightShadowFourCascades = true, TestName = nameof(SceneDirectionalLightShadowOneFourCascade) });
        }

        [Fact]
        public void SceneDirectionalLightShadowOneCascadePCF()
        {
            RunGameTest(new LightingTests { DirectionalLightShadowOneCascadePCF = true, TestName = nameof(SceneDirectionalLightShadowOneCascadePCF) });
        }

        [Fact]
        public void SceneDirectionalLightShadowFourCascades()
        {
            RunGameTest(new LightingTests { DirectionalLightShadowFourCascades = true, TestName = nameof(SceneDirectionalLightShadowFourCascades) });
        }

        [Fact]
        public void SceneSkybox()
        {
            RunGameTest(new LightingTests { Skybox = true, TestName = nameof(SceneSkybox) });
        }

        [Fact]
        public void SceneSkyboxRotated()
        {
            RunGameTest(new LightingTests { SkyboxRotated = true, TestName = nameof(SceneSkyboxRotated) });
        }

        [Fact]
        public void SceneSkyboxMultiple()
        {
            RunGameTest(new LightingTests { Skybox = true, SkyboxRotated = true, TestName = nameof(SceneSkyboxMultiple) });
        }

        /// <summary>
        /// Proves that a spot light with a PCF shadow map does not blacken geometry that lies in the light's own
        /// plane: there the shadow-space w is 0, so the shadow factor has to be 1 instead of a NaN.
        /// </summary>
        [Fact]
        public void SceneSpotLightShadowOnLightPlane()
        {
            const string testName = nameof(SceneSpotLightShadowOnLightPlane);
            var game = new LightingTests
            {
                SpotLightShadow = true,
                TestName = testName,
                SetupLighting = PlaceCubeFaceInLightPlane,
                // The effects need a few frames to compile, so the screenshot waits for the frame the test reads back.
                ScreenshotFrame = 3,
            };

            var blackPixels = -1;
            var faceRectangle = default(Rectangle);
            game.Script.AddTask(async () =>
            {
                // Let the effects compile and the shadow map render before reading the frame back.
                for (var i = 0; i < 3; i++)
                    await game.Script.NextFrame();

                blackPixels = CountBlackPixelsOnCubeFace(game, out faceRectangle);
            });

            RunGameTest(game, testName);

            // The ambient light alone keeps the face visible, so a pure black pixel is the NaN of a division by w = 0.
            Assert.True(blackPixels == 0, $"{blackPixels} black pixel(s) on the cube face that lies in the light's plane ({faceRectangle})");
        }

        private static void PlaceCubeFaceInLightPlane(LightingTests game)
        {
            var scene = game.SceneSystem.SceneInstance;

            // The cube model is one unit large and centered on its transform, so its front face lies at z = 3.5.
            scene.First(x => x.Name == "Cube").Transform.Position = new Vector3(-1, 0.5f, 3.0f);

            // The light looks along -Z from the plane of that face: every pixel of the face has a shadow-space w of 0.
            var lightEntity = scene.First(x => x.Name == nameof(SpotLightShadow));
            lightEntity.Transform.Position = new Vector3(-1, 0.5f, 3.5f);
            lightEntity.Transform.Rotation = Quaternion.Identity;

            var shadow = ((LightSpot)lightEntity.Get<LightComponent>().Type).Shadow;
            shadow.Filter = new LightShadowMapFilterTypePcf { FilterSize = LightShadowMapFilterTypePcfSize.Filter5x5 };
            // The default normal offset would move the face out of the light's plane and hide the w = 0 case.
            shadow.BiasParameters.NormalOffsetScale = 0;
        }

        /// <summary>
        /// Counts the pure black pixels inside the screen rectangle covered by the front face of the cube, which lies
        /// in the light's plane. Pixels outside that face may be black for a legitimate reason, so they are ignored.
        /// </summary>
        private static int CountBlackPixelsOnCubeFace(LightingTests game, out Rectangle faceRectangle)
        {
            var scene = game.SceneSystem.SceneInstance;
            var camera = scene.First(x => x.Name == "Camera").Get<CameraComponent>();
            var cube = scene.First(x => x.Name == "Cube");

            using var image = game.GraphicsDevice.Presenter.BackBuffer.GetDataAsImage(game.GraphicsContext.CommandList);
            var width = image.Description.Width;
            var height = image.Description.Height;

            // Project the four corners of the front face of the unit cube, which the test places in the light's plane.
            var transform = cube.Transform;
            var halfExtent = transform.Scale * 0.5f;
            var min = new Vector2(float.MaxValue);
            var max = new Vector2(float.MinValue);
            for (var corner = 0; corner < 4; corner++)
            {
                var world = transform.Position + new Vector3(
                    (corner & 1) == 0 ? -halfExtent.X : halfExtent.X,
                    (corner & 2) == 0 ? -halfExtent.Y : halfExtent.Y,
                    halfExtent.Z);
                var clip = Vector4.Transform(new Vector4(world, 1.0f), camera.ViewProjectionMatrix);
                var screen = new Vector2(
                    (clip.X / clip.W * 0.5f + 0.5f) * width,
                    (0.5f - clip.Y / clip.W * 0.5f) * height);
                min = Vector2.Min(min, screen);
                max = Vector2.Max(max, screen);
            }

            // Stay one pixel inside the outline, where the face blends with the background.
            var left = Math.Clamp((int)MathF.Ceiling(min.X) + 1, 0, width - 1);
            var top = Math.Clamp((int)MathF.Ceiling(min.Y) + 1, 0, height - 1);
            var right = Math.Clamp((int)MathF.Floor(max.X) - 1, 0, width - 1);
            var bottom = Math.Clamp((int)MathF.Floor(max.Y) - 1, 0, height - 1);

            faceRectangle = new Rectangle(left, top, right - left + 1, bottom - top + 1);

            var pixels = image.PixelBuffer[0].GetPixels<Color>();
            var black = 0;
            for (var y = top; y <= bottom; y++)
            {
                for (var x = left; x <= right; x++)
                {
                    var pixel = pixels[y * width + x];
                    if (pixel.R == 0 && pixel.G == 0 && pixel.B == 0)
                        black++;
                }
            }
            return black;
        }

    }
}
