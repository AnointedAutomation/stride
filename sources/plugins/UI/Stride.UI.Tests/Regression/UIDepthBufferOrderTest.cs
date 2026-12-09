// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Threading.Tasks;

using Xunit;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Extensions;
using Stride.Games;
using Stride.Graphics;
using Stride.Graphics.GeometricPrimitives;
using Stride.Rendering;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using Stride.UI.Controls;

namespace Stride.UI.Tests.Regression
{
    /// <summary>
    /// Draws a full-screen UI and an in-scene UI over an opaque cube, in both entity orders, and checks that the cube
    /// still hides the in-scene UI: it must depth-test against the scene depth buffer, not the full-screen UI's own.
    /// </summary>
    public class UIDepthBufferOrderTest : UITestGameBase
    {
        private static readonly Color CubeColor = Color.Lime;

        private bool pixelChecked;

        /// <summary>
        /// Gets whether the full-screen UI entity is added to the scene before the in-scene UI entity.
        /// </summary>
        public bool FullScreenFirst { get; init; }

        protected override async Task LoadContent()
        {
            await base.LoadContent();

            // A camera at the origin, looking down -Z.
            var camera = new TestUICamera(Services.GetSafeServiceAs<SceneSystem>().GraphicsCompositor) { Yaw = 0, Pitch = 0, Position = Vector3.Zero, MoveSpeed = 100 };
            CameraComponent = camera.Camera;
            Script.Add(camera);

            // An opaque cube at z = -5 covers the center of the screen and writes the scene depth buffer.
            var material = Material.New(GraphicsDevice, new MaterialDescriptor
            {
                Attributes = { Emissive = new MaterialEmissiveMapFeature(new ComputeColor(CubeColor)) },
            });
            var cube = new Entity
            {
                new ModelComponent
                {
                    Model = new Model
                    {
                        new Mesh { Draw = GeometricPrimitive.Cube.New(GraphicsDevice, 4.0f).ToMeshDraw() },
                        new MaterialInstance(material),
                    },
                },
            };
            cube.Transform.Position = new Vector3(0, 0, -5);
            Scene.Entities.Add(cube);

            // The full-screen UI stays in the top-left corner, away from the center of the screen.
            var fullScreenUI = new Entity
            {
                new UIComponent
                {
                    IsFullScreen = true,
                    Resolution = new Vector3(1000, 600, 500),
                    Page = new UIPage
                    {
                        RootElement = new Border
                        {
                            BackgroundColor = Color.Blue,
                            Width = 100,
                            Height = 100,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            VerticalAlignment = VerticalAlignment.Top,
                        },
                    },
                },
            };

            // The red in-scene UI is behind the cube, which must hide at least its center.
            var inSceneUI = new Entity
            {
                new UIComponent
                {
                    IsFullScreen = false,
                    IsBillboard = false,
                    Resolution = new Vector3(1000, 600, 500),
                    Size = new Vector3(10),
                    Page = new UIPage { RootElement = new Border { BackgroundColor = Color.Red } },
                },
            };
            inSceneUI.Transform.Position = new Vector3(0, 0, -10);

            if (FullScreenFirst)
            {
                Scene.Entities.Add(fullScreenUI);
                Scene.Entities.Add(inSceneUI);
            }
            else
            {
                Scene.Entities.Add(inSceneUI);
                Scene.Entities.Add(fullScreenUI);
            }
        }

        protected override void RegisterTests()
        {
            base.RegisterTests();

            // Keeps the game alive long enough for the UI to be laid out and drawn before the assertions run.
            FrameGameSystem.Draw(2, () => { });
        }

        protected override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            if (pixelChecked || FrameGameSystem.CurrentFrame < 1)
                return;
            pixelChecked = true;

            using var image = GraphicsDevice.Presenter.BackBuffer.GetDataAsImage(GraphicsContext.CommandList);
            var pixelBuffer = image.PixelBuffer[0];
            var center = pixelBuffer.GetPixel<Color>(pixelBuffer.Width / 2, pixelBuffer.Height / 2);

            Assert.True(
                Math.Abs(center.R - CubeColor.R) <= 8 && Math.Abs(center.G - CubeColor.G) <= 8 && Math.Abs(center.B - CubeColor.B) <= 8,
                $"The center pixel is {center}, expected the cube color {CubeColor}: the in-scene UI drew over the cube instead of depth-testing against the scene depth buffer.");
        }

        /// <summary>
        /// Proves that an in-scene UI drawn after a full-screen UI still depth-tests against the scene depth buffer,
        /// so the opaque geometry in front of it hides it.
        /// </summary>
        [Fact]
        public void FullScreenUIBeforeInSceneUI_SceneGeometryStillOccludesInSceneUI()
        {
            RunGameTest(new UIDepthBufferOrderTest { FullScreenFirst = true });
        }

        /// <summary>
        /// Proves that an in-scene UI drawn before a full-screen UI keeps depth-testing against the scene depth buffer,
        /// so the opaque geometry in front of it hides it.
        /// </summary>
        [Fact]
        public void InSceneUIBeforeFullScreenUI_SceneGeometryStillOccludesInSceneUI()
        {
            RunGameTest(new UIDepthBufferOrderTest { FullScreenFirst = false });
        }
    }
}
