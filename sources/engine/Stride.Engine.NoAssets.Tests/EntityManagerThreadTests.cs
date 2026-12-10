// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Threading;
using Stride.Core;
using Xunit;

namespace Stride.Engine.Tests;

/// <summary>
/// Changing an entity of a scene, or one of its components, from a thread other than the one that owns the
/// <see cref="EntityManager"/>: the call throws an <see cref="InvalidOperationException"/> that names the entity and both
/// threads, and the entity and the manager stay as they were.
/// </summary>
public class EntityManagerThreadTests
{
    /// <summary>
    /// Proves that a component added on the thread that owns the manager is registered on the entity, so the check does
    /// not change what the owning thread can do.
    /// </summary>
    [Fact]
    public void AddComponentOnOwnerThreadWorks()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        var entity = new Entity("OwnerThreadEntity");
        manager.Add(entity);

        entity.Add(new ModelComponent());

        Assert.NotNull(entity.Get<ModelComponent>());
    }

    /// <summary>
    /// Proves that adding a component to a scene entity from another thread throws with the entity name and both thread
    /// ids, and that the component is not left on the entity.
    /// </summary>
    [Fact]
    public void AddComponentFromOtherThreadThrows()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        var entity = new Entity("OffThreadComponent");
        manager.Add(entity);
        var ownerThreadId = Environment.CurrentManagedThreadId;

        var otherThreadId = 0;
        var exception = RunOnOtherThread(() =>
        {
            otherThreadId = Environment.CurrentManagedThreadId;
            entity.Add(new ModelComponent());
        });

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Contains($"Entity '{entity.Name}'", exception.Message);
        Assert.Contains($"(thread {ownerThreadId})", exception.Message);
        Assert.Contains($"changed on thread {otherThreadId}.", exception.Message);
        Assert.Null(entity.Get<ModelComponent>());
    }

    /// <summary>
    /// Proves that removing a component of a scene entity from another thread throws and that the component stays on the
    /// entity, so the failed call leaves no half-removed component behind.
    /// </summary>
    [Fact]
    public void RemoveComponentFromOtherThreadThrows()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        var entity = new Entity("OffThreadComponentRemoval");
        manager.Add(entity);
        var component = new ModelComponent();
        entity.Add(component);

        var exception = RunOnOtherThread(() => entity.Remove(component));

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Same(component, entity.Get<ModelComponent>());
    }

    /// <summary>
    /// Proves that adding an entity to the manager from another thread throws and leaves the manager and the entity as
    /// they were, instead of half-adding the entity.
    /// </summary>
    [Fact]
    public void AddEntityFromOtherThreadThrows()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        var entity = new Entity("OffThreadAdd");
        var ownerThreadId = Environment.CurrentManagedThreadId;

        var otherThreadId = 0;
        var exception = RunOnOtherThread(() =>
        {
            otherThreadId = Environment.CurrentManagedThreadId;
            manager.Add(entity);
        });

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Contains($"Entity '{entity.Name}'", exception.Message);
        Assert.Contains($"(thread {ownerThreadId})", exception.Message);
        Assert.Contains($"changed on thread {otherThreadId}.", exception.Message);
        Assert.Equal(0, manager.Count);
        Assert.Null(entity.EntityManager);
    }

    /// <summary>
    /// Proves that removing an entity from the manager from another thread throws and leaves the entity in the manager,
    /// rather than removing it from the manager's collections while the processors still hold it.
    /// </summary>
    [Fact]
    public void RemoveEntityFromOtherThreadThrows()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        var entity = new Entity("OffThreadRemove");
        manager.Add(entity);

        var exception = RunOnOtherThread(() => manager.Remove(entity));

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Equal(1, manager.Count);
        Assert.Same(manager, entity.EntityManager);
    }

    /// <summary>
    /// Proves that an entity that is not in a scene accepts a component from any thread, since nothing owns it.
    /// </summary>
    [Fact]
    public void EntityOutsideSceneCanBeChangedFromOtherThread()
    {
        var entity = new Entity("OutsideScene");

        var exception = RunOnOtherThread(() => entity.Add(new ModelComponent()));

        Assert.Null(exception);
        Assert.NotNull(entity.Get<ModelComponent>());
    }

    /// <summary>
    /// Proves that resetting the manager from another thread throws with both thread ids and leaves its entities in
    /// place, since the reset frees the processors' state on the owning thread.
    /// </summary>
    [Fact]
    public void ResetFromOtherThreadThrows()
    {
        var manager = new TestEntityManager(new ServiceRegistry());
        manager.Add(new Entity("ResetTarget"));
        var ownerThreadId = Environment.CurrentManagedThreadId;

        var otherThreadId = 0;
        var exception = RunOnOtherThread(() =>
        {
            otherThreadId = Environment.CurrentManagedThreadId;
            manager.Reset();
        });

        Assert.IsType<InvalidOperationException>(exception);
        Assert.Contains($"(thread {ownerThreadId})", exception.Message);
        Assert.Contains($"reset on thread {otherThreadId}.", exception.Message);
        Assert.Equal(1, manager.Count);
    }

    /// <summary>
    /// Proves that a scene instance whose changes the caller serializes can hand ownership to the thread that changes it
    /// next, as the thumbnail generator does: that thread is then accepted and the first one is refused.
    /// </summary>
    [Fact]
    public void TakeOwnershipMovesTheSceneInstanceToTheCallingThread()
    {
        var scene = new SceneInstance(new ServiceRegistry(), new Scene());

        // The thread that created it owns it
        Assert.IsType<InvalidOperationException>(RunOnOtherThread(() => scene.Reset()));

        var newOwnerThreadId = 0;
        var exception = RunOnOtherThread(() =>
        {
            newOwnerThreadId = Environment.CurrentManagedThreadId;
            scene.TakeOwnership();
            scene.Reset();
        });

        Assert.Null(exception);
        var refused = RunOnOtherThread(() => scene.Reset());
        Assert.IsType<InvalidOperationException>(refused);
        Assert.Contains($"(thread {newOwnerThreadId})", refused.Message);
    }

    private static Exception RunOnOtherThread(Action action)
    {
        Exception exception = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                exception = e;
            }
        });
        thread.Start();
        thread.Join();
        return exception;
    }

    private sealed class TestEntityManager : EntityManager
    {
        public TestEntityManager(IServiceRegistry registry) : base(registry)
        {
        }
    }
}
