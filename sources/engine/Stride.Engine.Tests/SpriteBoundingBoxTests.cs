// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Rendering.Sprites;
using Xunit;

namespace Stride.Engine.Tests
{
    /// <summary>
    /// Tests that the culling box of a <see cref="RenderSprite"/> covers the quad the renderer draws.
    /// </summary>
    public class SpriteBoundingBoxTests
    {
        private const float Tolerance = 1e-5f;

        /// <summary>
        /// Proves that a sprite with its pivot in the middle keeps the box the default one, on the entity position.
        /// </summary>
        [Fact]
        public void CenteredPivot_BoxMatchesQuad()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 50));

            renderSprite.CalculateBoundingBox();

            AssertBox(renderSprite.BoundingBox, new Vector3(-1, -0.5f, 0), new Vector3(1, 0.5f, 0));
        }

        /// <summary>
        /// Proves that a bottom pivot moves the box up by half the sprite height, so the box covers the drawn quad.
        /// </summary>
        [Fact]
        public void BottomPivot_BoxFollowsQuad()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 100));

            renderSprite.CalculateBoundingBox();

            AssertBox(renderSprite.BoundingBox, new Vector3(-1, 0, 0), new Vector3(1, 1, 0));
        }

        /// <summary>
        /// Proves that the box applies the pivot offset in the space of a scaled and translated world matrix.
        /// </summary>
        [Fact]
        public void BottomPivot_ScaledAndTranslated()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 100));
            renderSprite.WorldMatrix = Matrix.Scaling(2.0f) * Matrix.Translation(10, 0, 0);

            renderSprite.CalculateBoundingBox();

            AssertBox(renderSprite.BoundingBox, new Vector3(8, 0, 0), new Vector3(12, 2, 0));
        }

        /// <summary>
        /// Proves that a rotated 90 sprite uses the swapped pivot offset, so the box is not centered on the entity position.
        /// </summary>
        [Fact]
        public void Rotated90_UsesSwappedOffset()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 100));
            renderSprite.Sprite.Orientation = ImageOrientation.Rotated90;

            renderSprite.CalculateBoundingBox();

            // The corners of the quad the renderer draws for this sprite
            var centerOffset = RenderSprite.GetCenterOffset(renderSprite.Sprite);
            var quadCenter = renderSprite.WorldMatrix.TranslationVector
                - (centerOffset.X * (Vector3)renderSprite.WorldMatrix.Row1 + centerOffset.Y * (Vector3)renderSprite.WorldMatrix.Row2);
            var halfSize = new Vector3(Math.Abs(renderSprite.Sprite.Size.X) / 2, Math.Abs(renderSprite.Sprite.Size.Y) / 2, 0);
            AssertVector(quadCenter, renderSprite.BoundingBox.Center);
            AssertBox(renderSprite.BoundingBox, quadCenter - halfSize, quadCenter + halfSize);
            Assert.NotEqual(Vector3.Zero, renderSprite.BoundingBox.Center);
        }

        /// <summary>
        /// Proves that a change of <see cref="Sprite.Center"/> alone recomputes the box.
        /// </summary>
        [Fact]
        public void CenterChangeAlone_RecomputesBox()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 50));
            renderSprite.CalculateBoundingBox();
            AssertBox(renderSprite.BoundingBox, new Vector3(-1, -0.5f, 0), new Vector3(1, 0.5f, 0));

            renderSprite.Sprite.Center = new Vector2(100, 100);
            renderSprite.CalculateBoundingBox();

            AssertBox(renderSprite.BoundingBox, new Vector3(-1, 0, 0), new Vector3(1, 1, 0));
        }

        /// <summary>
        /// Proves that moving the pivot moves the box but leaves the sort position on the entity position, so the draw order stays the same.
        /// </summary>
        [Fact]
        public void PivotOffset_KeepsSortPosition()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 50));
            renderSprite.CalculateBoundingBox();
            var sortPosition = renderSprite.SortPosition;

            renderSprite.Sprite.Center = new Vector2(100, 100);
            renderSprite.CalculateBoundingBox();

            AssertVector(Vector3.Zero, sortPosition);
            AssertVector(sortPosition, renderSprite.SortPosition);
            Assert.NotEqual(Vector3.Zero, renderSprite.BoundingBox.Center);
        }

        /// <summary>
        /// Proves that the billboard box grows by the length of the pivot offset, since the quad turns toward the camera.
        /// </summary>
        [Fact]
        public void BillboardBottomPivot_BoxCoversOffset()
        {
            var renderSprite = CreateRenderSprite(new Vector2(100, 100));
            renderSprite.SpriteType = SpriteType.Billboard;

            renderSprite.CalculateBoundingBox();

            var expectedHalfSize = (float)Math.Sqrt(1.25) + 0.5f;
            Assert.Equal(expectedHalfSize, renderSprite.BoundingBox.Maximum.X, Tolerance);
            Assert.Equal(-expectedHalfSize, renderSprite.BoundingBox.Minimum.X, Tolerance);
        }

        private static RenderSprite CreateRenderSprite(Vector2 center)
        {
            return new RenderSprite
            {
                Sprite = new Sprite
                {
                    Region = new RectangleF(0, 0, 200, 100),
                    Center = center,
                },
                WorldMatrix = Matrix.Identity,
                SpriteType = SpriteType.Sprite,
            };
        }

        private static void AssertBox(BoundingBoxExt box, Vector3 expectedMinimum, Vector3 expectedMaximum)
        {
            AssertVector(expectedMinimum, box.Minimum);
            AssertVector(expectedMaximum, box.Maximum);
        }

        private static void AssertVector(Vector3 expected, Vector3 actual)
        {
            Assert.Equal(expected.X, actual.X, Tolerance);
            Assert.Equal(expected.Y, actual.Y, Tolerance);
            Assert.Equal(expected.Z, actual.Z, Tolerance);
        }
    }
}
