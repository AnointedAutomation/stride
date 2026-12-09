// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;
using Xunit;

namespace Stride.Games.Tests;

public class GameSystemCollectionLifecycleTests
{
    [Fact]
    public void State_StartsAsNone()
    {
        var collection = new GameSystemCollection(new ServiceRegistry());

        Assert.Equal(GameSystemState.None, collection.State);
    }

    [Fact]
    public void Initialize_InitializesQueuedSystemsInAddOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));
        collection.Add(RecordingSystem.Create("C", log));

        collection.Initialize();

        Assert.Equal(new[] { "Initialize:A", "Initialize:B", "Initialize:C" }, log);
        Assert.Equal(GameSystemState.Initialized, collection.State);
    }

    [Fact]
    public void Initialize_Twice_Throws()
    {
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Initialize();

        Assert.Throws<InvalidOperationException>(() => collection.Initialize());

        Assert.Equal(GameSystemState.Initialized, collection.State);
    }

    [Fact]
    public void LoadContent_BeforeInitialize_Throws()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));

        Assert.Throws<InvalidOperationException>(() => collection.LoadContent());

        Assert.Equal(GameSystemState.None, collection.State);
        Assert.Empty(log);
    }

    [Fact]
    public void UnloadContent_BeforeLoadContent_Throws()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Initialize();
        log.Clear();

        Assert.Throws<InvalidOperationException>(() => collection.UnloadContent());

        Assert.Equal(GameSystemState.Initialized, collection.State);
        Assert.Empty(log);
    }

    [Fact]
    public void LoadContent_LoadsSystemsInAddOrderAndSetsState()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));
        collection.Initialize();
        log.Clear();

        collection.LoadContent();

        Assert.Equal(new[] { "LoadContent:A", "LoadContent:B" }, log);
        Assert.Equal(GameSystemState.ContentLoaded, collection.State);
    }

    [Fact]
    public void LoadContent_Twice_Throws()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Initialize();
        collection.LoadContent();
        log.Clear();

        Assert.Throws<InvalidOperationException>(() => collection.LoadContent());

        Assert.Empty(log);
        Assert.Equal(GameSystemState.ContentLoaded, collection.State);
    }

    [Fact]
    public void UnloadContent_UnloadsEachLoadedSystemOnceAndSetsState()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));
        collection.Initialize();
        collection.LoadContent();
        log.Clear();

        collection.UnloadContent();

        Assert.Equal(GameSystemState.Initialized, collection.State);
        Assert.Equal(new[] { "UnloadContent:A", "UnloadContent:B" }, log.OrderBy(e => e, StringComparer.Ordinal));

        log.Clear();
        collection.LoadContent();
        collection.UnloadContent();

        Assert.Equal(
            new[] { "LoadContent:A", "LoadContent:B", "UnloadContent:A", "UnloadContent:B" },
            log.OrderBy(e => e, StringComparer.Ordinal));
    }

    [Fact]
    public void AddSystem_AfterInitialize_InitializesImmediately()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Initialize();
        log.Clear();

        collection.Add(RecordingSystem.Create("A", log));

        Assert.Equal(new[] { "Initialize:A" }, log);
    }

    [Fact]
    public void AddSystem_AfterLoadContent_InitializesThenLoadsContent()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Initialize();
        collection.LoadContent();
        log.Clear();

        collection.Add(RecordingSystem.Create("A", log));

        Assert.Equal(new[] { "Initialize:A", "LoadContent:A" }, log);
    }

    [Fact]
    public void AddSystem_BeforeInitialize_DoesNotInitializeUntilInitialize()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));

        Assert.Empty(log);

        collection.Initialize();

        Assert.Equal(new[] { "Initialize:A" }, log);
    }

    [Fact]
    public void RemoveSystem_WhileContentLoaded_UnloadsItsContent()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        collection.Initialize();
        collection.LoadContent();
        log.Clear();

        Assert.True(collection.Remove(a));

        Assert.Equal(new[] { "UnloadContent:A" }, log);
    }

    [Fact]
    public void RemoveSystem_WhileOnlyInitialized_DoesNotUnloadContent()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        collection.Initialize();
        log.Clear();

        collection.Remove(a);

        Assert.Empty(log);
    }

    [Fact]
    public void RemoveSystem_BeforeInitialize_IsNeverInitialized()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        collection.Add(RecordingSystem.Create("B", log));

        collection.Remove(a);
        collection.Initialize();

        Assert.Equal(new[] { "Initialize:B" }, log);
    }

    [Fact]
    public void LoadContent_WhenOneSystemThrows_OnlySuccessfullyLoadedSystemsAreUnloaded()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        var b = RecordingSystem.Create("B", log);
        b.ThrowOnLoadContent = true;
        collection.Add(b);
        collection.Add(RecordingSystem.Create("C", log));
        collection.Initialize();
        log.Clear();

        Assert.Throws<InvalidOperationException>(() => collection.LoadContent());

        Assert.Equal(new[] { "LoadContent:A", "LoadContent:B" }, log);
        Assert.Equal(GameSystemState.ContentLoaded, collection.State);

        log.Clear();
        collection.UnloadContent();

        Assert.Equal(new[] { "UnloadContent:A" }, log);
        Assert.Equal(GameSystemState.Initialized, collection.State);
    }
}
