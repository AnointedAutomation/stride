// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.NextGen;
using Stride.Games;
using Stride.Graphics.Regression;
using Stride.Rendering.Lights;

namespace Stride.Graphics.Tests
{
    public class TestLightShaftsShadowAtlasOverflow : GraphicTestGameBase
    {
        public TestLightShaftsShadowAtlasOverflow()
        {
            GraphicsDeviceManager.PreferredGraphicsProfile = new[] { GraphicsProfile.Level_10_0 };
            GraphicsDeviceManager.SynchronizeWithVerticalRetrace = false;
        }

        protected override void PrepareContext()
        {
            base.PrepareContext();

            SceneSystem.InitialGraphicsCompositorUrl = "LightShafts/GraphicsCompositor";
            SceneSystem.InitialSceneUrl = "LightShafts/Scene";
        }

        protected override async Task LoadContent()
        {
            await base.LoadContent();

            // Every shadow asks for the largest map, so the atlas cannot hold them all
            foreach (var light in SceneSystem.SceneInstance.SelectMany(entity => entity.GetAll<LightComponent>()))
            {
                if (light.Type is IDirectLight directLight)
                {
                    directLight.Shadow.Enabled = true;
                    directLight.Shadow.Size = LightShadowMapSize.XLarge;
                }
            }
        }

        protected override void RegisterTests()
        {
            base.RegisterTests();

            // Three frames are enough for the full atlas to be collected and the light shafts to draw from it
            FrameGameSystem.Draw(1, () => { });
            FrameGameSystem.Draw(2, () => { });
            FrameGameSystem.Draw(3, () => { });
        }

        /// <summary>
        /// Runs the light shafts scene with a shadow atlas that cannot hold every shadow, and expects no crash.
        /// </summary>
        [Fact]
        public void RunLightShaftsWithFullShadowAtlas()
        {
            RunGameTest(new TestLightShaftsShadowAtlasOverflow());
        }
    }
}
