// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Mathematics;
using Stride.Engine;
using Xunit;

namespace Stride.Physics.Tests
{
    public class RemoveUnattachedRigidbodyTest : GameTest
    {
        public RemoveUnattachedRigidbodyTest() : base(nameof(RemoveUnattachedRigidbodyTest))
        {
        }

        /// <summary>
        /// Proves that removing an entity whose rigidbody has no collider shape, and so never attached to Bullet, throws nothing.
        /// </summary>
        [Fact]
        public void RemovingEntityWithShapelessRigidbodyAndStaticCollider_DoesNotThrow()
        {
            var game = new RemoveUnattachedRigidbodyTest();
            game.Script.AddTask(async () =>
            {
                game.ScreenShotAutomationEnabled = false;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var entity = CreateEntityWithShapelessRigidbody(out var staticCollider);
                game.SceneSystem.SceneInstance.RootScene.Entities.Add(entity);

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                entity.Scene = null;

                // Physics handles the removal at its next update, which threw before the fix
                await game.Script.NextFrame();
                await game.Script.NextFrame();
                await game.Script.NextFrame();

                Assert.Empty(staticCollider.Collisions);

                game.Exit();
            });
            RunGameTest(game);
        }

        /// <summary>
        /// Proves that removing only the shapeless rigidbody component leaves the sibling static collider in the simulation.
        /// </summary>
        [Fact]
        public void RemovingShapelessRigidbodyComponent_DoesNotThrow()
        {
            var game = new RemoveUnattachedRigidbodyTest();
            game.Script.AddTask(async () =>
            {
                game.ScreenShotAutomationEnabled = false;

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                var entity = CreateEntityWithShapelessRigidbody(out var staticCollider);
                game.SceneSystem.SceneInstance.RootScene.Entities.Add(entity);

                await game.Script.NextFrame();
                await game.Script.NextFrame();

                entity.Remove<RigidbodyComponent>();

                // Physics handles the removal at its next update, which threw before the fix
                await game.Script.NextFrame();
                await game.Script.NextFrame();
                await game.Script.NextFrame();

                Assert.NotNull(entity.Scene);
                Assert.Empty(staticCollider.Collisions);

                // The static collider is still in the simulation: a ray from above hits its box at the origin
                var hit = staticCollider.Simulation.Raycast(new Vector3(0.0f, 2.0f, 0.0f), new Vector3(0.0f, -2.0f, 0.0f));
                Assert.True(hit.Succeeded);
                Assert.Same(staticCollider, hit.Collider);

                game.Exit();
            });
            RunGameTest(game);
        }

        private static Entity CreateEntityWithShapelessRigidbody(out StaticColliderComponent staticCollider)
        {
            var entity = new Entity();

            // No collider shape, so this rigidbody logs an error at attach and never enters the simulation
            entity.GetOrCreate<RigidbodyComponent>();

            staticCollider = new StaticColliderComponent
            {
                ColliderShape = new BoxColliderShape(false, new Vector3(0.8f, 0.1f, 0.8f)),
            };
            entity.Add(staticCollider);

            return entity;
        }
    }
}
