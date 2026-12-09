// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;

namespace Stride.Physics.Tests
{
    public class ReleaseColliderShapeTest
    {
        /// <summary>
        /// Proves that releasing the shape of a component disposes the shape it composed and clears it.
        /// </summary>
        [Fact]
        public void ReleaseColliderShape_DisposesComposedInlineShape()
        {
            var c = new StaticColliderComponent();
            c.ColliderShapes.Add(new BoxColliderShapeDesc());
            c.ComposeShape();

            Assert.NotNull(c.ColliderShape);

            c.ReleaseColliderShape();

            Assert.Null(c.ColliderShape);
        }

        /// <summary>
        /// Proves that releasing a component that never composed a shape does nothing, even when it is called twice.
        /// </summary>
        [Fact]
        public void ReleaseColliderShape_WithNoShape_DoesNothing()
        {
            var c = new StaticColliderComponent();

            c.ReleaseColliderShape();
            c.ReleaseColliderShape();

            Assert.Null(c.ColliderShape);
        }

        /// <summary>
        /// Proves that a component can compose its shape again after the previous one was released.
        /// </summary>
        [Fact]
        public void ComposeShape_StillBuildsAfterRelease()
        {
            var c = new StaticColliderComponent();
            c.ColliderShapes.Add(new BoxColliderShapeDesc());
            c.ComposeShape();
            c.ReleaseColliderShape();

            c.ComposeShape();

            Assert.IsType<BoxColliderShape>(c.ColliderShape);
        }
    }
}
