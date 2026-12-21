// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections.Specialized;

namespace Stride.Core.Assets.Tests;

public class TestPackageAssetCollection
{
    /// <summary>
    /// Proves that a new collection is empty and names the package it belongs to.
    /// </summary>
    [Fact]
    public void TestConstructor()
    {
        var package = new Package();
        var collection = new PackageAssetCollection(package);

        Assert.NotNull(collection);
        Assert.Same(package, collection.Package);
        Assert.Empty(collection);
    }

    /// <summary>
    /// Proves that Add puts the item in the package assets.
    /// </summary>
    [Fact]
    public void TestAdd()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        var assetItem = new AssetItem("Assets/Test.sdtest", asset);

        package.Assets.Add(assetItem);

        Assert.Single(package.Assets);
        Assert.Contains(assetItem, package.Assets);
    }

    /// <summary>
    /// Proves that Add rejects a location that leaves the package directory and accepts a location inside it.
    /// </summary>
    [Theory]
    [InlineData("../Test.sdtest", false)]
    [InlineData("../../Test.sdtest", false)]
    [InlineData("..hidden/Test.sdtest", false)]
    [InlineData("Test.sdtest", true)]
    [InlineData("Assets/Test.sdtest", true)]
    public void TestAddRelativeLocation(string location, bool allowed)
    {
        var package = new Package();
        var assetItem = new AssetItem(location, new AssetObjectTest());

        if (allowed)
        {
            package.Assets.Add(assetItem);
            Assert.Same(assetItem, package.Assets.Find(location));
        }
        else
        {
            Assert.Throws<ArgumentException>(() => package.Assets.Add(assetItem));
        }
    }

    /// <summary>
    /// Proves that Remove takes the item out and reports that it did.
    /// </summary>
    [Fact]
    public void TestRemove()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        var assetItem = new AssetItem("Assets/Test.sdtest", asset);
        package.Assets.Add(assetItem);

        var removed = package.Assets.Remove(assetItem);

        Assert.True(removed);
        Assert.Empty(package.Assets);
    }

    /// <summary>
    /// Proves that Find returns the item that holds the given asset id.
    /// </summary>
    [Fact]
    public void TestFindById()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        var assetItem = new AssetItem("Assets/Test.sdtest", asset);
        package.Assets.Add(assetItem);

        var found = package.Assets.Find(assetItem.Id);

        Assert.NotNull(found);
        Assert.Same(assetItem, found);
    }

    /// <summary>
    /// Proves that Find returns the item at the given location.
    /// </summary>
    [Fact]
    public void TestFindByLocation()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        var location = "Assets/Test.sdtest";
        var assetItem = new AssetItem(location, asset);
        package.Assets.Add(assetItem);

        var found = package.Assets.Find(location);

        Assert.NotNull(found);
        Assert.Same(assetItem, found);
    }

    /// <summary>
    /// Proves that Find returns null for a location the collection does not hold.
    /// </summary>
    [Fact]
    public void TestFindNotFound()
    {
        var package = new Package();

        var found = package.Assets.Find("NonExistent.sdtest");

        Assert.Null(found);
    }

    /// <summary>
    /// Proves that ContainsById is true only for an asset id the collection holds.
    /// </summary>
    [Fact]
    public void TestContainsById()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        var assetItem = new AssetItem("Assets/Test.sdtest", asset);
        package.Assets.Add(assetItem);

        Assert.True(package.Assets.ContainsById(assetItem.Id));
        Assert.False(package.Assets.ContainsById(AssetId.New()));
    }

    /// <summary>
    /// Proves that Clear removes every item.
    /// </summary>
    [Fact]
    public void TestClear()
    {
        var package = new Package();
        var asset1 = new AssetObjectTest { Name = "Test1" };
        var asset2 = new AssetObjectTest { Name = "Test2" };
        package.Assets.Add(new AssetItem("Assets/Test1.sdtest", asset1));
        package.Assets.Add(new AssetItem("Assets/Test2.sdtest", asset2));

        package.Assets.Clear();

        Assert.Empty(package.Assets);
    }

    /// <summary>
    /// Proves that Count follows Add, and that enumeration yields every added item.
    /// </summary>
    [Fact]
    public void TestCount()
    {
        var package = new Package();

        Assert.Empty(package.Assets);

        var item1 = new AssetItem("Assets/Test1.sdtest", new AssetObjectTest { Name = "Test1" });
        package.Assets.Add(item1);
        Assert.Single(package.Assets);

        var item2 = new AssetItem("Assets/Test2.sdtest", new AssetObjectTest { Name = "Test2" });
        package.Assets.Add(item2);
        Assert.Equal(2, package.Assets.Count);

        // Enumeration yields all added items
        var items = package.Assets.ToList();
        Assert.Equal(2, items.Count);
        Assert.Contains(item1, items);
        Assert.Contains(item2, items);
    }

    /// <summary>
    /// Proves that IsDirty keeps the value that was set.
    /// </summary>
    [Fact]
    public void TestIsDirty()
    {
        var package = new Package();

        Assert.False(package.Assets.IsDirty);

        package.Assets.IsDirty = true;
        Assert.True(package.Assets.IsDirty);
    }

    /// <summary>
    /// Proves that Add rejects null.
    /// </summary>
    [Fact]
    public void TestAddNullThrows()
    {
        var package = new Package();

        Assert.Throws<ArgumentNullException>(() => package.Assets.Add(null!));
        Assert.Empty(package.Assets);
    }

    /// <summary>
    /// Proves that Add rejects a second item at a location the collection holds, without adopting it.
    /// </summary>
    [Fact]
    public void TestAddDuplicateLocationThrows()
    {
        var package = new Package();
        var first = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "First" });
        var second = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Second" });
        package.Assets.Add(first);

        Assert.Throws<ArgumentException>(() => package.Assets.Add(second));

        Assert.Single(package.Assets);
        // A rejected item is not adopted by the package.
        Assert.Null(second.Package);
    }

    /// <summary>
    /// Proves that Add rejects a second item for an asset id the collection holds.
    /// </summary>
    [Fact]
    public void TestAddDuplicateIdThrows()
    {
        var package = new Package();
        var asset = new AssetObjectTest { Name = "Test" };
        package.Assets.Add(new AssetItem("Assets/First.sdtest", asset));

        Assert.Throws<ArgumentException>(() => package.Assets.Add(new AssetItem("Assets/Second.sdtest", asset)));
        Assert.Single(package.Assets);
    }

    /// <summary>
    /// Proves that adding the same item twice keeps one copy.
    /// </summary>
    [Fact]
    public void TestAddSameInstanceTwiceIsIgnored()
    {
        var package = new Package();
        var assetItem = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" });

        package.Assets.Add(assetItem);
        package.Assets.Add(assetItem);

        Assert.Same(assetItem, Assert.Single(package.Assets));
    }

    /// <summary>
    /// Proves that Remove clears the id and location lookups, unlocks the asset id and reports a second Remove as false.
    /// </summary>
    [Fact]
    public void TestRemoveClearsLookupsAndUnlocksId()
    {
        var package = new Package();
        var assetItem = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" });
        package.Assets.Add(assetItem);

        Assert.True(package.Assets.Remove(assetItem));

        Assert.Empty(package.Assets);
        Assert.Null(package.Assets.Find("Assets/Test.sdtest"));
        Assert.Null(package.Assets.Find(assetItem.Id));
        Assert.False(package.Assets.ContainsById(assetItem.Id));
        Assert.False(assetItem.Asset.IsIdLocked);
        Assert.False(package.Assets.Remove(assetItem));
    }

    /// <summary>
    /// Proves that RemoveById takes the item out and reports a second call as false.
    /// </summary>
    [Fact]
    public void TestRemoveById()
    {
        var package = new Package();
        var assetItem = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" });
        package.Assets.Add(assetItem);

        Assert.True(package.Assets.RemoveById(assetItem.Id));

        Assert.Empty(package.Assets);
        Assert.Null(package.Assets.Find(assetItem.Id));
        Assert.False(package.Assets.RemoveById(assetItem.Id));
    }

    /// <summary>
    /// Proves that Clear clears the id and location lookups and unlocks the asset id.
    /// </summary>
    [Fact]
    public void TestClearUnregistersLookups()
    {
        var package = new Package();
        var assetItem = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" });
        package.Assets.Add(assetItem);

        package.Assets.Clear();

        Assert.Empty(package.Assets);
        Assert.Null(package.Assets.Find(assetItem.Id));
        Assert.Null(package.Assets.Find("Assets/Test.sdtest"));
        Assert.False(assetItem.Asset.IsIdLocked);
    }

    /// <summary>
    /// Proves that CollectionChanged reports each add and remove, and a reset on Clear.
    /// </summary>
    [Fact]
    public void TestCollectionChangedReportsAddRemoveAndReset()
    {
        var package = new Package();
        var actions = new List<NotifyCollectionChangedAction>();
        package.Assets.CollectionChanged += (_, e) => actions.Add(e.Action);
        var assetItem = new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" });

        package.Assets.Add(assetItem);
        package.Assets.Remove(assetItem);
        package.Assets.Add(assetItem);
        package.Assets.Clear();

        Assert.Equal(
            new[]
            {
                NotifyCollectionChangedAction.Add,
                NotifyCollectionChangedAction.Remove,
                NotifyCollectionChangedAction.Add,
                NotifyCollectionChangedAction.Reset,
            },
            actions);
    }

    /// <summary>
    /// Proves that SuspendCollectionChanged holds the notifications until ResumeCollectionChanged raises one reset.
    /// </summary>
    [Fact]
    public void TestSuspendCollectionChangedHoldsNotifications()
    {
        var package = new Package();
        var actions = new List<NotifyCollectionChangedAction>();
        package.Assets.CollectionChanged += (_, e) => actions.Add(e.Action);

        package.Assets.SuspendCollectionChanged();
        package.Assets.Add(new AssetItem("Assets/Test.sdtest", new AssetObjectTest { Name = "Test" }));

        Assert.Empty(actions);

        package.Assets.ResumeCollectionChanged();

        Assert.Equal(new[] { NotifyCollectionChangedAction.Reset }, actions);
    }
}
