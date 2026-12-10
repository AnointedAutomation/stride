// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Linq;
using Stride.Core.Mathematics;
using Stride.Engine;
using Xunit;

namespace Stride.Physics.Tests
{
    public class DebugShapeOffsetTest : GameTest
    {
        public DebugShapeOffsetTest() : base(nameof(SendCollisionEndedWhenEntityIsRemovedTest))
        {
        }

        /// <summary>
        /// Proves that the debug shape of a static collider with a shape offset keeps its position when
        /// <see cref="PhysicsComponent.UpdatePhysicsTransformation"/> runs on an entity that did not move.
        /// </summary>
        [Fact]
        public void StaticCollider_UpdatePhysicsTransformation_KeepsDebugShapePosition()
        {
            var game = new DebugShapeOffsetTest();
            game.Script.AddTask(async () =>
            {
                game.ScreenShotAutomationEnabled = false;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var rootScene = game.SceneSystem.SceneInstance.RootScene;
                var simulation = rootScene.Entities.First(ent => ent.Name == "Cube").Get<PhysicsComponent>().Simulation;

                var entity = new Entity();
                entity.Add(new StaticColliderComponent
                {
                    ColliderShapes = { new SphereColliderShapeDesc { Radius = 0.5f, LocalOffset = new Vector3(1, 0, 0) } },
                });
                rootScene.Entities.Add(entity);

                simulation.ColliderShapesRendering = true;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var component = entity.Get<StaticColliderComponent>();
                Assert.NotNull(component.DebugEntity);

                var before = GetDebugShapePosition(component);
                Assert.Equal(1f, before.X, 3);

                component.UpdatePhysicsTransformation();

                await game.Script.NextFrame();

                var after = GetDebugShapePosition(component);
                Assert.True((after - before).Length() < 1e-4f, $"The debug shape moved from {before} to {after}.");
                Assert.Equal(1f, after.X, 3);

                game.Exit();
            });
            RunGameTest(game);
        }

        /// <summary>
        /// Proves that the debug shape of a kinematic rigidbody with a shape offset keeps its position when
        /// <see cref="PhysicsComponent.UpdatePhysicsTransformation"/> runs: the rigidbody debug child has no offset of its own.
        /// </summary>
        [Fact]
        public void Rigidbody_UpdatePhysicsTransformation_KeepsDebugShapePosition()
        {
            var game = new DebugShapeOffsetTest();
            game.Script.AddTask(async () =>
            {
                game.ScreenShotAutomationEnabled = false;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var rootScene = game.SceneSystem.SceneInstance.RootScene;
                var simulation = rootScene.Entities.First(ent => ent.Name == "Cube").Get<PhysicsComponent>().Simulation;

                var entity = new Entity();
                entity.Add(new RigidbodyComponent
                {
                    IsKinematic = true,
                    ColliderShapes = { new SphereColliderShapeDesc { Radius = 0.5f, LocalOffset = new Vector3(1, 0, 0) } },
                });
                rootScene.Entities.Add(entity);

                simulation.ColliderShapesRendering = true;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var component = entity.Get<RigidbodyComponent>();
                Assert.NotNull(component.DebugEntity);

                // A rigidbody's debug shape is placed by the physics updates: sync it once for the baseline
                component.UpdatePhysicsTransformation();
                await game.Script.NextFrame();

                var before = GetDebugShapePosition(component);
                Assert.Equal(1f, before.X, 3);

                component.UpdatePhysicsTransformation();

                await game.Script.NextFrame();

                var after = GetDebugShapePosition(component);
                Assert.True((after - before).Length() < 1e-4f, $"The debug shape moved from {before} to {after}.");
                Assert.Equal(1f, after.X, 3);

                game.Exit();
            });
            RunGameTest(game);
        }

        private static Vector3 GetDebugShapePosition(PhysicsComponent component)
        {
            var debugShape = component.DebugEntity.GetChild(0);
            debugShape.Transform.UpdateWorldMatrix();
            return debugShape.Transform.WorldMatrix.TranslationVector;
        }
    }
}
