// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

namespace Stride.Core.Collections;

public interface ITrackingCollectionChanged
{
    /// <summary>
    /// Occurs when an item is added to or removed from the collection.
    /// </summary>
    /// <remarks>
    /// Add is raised after the item is added. Remove is raised before the item is removed, so during a Remove handler the item is still in the collection at its index and Count is unchanged.
    /// Setting an existing index or key raises Remove (old item) then Add (new item); there is no Replace action.
    /// Clear raises one Remove per item before that item is removed. Add handlers run in subscription order; Remove handlers run in reverse subscription order.
    /// The TrackingDictionary indexer raises no event at all when no Remove handler is subscribed.
    /// A handler that needs the state after a removal must defer its work until the mutating call returns.
    /// </remarks>
    event EventHandler<TrackingCollectionChangedEventArgs> CollectionChanged;
}
