// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;
using Xunit;

namespace Stride.Games.Tests;

public class GameSystemCollectionDisposalTests
{
    /// <summary>Proves that Dispose disposes the systems in reverse add order.</summary>
    [Fact]
    public void Dispose_DisposesSystemsInReverseAddOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));
        collection.Add(RecordingSystem.Create("C", log));

        collection.Dispose();

        Assert.Equal(new[] { "Dispose:C", "Dispose:B", "Dispose:A" }, log);
    }

    /// <summary>Proves that Dispose follows the add order, not UpdateOrder or DrawOrder.</summary>
    [Fact]
    public void Dispose_OrderIgnoresUpdateAndDrawOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log, updateOrder: 3, drawOrder: 1));
        collection.Add(RecordingSystem.Create("B", log, updateOrder: 1, drawOrder: 3));
        collection.Add(RecordingSystem.Create("C", log, updateOrder: 2, drawOrder: 2));

        collection.Dispose();

        Assert.Equal(new[] { "Dispose:C", "Dispose:B", "Dispose:A" }, log);
    }

    /// <summary>Proves that Dispose marks every system as disposed.</summary>
    [Fact]
    public void Dispose_MarksEverySystemAsDisposed()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        var b = RecordingSystem.Create("B", log);
        collection.Add(a);
        collection.Add(b);

        collection.Dispose();

        Assert.True(a.IsDisposed);
        Assert.True(b.IsDisposed);
    }

    /// <summary>Proves that a second Dispose does not dispose the systems again.</summary>
    [Fact]
    public void Dispose_CalledTwice_DisposesEachSystemOnce()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));

        collection.Dispose();
        collection.Dispose();

        Assert.Equal(new[] { "Dispose:B", "Dispose:A" }, log);
    }

    /// <summary>Proves that Dispose does not dispose a system that is already disposed.</summary>
    [Fact]
    public void Dispose_SkipsSystemThatWasAlreadyDisposed()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        var b = RecordingSystem.Create("B", log);
        collection.Add(a);
        collection.Add(b);

        a.Dispose();
        log.Clear();
        collection.Dispose();

        Assert.Equal(new[] { "Dispose:B" }, log);
    }

    /// <summary>Proves that Dispose on an empty collection does not throw.</summary>
    [Fact]
    public void Dispose_EmptyCollection_DoesNotThrow()
    {
        var collection = new GameSystemCollection(new ServiceRegistry());

        collection.Dispose();

        Assert.Equal(0, collection.Count);
    }

    /// <summary>Proves that each system is disposed before the resources it owns.</summary>
    [Fact]
    public void Dispose_DisposesResourcesOwnedByEachSystemAfterTheSystemItself()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log);
        a.OwnDisposable("A1");
        a.OwnDisposable("A2");
        var b = RecordingSystem.Create("B", log);
        b.OwnDisposable("B1");
        collection.Add(a);
        collection.Add(b);

        collection.Dispose();

        Assert.Equal(
            new[] { "Dispose:B", "DisposeResource:B1", "Dispose:A", "DisposeResource:A2", "DisposeResource:A1" },
            log);
    }
}
