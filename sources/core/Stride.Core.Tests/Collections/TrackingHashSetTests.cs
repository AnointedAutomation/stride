// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections.Specialized;
using Stride.Core.Collections;
using Xunit;

namespace Stride.Core.Tests.Collections;

public class TrackingHashSetTests
{
    private static TrackingHashSet<int> CreateSet(out List<TrackingCollectionChangedEventArgs> events, params int[] items)
    {
        var set = new TrackingHashSet<int>();
        foreach (var item in items)
        {
            set.Add(item);
        }

        // Subscribed after filling, so the events collected are only those of the operation under test.
        var recorded = new List<TrackingCollectionChangedEventArgs>();
        set.CollectionChanged += (sender, args) => recorded.Add(args);
        events = recorded;
        return set;
    }

    private static int[] Sorted(TrackingHashSet<int> set)
    {
        return set.OrderBy(item => item).ToArray();
    }

    /// <summary>
    /// Proves that ExceptWith removes the listed items and only them, and raises a remove event for each
    /// item it removes, so a tracking caller is notified like it is for Remove.
    /// </summary>
    [Fact]
    public void ExceptWith_RemovesListedItemsAndRaisesRemoveEvents()
    {
        var set = CreateSet(out var events, 1, 2, 3);

        set.ExceptWith([2, 4]);

        Assert.Equal([1, 3], Sorted(set));
        var removed = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Remove, removed.Action);
        Assert.Equal(2, removed.Item);
        Assert.True(removed.CollectionChanged);
    }

    /// <summary>
    /// Proves that a set can be its own argument to ExceptWith: it ends empty and raises a remove event
    /// for every item, which also shows the operation does not enumerate the set while it changes it.
    /// </summary>
    [Fact]
    public void ExceptWith_WithItself_EmptiesTheSet()
    {
        var set = CreateSet(out var events, 1, 2, 3);

        set.ExceptWith(set);

        Assert.Empty(set);
        Assert.Equal(3, events.Count);
        Assert.All(events, args => Assert.Equal(NotifyCollectionChangedAction.Remove, args.Action));
        Assert.Equal([1, 2, 3], events.Select(args => (int)args.Item!).OrderBy(item => item));
    }

    /// <summary>
    /// Proves that IntersectWith keeps the items the other sequence also holds, removes the rest, and
    /// raises a remove event only for the items it removes.
    /// </summary>
    [Fact]
    public void IntersectWith_KeepsSharedItemsAndRaisesRemoveEvents()
    {
        var set = CreateSet(out var events, 1, 2, 3);

        set.IntersectWith([2, 3, 4]);

        Assert.Equal([2, 3], Sorted(set));
        var removed = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Remove, removed.Action);
        Assert.Equal(1, removed.Item);
        Assert.True(removed.CollectionChanged);
    }

    /// <summary>
    /// Proves that SymmetricExceptWith toggles every listed item: the ones the set holds are removed and
    /// the ones it lacks are added, with the matching remove and add events and the items left untouched
    /// by neither.
    /// </summary>
    [Fact]
    public void SymmetricExceptWith_TogglesListedItemsAndRaisesBothEvents()
    {
        var set = CreateSet(out var events, 1, 2);

        set.SymmetricExceptWith([2, 3]);

        Assert.Equal([1, 3], Sorted(set));
        Assert.Equal(2, events.Count);

        var removed = Assert.Single(events, args => args.Action == NotifyCollectionChangedAction.Remove);
        Assert.Equal(2, removed.Item);
        Assert.True(removed.CollectionChanged);

        var added = Assert.Single(events, args => args.Action == NotifyCollectionChangedAction.Add);
        Assert.Equal(3, added.Item);
        Assert.True(added.CollectionChanged);
    }

    /// <summary>
    /// Proves that SymmetricExceptWith toggles each distinct item once when the other sequence repeats
    /// items: a repeated item the set holds is removed once, a repeated item it lacks is added once, and
    /// no event is raised for the repetitions.
    /// </summary>
    [Fact]
    public void SymmetricExceptWith_WithDuplicatesInOther_TogglesEachItemOnce()
    {
        var set = CreateSet(out var events, 1, 2);

        set.SymmetricExceptWith([2, 3, 3]);

        Assert.Equal([1, 3], Sorted(set));
        Assert.Equal(2, events.Count);

        var removed = Assert.Single(events, args => args.Action == NotifyCollectionChangedAction.Remove);
        Assert.Equal(2, removed.Item);

        var added = Assert.Single(events, args => args.Action == NotifyCollectionChangedAction.Add);
        Assert.Equal(3, added.Item);
    }

    /// <summary>
    /// Proves that SymmetricExceptWith with the set itself empties it without failing on its own
    /// enumeration, raising a remove event for every item.
    /// </summary>
    [Fact]
    public void SymmetricExceptWith_WithItself_EmptiesTheSet()
    {
        var set = CreateSet(out var events, 1, 2);

        set.SymmetricExceptWith(set);

        Assert.Empty(set);
        Assert.Equal(2, events.Count);
        Assert.All(events, args => Assert.Equal(NotifyCollectionChangedAction.Remove, args.Action));
    }

    /// <summary>
    /// Proves that UnionWith adds the items the set lacks, keeps the ones it already holds, and raises an
    /// add event only for the items it adds.
    /// </summary>
    [Fact]
    public void UnionWith_AddsMissingItemsAndRaisesAddEvents()
    {
        var set = CreateSet(out var events, 1, 2);

        set.UnionWith([2, 3, 4]);

        Assert.Equal([1, 2, 3, 4], Sorted(set));
        Assert.Equal([3, 4], events.Select(args => (int)args.Item!).OrderBy(item => item));
        Assert.All(events, args =>
        {
            Assert.Equal(NotifyCollectionChangedAction.Add, args.Action);
            Assert.True(args.CollectionChanged);
        });
    }
}
