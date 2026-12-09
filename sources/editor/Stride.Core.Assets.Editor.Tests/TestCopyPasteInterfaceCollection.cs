// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections;
using Stride.Core.Annotations;
using Stride.Core.Assets.Editor.Components.CopyPasteProcessors;
using Stride.Core.Assets.Editor.Services;
using Stride.Core.Assets.Quantum;
using Stride.Core.Quantum;
using Stride.Core.Serialization;

namespace Stride.Core.Assets.Editor.Tests;

/// <summary>
/// Copy and paste of properties whose declared collection type is an interface, which cannot be instantiated to hold the pasted items.
/// </summary>
public sealed class TestCopyPasteInterfaceCollection
{
    private readonly ICopyPasteService service;
    private readonly AssetPropertyGraphContainer propertyGraphContainer;

    public TestCopyPasteInterfaceCollection()
    {
        propertyGraphContainer = new AssetPropertyGraphContainer(new AssetNodeContainer { NodeBuilder = { NodeFactory = new AssetNodeFactory() } });
        service = new CopyPasteService { PropertyGraphContainer = propertyGraphContainer };
        service.RegisterProcessor(new AssetPropertyPasteProcessor());
    }

    /// <summary>
    /// Pasting an item into a list declared as an interface appends it instead of failing to create the interface.
    /// </summary>
    [Fact]
    public void PasteItemIntoInterfaceList()
    {
        var source = CreateInterfaceListAsset(1, 2);
        var target = CreateInterfaceListAsset(1, 2);

        var copiedText = Copy(source, source.Items[0]);
        Paste(target, copiedText, typeof(List<Item>), typeof(IList<Item>), x => x[nameof(InterfaceListAsset.Items)].Target, NodeIndex.Empty, false);

        Assert.Equal(3, target.Items.Count);
        Assert.Equal(1, target.Items[0].Value);
        Assert.Equal(2, target.Items[1].Value);
        Assert.Equal(1, target.Items[2].Value);
    }

    /// <summary>
    /// Replacing an item of a list declared as an interface overwrites that item, for the same reason.
    /// </summary>
    [Fact]
    public void ReplaceItemInInterfaceList()
    {
        var source = CreateInterfaceListAsset(1, 2);
        source.Items[0].Value = 5;
        var target = CreateInterfaceListAsset(5, 2);

        var copiedText = Copy(source, source.Items[0]);
        Paste(target, copiedText, typeof(List<Item>), typeof(IList<Item>), x => x[nameof(InterfaceListAsset.Items)].Target, new NodeIndex(1), true);

        Assert.Equal(2, target.Items.Count);
        Assert.All(target.Items, item => Assert.Equal(5, item.Value));
    }

    /// <summary>
    /// Pasting a whole list into a list declared as an interface appends its items in order.
    /// </summary>
    [Fact]
    public void PasteListIntoInterfaceList()
    {
        var source = CreateInterfaceListAsset(1, 2, 3);
        var target = CreateInterfaceListAsset(4);

        var copiedText = Copy(source, source.Items);
        Paste(target, copiedText, typeof(ItemList), typeof(IList<Item>), x => x[nameof(InterfaceListAsset.Items)].Target, NodeIndex.Empty, false);

        Assert.Equal(4, target.Items.Count);
        Assert.Equal(4, target.Items[0].Value);
        Assert.Equal(1, target.Items[1].Value);
        Assert.Equal(2, target.Items[2].Value);
        Assert.Equal(3, target.Items[3].Value);
    }

    /// <summary>
    /// Pasting an item into a concrete list keeps working as before.
    /// </summary>
    [Fact]
    public void PasteItemIntoConcreteList_Unchanged()
    {
        var source = new ConcreteListAsset();
        source.Items.Add(new Item { Value = 1 });
        source.Items.Add(new Item { Value = 2 });
        var target = new ConcreteListAsset();
        target.Items.Add(new Item { Value = 1 });
        target.Items.Add(new Item { Value = 2 });

        var copiedText = Copy(source, source.Items[0]);
        Paste(target, copiedText, typeof(List<Item>), typeof(List<Item>), x => x[nameof(ConcreteListAsset.Items)].Target, NodeIndex.Empty, false);

        Assert.Equal(3, target.Items.Count);
        Assert.Equal(1, target.Items[2].Value);
    }

    /// <summary>
    /// Pasting a list into a concrete set is still refused, so only the target's own collection kind is accepted.
    /// </summary>
    [Fact]
    public void PasteListIntoConcreteSet_Refused()
    {
        var source = new ConcreteListAsset();
        source.Items.Add(new Item { Value = 1 });

        var copiedText = Copy(source, source.Items);

        Assert.False(service.CanPaste(copiedText, source.GetType(), typeof(HashSet<Item>)));
    }

    private static InterfaceListAsset CreateInterfaceListAsset(params int[] values)
    {
        var asset = new InterfaceListAsset();
        foreach (var value in values)
        {
            asset.Items.Add(new Item { Value = value });
        }
        return asset;
    }

