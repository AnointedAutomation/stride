// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Graphics;

namespace Stride.Rendering.Sprites
{
    public enum SpriteSampler
    {
        [Display("Point (Nearest)")]
        PointClamp,

        [Display("Linear")]
        LinearClamp,

        [Display("Anisotropic")]
        AnisotropicClamp,

        // Note These values are left out on purpose, but can be included if needed
        //PointWrap,
        //LinearWrap,
        //AnisotropicWrap,
    }
    public enum SpriteBlend
    {
        ///<userdoc>No blending, the sprite is drawn as-is.</userdoc>
        None,

        ///<userdoc>Use alpha blending if the sprite has transparent pixels, disable the blending otherwise.</userdoc>
        Auto,

        /// <userdoc>Use the alpha component for blending the source and sprite.</userdoc>
        [Display("Alpha blend")]
        AlphaBlend,

        /// <userdoc>The sprite color is added to the source without using the alpha.</userdoc>
        [Display("Additive blend")]
        AdditiveBlend,

        ///<userdoc>Do not render the colors of the sprite. Renders only the depth to the stencil buffer.</userdoc>
        [Display("No color")]
        NoColor,
    }

    public class RenderSprite : RenderObject
    {
        // Cached states
        private Matrix lastWorldMatrix;
        private Vector2 lastHalfSpriteSize;
        private Vector2 lastCenterOffset;
        private SpriteType lastSpriteType;

        public Matrix WorldMatrix;
        public float RotationEulerZ;

        public Sprite Sprite;
        public SpriteType SpriteType;
        public bool IgnoreDepth;
        public SpriteSampler Sampler;
        public SpriteBlend BlendMode;
        public SwizzleMode Swizzle;
        public bool IsAlphaCutoff;
        public bool PremultipliedAlpha;
        public Color4 Color;

        /// <summary>
        /// Gets the entity position, which the pivot offset does not move, so that the offset does not change the draw order.
        /// </summary>
        public override Vector3 SortPosition => WorldMatrix.TranslationVector;

        internal void CalculateBoundingBox()
        {
            // update the sprite bounding box
            var halfSpriteSize = Sprite?.Size / 2 ?? Vector2.Zero;
            Vector2 centerOffset;
            if (Sprite == null)
            {
                centerOffset = Vector2.Zero;
            }
            else
            {
                centerOffset = GetCenterOffset(Sprite);
            }

            // Only calculate if we've changed...
            if (lastWorldMatrix != WorldMatrix || lastHalfSpriteSize != halfSpriteSize || lastCenterOffset != centerOffset || lastSpriteType != SpriteType)
            {
                Vector3 halfBoxSize;
                var boxWorldPosition = WorldMatrix.TranslationVector;

                if (SpriteType == SpriteType.Billboard)
                {
                    // Make a gross estimation here as we don't have access to the camera view matrix
                    // TODO: move this code or grant camera view matrix access to this processor
                    var maxScale = Math.Max(WorldMatrix.Row1.Length(), Math.Max(WorldMatrix.Row2.Length(), WorldMatrix.Row3.Length()));
                    halfBoxSize = maxScale * (halfSpriteSize.Length() + centerOffset.Length()) * Vector3.One;
                }
                else
                {
                    // The renderer moves the quad by the pivot offset, so the box moves with it
                    boxWorldPosition -= centerOffset.X * (Vector3)WorldMatrix.Row1 + centerOffset.Y * (Vector3)WorldMatrix.Row2;

                    halfBoxSize = new Vector3(
                        Math.Abs(WorldMatrix.M11 * halfSpriteSize.X) + Math.Abs(WorldMatrix.M21 * halfSpriteSize.Y),
                        Math.Abs(WorldMatrix.M12 * halfSpriteSize.X) + Math.Abs(WorldMatrix.M22 * halfSpriteSize.Y),
                        Math.Abs(WorldMatrix.M13 * halfSpriteSize.X) + Math.Abs(WorldMatrix.M23 * halfSpriteSize.Y));
                }

                // Update bounding box
                BoundingBox = new BoundingBoxExt(boxWorldPosition - halfBoxSize, boxWorldPosition + halfBoxSize);

                // Save current state for next check
                lastWorldMatrix = WorldMatrix;
                lastHalfSpriteSize = halfSpriteSize;
                lastCenterOffset = centerOffset;
                lastSpriteType = SpriteType;
            }
        }

        /// <summary>
        /// Gets the offset of the sprite quad in world units, which comes from the pivot <see cref="Sprite.Center"/>.
        /// </summary>
        internal static Vector2 GetCenterOffset(Sprite sprite)
        {
            // calculate normalized position of the center of the sprite (takes into account the possible rotation of the image)
            var region = sprite.Region;
            var normalizedCenter = new Vector2(sprite.Center.X / region.Width - 0.5f, 0.5f - sprite.Center.Y / region.Height);
            if (sprite.Orientation == ImageOrientation.Rotated90)
            {
                var oldCenterX = normalizedCenter.X;
                normalizedCenter.X = -normalizedCenter.Y;
                normalizedCenter.Y = oldCenterX;
            }
            return Vector2.Modulate(normalizedCenter, sprite.SizeInternal);
        }
    }
}
