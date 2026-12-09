// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Graphics;

namespace Stride.Rendering.Images 
{
    /// <summary>
    /// A fog filter.
    /// </summary>
    [DataContract("Fog")]
    public class Fog : ImageEffect 
    {
        private readonly ImageEffectShader fogFilter;
        private Texture depthTexture;
        private float zMin, zMax;
        private float backgroundDistance = float.PositiveInfinity;

        /// <summary>
        /// Initializes a new instance of the <see cref="Fog"/> class.
        /// </summary>
        public Fog()
            : this("FogEffect") 
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Fog"/> class.
        /// </summary>
        /// <param name="shaderName">Name of the fog shader.</param>
        public Fog(string shaderName) : base(shaderName) 
        {
            if (shaderName == null) throw new ArgumentNullException("fogFilterName");
            fogFilter = new ImageEffectShader(shaderName);
        }

        [DataMember(10)]
        public float Density { get; set; } = 0.1f;

        [DataMember(20)]
        public Color3 Color { get; set; } = new Color3(1.0f);

        [DataMember(30)]
        public float FogStart { get; set; } = 10f;

        /// <summary>
        /// Gets or sets whether the background is left unfogged. A pixel counts as background when its depth is
        /// still the cleared value, or when its view distance is at or beyond <see cref="BackgroundDistance"/>.
        /// </summary>
        [DataMember(40)]
        public bool SkipBackground { get; set; } = false;

        /// <summary>
        /// With <see cref="SkipBackground"/>, pixels at or beyond this view distance in meters are treated as
        /// background and not fogged. Set it just inside your sky mesh radius.
        /// </summary>
        [DataMember(50)]
        public float BackgroundDistance
        {
            get => backgroundDistance;
            set
            {
                // NaN and non-positive distances would make the cutoff skip every pixel.
                if (!(value > 0))
                    throw new ArgumentOutOfRangeException(nameof(value), value, "The background distance must be greater than zero.");
                backgroundDistance = value;
            }
        }

        protected override void InitializeCore() 
        {
            base.InitializeCore();
            ToLoadAndUnload(fogFilter);
        }

        /// <summary>
        /// Provides a color buffer and a depth buffer to apply the fog to.
        /// </summary>
        /// <param name="colorBuffer">A color buffer to process.</param>
        /// <param name="depthBuffer">The depth buffer corresponding to the color buffer provided.</param>
        /// <param name="zMin">The near depth value.</param>
        /// <param name="zMax">The far depth value.</param>
        public void SetColorDepthInput(Texture colorBuffer, Texture depthBuffer, float zMin, float zMax) 
        {
            SetInput(0, colorBuffer);
            depthTexture = depthBuffer;
            this.zMin = zMin;
            this.zMax = zMax;
        }

        protected override void SetDefaultParameters() 
        {
            Color = new Color3(1.0f);
            Density = 0.1f;
            base.SetDefaultParameters();
        }

        protected override void DrawCore(RenderDrawContext context) 
        {
            Texture color = GetInput(0);
            Texture output = GetOutput(0);
            if (color == null || output == null || depthTexture == null) 
            {
                return;
            }

            fogFilter.Parameters.Set(FogEffectKeys.FogColor, Color);
            fogFilter.Parameters.Set(FogEffectKeys.Density, Density);
            fogFilter.Parameters.Set(FogEffectKeys.DepthTexture, depthTexture);
            fogFilter.Parameters.Set(FogEffectKeys.zFar, zMax);
            fogFilter.Parameters.Set(FogEffectKeys.zNear, zMin);
            fogFilter.Parameters.Set(FogEffectKeys.FogStart, FogStart);
            fogFilter.Parameters.Set(FogEffectKeys.skipBG, SkipBackground);
            fogFilter.Parameters.Set(FogEffectKeys.BackgroundDistance, BackgroundDistance);

            fogFilter.SetInput(0, color);
            fogFilter.SetOutput(output);
            ((RendererBase)fogFilter).Draw(context);
        }
    }
}