    [NotNull]
    private string Copy([NotNull] Asset asset, object assetValue)
    {
        var propertyGraph = ConstructPropertyGraph(asset);
        var copiedText = service.CopyFromAsset(propertyGraph, propertyGraph.Id, assetValue, false);
        Assert.False(string.IsNullOrEmpty(copiedText));
        return copiedText!;
    }

    private void Paste([NotNull] Asset asset, string copiedText, Type deserializedType, [NotNull] Type expectedType, [NotNull] Func<IObjectNode, IGraphNode?> targetNodeResolver, NodeIndex index, bool replace)
    {
        var propertyGraph = ConstructPropertyGraph(asset);
        Assert.True(service.CanPaste(copiedText, asset.GetType(), expectedType));

        var result = service.DeserializeCopiedData(copiedText, asset, expectedType);
        Assert.NotNull(result);
        Assert.NotNull(result.Items);
        Assert.Single(result.Items);

        var item = result.Items[0];
        Assert.NotNull(item);
        Assert.NotNull(item.Data);
        Assert.Equal(deserializedType, item.Data.GetType());
        Assert.NotNull(item.Processor);

        var targetNode = targetNodeResolver(propertyGraph.RootNode) ?? throw new InvalidOperationException("The pasted target node has no value.");
        var nodeAccessor = new NodeAccessor(targetNode, index);
        var propertyContainer = new PropertyContainer { { AssetPropertyPasteProcessor.IsReplaceKey, replace } };
        item.Processor.Paste(item, propertyGraph, ref nodeAccessor, ref propertyContainer);
    }

    private AssetPropertyGraph ConstructPropertyGraph([NotNull] Asset asset)
    {
        var assetItem = new AssetItem("", asset);
        var propertyGraph = AssetQuantumRegistry.ConstructPropertyGraph(propertyGraphContainer, assetItem, null);
        propertyGraphContainer.RegisterGraph(propertyGraph);
        return propertyGraph;
    }

    [DataContract]
    public class Item
    {
        public int Value { get; set; }
    }

    [DataContract]
    public class InterfaceListAsset : Asset
    {
        private readonly ItemList items = new();

        [DataMember]
        public IList<Item> Items => items;
    }

    [DataContract]
    public class ConcreteListAsset : Asset
    {
        [DataMember]
        public List<Item> Items { get; } = [];
    }

    /// <summary>
    /// A list that an owner creates, so it cannot be instantiated from its declared interface type.
    /// </summary>
    [DataContract("TestItemList")]
    [DataSerializer(typeof(ItemListSerializer))]
    internal sealed class ItemList : IList<Item>
    {
        private readonly List<Item> items = [];

        /// <summary>
        /// Initializes an empty list, so that the serializers can create it when they read pasted data.
        /// </summary>
        public ItemList()
        {
        }

        public ItemList(object owner)
        {
            Owner = owner;
        }

        internal object? Owner { get; }

        public int Count => items.Count;

        public bool IsReadOnly => false;

        public Item this[int index]
        {
            get => items[index];
            set => items[index] = value;
        }

        public void Add(Item item) => items.Add(item);

        public void Clear() => items.Clear();

        public bool Contains(Item item) => items.Contains(item);

        public void CopyTo(Item[] array, int arrayIndex) => items.CopyTo(array, arrayIndex);

        public IEnumerator<Item> GetEnumerator() => items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int IndexOf(Item item) => items.IndexOf(item);

        public void Insert(int index, Item item) => items.Insert(index, item);

        public bool Remove(Item item) => items.Remove(item);

        public void RemoveAt(int index) => items.RemoveAt(index);
    }

    /// <summary>
    /// Serializes the inner items of an <see cref="ItemList"/>, which a data contract cannot reach through its private list.
    /// </summary>
    internal sealed class ItemListSerializer : DataSerializer<ItemList>
    {
        private DataSerializer<Item> itemSerializer = null!;

        public override void Initialize(SerializerSelector serializerSelector)
        {
            itemSerializer = MemberSerializer<Item>.Create(serializerSelector);
        }

        public override void PreSerialize(ref ItemList obj, ArchiveMode mode, SerializationStream stream)
        {
            if (mode != ArchiveMode.Deserialize)
                return;

            if (obj is null)
                obj = new ItemList();
            else
                obj.Clear();
        }

        public override void Serialize(ref ItemList obj, ArchiveMode mode, SerializationStream stream)
        {
            if (mode == ArchiveMode.Deserialize)
            {
                var count = stream.ReadInt32();
                for (var i = 0; i < count; i++)
                {
                    Item item = null!;
                    itemSerializer.Serialize(ref item, mode, stream);
                    obj.Add(item);
                }
            }
            else
            {
                stream.Write(obj.Count);
                foreach (var item in obj)
                {
                    itemSerializer.Serialize(item, stream);
                }
            }
        }
    }
}
