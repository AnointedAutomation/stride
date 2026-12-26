// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections.Specialized;

namespace Stride.Core.Collections;

public readonly struct FastTrackingCollectionChangedEventArgs
{
    public FastTrackingCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? item, object? oldItem, int index = -1, bool collectionChanged = false)
    {
        Action = action;
        Item = item;
        OldItem = oldItem;
        Key = null;
        Index = index;
        CollectionChanged = collectionChanged;
    }

    public FastTrackingCollectionChangedEventArgs(NotifyCollectionChangedAction action, object key, object item, object? oldItem, bool collectionChanged = false)
    {
        Action = action;
        Item = item;
        OldItem = oldItem;
        Key = key;
        Index = -1;
        CollectionChanged = collectionChanged;
    }

    /// <summary>
    /// Gets the type of action performed.
    /// Allowed values are <see cref="NotifyCollectionChangedAction.Add"/> and <see cref="NotifyCollectionChangedAction.Remove"/>.
    /// </summary>
    public NotifyCollectionChangedAction Action { get; }

    /// <summary>
    /// Gets the added or removed item (if dictionary, value only).
    /// </summary>
    public object? Item { get; }

    /// <summary>
    /// For an Add raised by setting an existing index or key, the replaced item or value; for an Add raised by setting a new dictionary key, default(TValue); null for other events.
    /// </summary>
    public object? OldItem { get; }

    /// <summary>
    /// The key for dictionary events; null for list events.
    /// </summary>
    public object? Key { get; }

    /// <summary>
    /// The item index for list events; -1 for dictionary events.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// true when an item was inserted or removed; false when an existing index or key was set (the Remove and Add pair of a replacement).
    /// </summary>
    /// <value>
    ///   <c>true</c> if [collection changed]; otherwise, <c>false</c>.
    /// </value>
    public bool CollectionChanged { get; }
}
