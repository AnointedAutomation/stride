// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Numerics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using Stride.BepuPhysics.Definitions;
using Stride.BepuPhysics.Definitions.Colliders;
using Xunit;
using NRigidPose = BepuPhysics.RigidPose;

namespace Stride.BepuPhysics.Tests
{
    /// <summary>
    /// Tests where a <see cref="ConvexHullCollider"/> puts its hull in a compound shape.
    /// </summary>
    public class ConvexHullColliderPoseTests
    {
        private const float Tolerance = 1e-5f;

        // A wedge whose center of mass is not at its local origin
        private static readonly Vector3[] WedgePoints =
        [
            new(0, 0, 0),
            new(2, 0, 0),
            new(0, 2, 0),
            new(0, 0, 1),
            new(2, 0, 1),
            new(0, 2, 1),
        ];

        private static readonly uint[] WedgeIndices =
        [
            0, 2, 1,
            3, 4, 5,
            0, 3, 5, 0, 5, 2,
            0, 1, 4, 0, 4, 3,
            1, 2, 5, 1, 5, 4,
        ];

        /// <summary>
        /// Proves that without rotation the child pose is the collider position plus the hull center of mass, so the shape sits on its points.
        /// </summary>
        [Fact]
        public void IdentityRotation_PutsHullAtCenter()
        {
            AssertChildPose(Quaternion.Identity);
        }

        /// <summary>
        /// Proves that the recentering offset is rotated by the child orientation, so a rotated hull still sits on its points.
        /// </summary>
        [Theory]
        [InlineData(0f, 1f, 0f, 90f)]
        [InlineData(0f, 1f, 0f, 180f)]
        [InlineData(1f, 0f, 0f, 90f)]
        public void Rotation_RotatesCenterOffset(float axisX, float axisY, float axisZ, float degrees)
        {
            var orientation = Quaternion.CreateFromAxisAngle(Vector3.Normalize(new Vector3(axisX, axisY, axisZ)), MathF.PI / 180f * degrees);

            AssertChildPose(orientation);
        }

        private static void AssertChildPose(Quaternion orientation)
        {
            BufferPool pool = new BufferPool();
            Shapes shapes = new Shapes(pool, 4);
            CompoundBuilder builder = new CompoundBuilder(pool, shapes, 4);
            try
            {
                var collider = new ConvexHullCollider
                {
                    Hull = CreateWedgeHull(),
                    Mass = 1f,
                };
                var localPose = new NRigidPose(new Vector3(1, 2, 3), orientation);

                collider.AddToCompoundBuilder(null!, pool, ref builder, localPose);

                // The hull shape is recentered on its center of mass, so the child pose must put that center back where the points are
                new ConvexHull(WedgePoints, pool, out var center);

                Assert.Equal(1, builder.Children.Count);
                var childPose = builder.Children[0].LocalPose;
                AssertVector(localPose.Position + Vector3.Transform(center, orientation), childPose.Position);
                AssertQuaternion(orientation, childPose.Orientation);
            }
            finally
            {
                builder.Dispose();
                shapes.Dispose();
                pool.Clear();
            }
        }

        private static DecomposedHulls CreateWedgeHull()
        {
            var points = new Stride.Core.Mathematics.Vector3[WedgePoints.Length];
            for (int i = 0; i < WedgePoints.Length; i++)
                points[i] = new Stride.Core.Mathematics.Vector3(WedgePoints[i].X, WedgePoints[i].Y, WedgePoints[i].Z);

            return new DecomposedHulls(new[] { new DecomposedHulls.DecomposedMesh(new[] { new DecomposedHulls.Hull(points, WedgeIndices) }) });
        }

        private static void AssertVector(Vector3 expected, Vector3 actual)
        {
            Assert.Equal(expected.X, actual.X, Tolerance);
            Assert.Equal(expected.Y, actual.Y, Tolerance);
            Assert.Equal(expected.Z, actual.Z, Tolerance);
        }

        private static void AssertQuaternion(Quaternion expected, Quaternion actual)
        {
            Assert.Equal(expected.X, actual.X, Tolerance);
            Assert.Equal(expected.Y, actual.Y, Tolerance);
            Assert.Equal(expected.Z, actual.Z, Tolerance);
            Assert.Equal(expected.W, actual.W, Tolerance);
        }
    }
}
