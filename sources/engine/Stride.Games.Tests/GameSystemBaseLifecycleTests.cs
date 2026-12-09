// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;
using Xunit;

namespace Stride.Games.Tests;

public class GameSystemBaseLifecycleTests
{
    [Fact]
    public void Constructor_NullRegistry_Throws()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => new RecordingSystem(null!, "A", new List<string>()));

        Assert.Equal("registry", ex.ParamName);
    }

    [Fact]
    public void Constructor_KeepsRegistryAndHasNoGameWhenNoneIsRegistered()
    {
        var registry = new ServiceRegistry();

        var system = new RecordingSystem(registry, "A", new List<string>());

        Assert.Same(registry, system.Services);
        Assert.Null(system.Game);
        Assert.Equal("RecordingSystem", system.Name);
        Assert.False(system.IsDisposed);
    }

    [Fact]
    public void LoadContent_WithoutRegisteredServices_LeavesContentAndGraphicsDeviceNull()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var system = RecordingSystem.Create("A", log);
        collection.Add(system);

        collection.Initialize();
        collection.LoadContent();

        Assert.Null(system.ExposedContent);
        Assert.Null(system.ExposedGraphicsDevice);
        Assert.Equal(new[] { "Initialize:A", "LoadContent:A" }, log);
    }

    [Fact]
    public void UnloadContent_IsCalledThroughTheCollectionAfterLoadContent()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var system = RecordingSystem.Create("A", log);
        collection.Add(system);
        collection.Initialize();
        collection.LoadContent();
        log.Clear();

        collection.UnloadContent();

        Assert.Equal(new[] { "UnloadContent:A" }, log);
    }

    [Fact]
    public void Dispose_RunsDestroyOnce()
    {
        var log = new List<string>();
        var system = new RecordingSystem("A", log);

        system.Dispose();
        system.Dispose();

        Assert.Equal(new[] { "Dispose:A" }, log);
        Assert.True(system.IsDisposed);
    }
}
