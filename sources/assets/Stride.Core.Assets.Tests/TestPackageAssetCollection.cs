// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections.Specialized;

namespace Stride.Core.Assets.Tests;

public class TestPackageAssetCollection
{
    /// <summary>
    /// Proves that a new collection belongs to its package and starts empty.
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
    /// Proves that Add puts the item in the collection and reports it present.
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
    /// Proves that a location that walks up with '..' is rejected and a plain relative location is accepted.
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
            package.Assets.Add(assetItem);
        else
            Assert.Throws<ArgumentException>(() => package.Assets.Add(assetItem));
    }

    /// <summary>
    /// Proves that Remove takes the item out and reports true.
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
    /// Proves that a lookup by id returns the added item.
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
    /// Proves that a lookup by location returns the added item.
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
    /// Proves that a lookup of an absent location returns null.
    /// </summary>
    [Fact]
    public void TestFindNotFound()
    {
        var package = new Package();

        var found = package.Assets.Find("NonExistent.sdtest");

        Assert.Null(found);
    }

    /// <summary>
    /// Proves that ContainsById finds an added id and rejects an id that was never added.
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
    /// Proves that Clear empties a collection that holds two items.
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
    /// Proves that Count follows Add and that the enumeration yields every added item.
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
    /// Proves that the dirty flag reads back the value that was set.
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
    /// Proves that Add rejects null and keeps the collection empty.
    /// </summary>
    [Fact]
    public void TestAddNullThrows()
    {
        var package = new Package();

        Assert.Throws<ArgumentNullException>(() => package.Assets.Add(null!));
        Assert.Empty(package.Assets);
    }

    /// <summary>
    /// Proves that a second item at the same location is rejected and not adopted by the package.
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
    /// Proves that a second item for an asset already in the collection is rejected.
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
    /// Proves that adding the same item twice leaves one item in the collection.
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
    /// Proves that Remove drops both lookups, unlocks the asset id and reports false the second time.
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
    /// Proves that RemoveById removes the item and reports false the second time.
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
    /// Proves that Clear drops the id and location lookups and unlocks the asset id.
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
    /// Proves that each add, remove and clear raises the matching collection-changed action.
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
    /// Proves that a suspended collection sends one reset when it resumes.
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
