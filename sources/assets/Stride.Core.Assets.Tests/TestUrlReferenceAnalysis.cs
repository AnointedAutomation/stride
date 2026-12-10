// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Analysis;
using Stride.Core.Diagnostics;
using Stride.Core.IO;
using Stride.Core.Serialization;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// A <see cref="UrlReferenceBase"/> of an asset is repaired by its id when the package analyzes its references: a url that
/// no longer matches the asset it names is replaced by that asset's current location.
/// </summary>
public class TestUrlReferenceAnalysis : TestBase
{
    /// <summary>
    /// Proves that a <see cref="UrlReference{T}"/> member with a stale url is rebuilt from the asset its id names, keeps its
    /// own type and marks the asset dirty.
    /// </summary>
    [Fact]
    public void StaleUrlIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { Url = new UrlReference<AssetObjectTest>(target.Id, "old/location") };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var fixedUrl = Assert.IsType<UrlReference<AssetObjectTest>>(asset.Url);
        Assert.Equal("new/location", fixedUrl.Url);
        Assert.Equal(target.Id, fixedUrl.Id);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that an untyped <see cref="UrlReference"/> is repaired the same way and stays a <see cref="UrlReference"/>.
    /// </summary>
    [Fact]
    public void StaleUntypedUrlIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { Untyped = new UrlReference(target.Id, "old/location") };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var fixedUrl = Assert.IsType<UrlReference>(asset.Untyped);
        Assert.Equal("new/location", fixedUrl.Url);
        Assert.Equal(target.Id, fixedUrl.Id);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that a stale reference inside a list is replaced by the repaired one instead of being left as it was.
    /// </summary>
    [Fact]
    public void StaleUrlInListIsFixedById()
    {
        var target = new AssetObjectTest();
        var url = new UrlReference<AssetObjectTest>(target.Id, "old/location");
        var asset = new AssetWithUrlReference { Urls = [url] };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var newUrl = Assert.IsType<UrlReference<AssetObjectTest>>(Assert.Single(asset.Urls));
        Assert.Equal("new/location", newUrl.Url);
        Assert.Equal(target.Id, newUrl.Id);
        Assert.NotSame(url, newUrl);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that the analysis still visits a reference whose url is already right, but leaves that same instance in place
    /// and does not mark the asset dirty.
    /// </summary>
    [Fact]
    public void CurrentUrlIsLeftAlone()
    {
        var target = new AssetObjectTest();
        var url = new UrlReference<AssetObjectTest>(target.Id, "new/location");
        var asset = new AssetWithUrlReference { Url = url };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        // The url is current, but the fix-up must still visit it: it is only left untouched because nothing changed
        Assert.Contains(AssetReferenceAnalysis.Visit(asset), link => ReferenceEquals(link.Reference, url));

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        Assert.Same(url, asset.Url);
        Assert.False(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that the reference analysis returns a link for a url reference, so the fix-up and the collision remapping see
    /// it at all.
    /// </summary>
    [Fact]
    public void VisitReturnsUrlReferenceLink()
    {
        var url = new UrlReference<AssetObjectTest>(AssetId.New(), "some/location");
        var asset = new AssetWithUrlReference { Url = url };

        Assert.Contains(AssetReferenceAnalysis.Visit(asset), link => ReferenceEquals(link.Reference, url));
    }

    /// <summary>
    /// Proves that duplicating an asset also remaps the id of a url reference that pointed to the duplicated one, as the
    /// collision analysis uses the same visitor.
    /// </summary>
    [Fact]
    public void CollisionRemapsUrlReferenceId()
    {
        var target = new AssetObjectTest();
        var package = new Package();
        package.Assets.Add(new AssetItem("target", target));
        var session = new PackageSession(package);

        // A copy of the target with its id and its location, and an asset that references the target
        var duplicate = new AssetObjectTest { Id = target.Id };
        var referencing = new AssetWithUrlReference { Url = new UrlReference<AssetObjectTest>(target.Id, "target") };
        var inputs = new List<AssetItem> { new("target", duplicate), new("referencing", referencing) };
        var outputs = new List<AssetItem>();

        AssetCollision.Clean(null, inputs, outputs, AssetResolver.FromPackage(package), true, false);

        var copy = Assert.IsType<AssetWithUrlReference>(outputs[1].Asset);
        Assert.NotEqual(target.Id, outputs[0].Id);
        var copyUrl = Assert.IsType<UrlReference<AssetObjectTest>>(copy.Url);
        Assert.Equal(outputs[0].Id, copyUrl.Id);
        Assert.Equal(outputs[0].Location.ToString(), copyUrl.Url);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that a stale reference inside an array is replaced by the repaired one.
    /// </summary>
    [Fact]
    public void StaleUrlInArrayIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { UrlArray = [new UrlReference<AssetObjectTest>(target.Id, "old/location")] };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var fixedUrl = Assert.IsType<UrlReference<AssetObjectTest>>(Assert.Single(asset.UrlArray));
        Assert.Equal("new/location", fixedUrl.Url);
        Assert.Equal(target.Id, fixedUrl.Id);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that a stale reference inside a dictionary is replaced under its own key.
    /// </summary>
    [Fact]
    public void StaleUrlInDictionaryIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { UrlMap = { ["key"] = new UrlReference<AssetObjectTest>(target.Id, "old/location") } };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var fixedUrl = Assert.IsType<UrlReference<AssetObjectTest>>(asset.UrlMap["key"]);
        Assert.Equal("new/location", fixedUrl.Url);
        Assert.Equal(target.Id, fixedUrl.Id);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    /// <summary>
    /// Proves that a stale reference inside a set is replaced, leaving one repaired item and not the dead one beside it.
    /// </summary>
    [Fact]
    public void StaleUrlInSetIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { UrlSet = { new UrlReference<AssetObjectTest>(target.Id, "old/location") } };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        var fixedUrl = Assert.IsType<UrlReference<AssetObjectTest>>(Assert.Single(asset.UrlSet));
        Assert.Equal("new/location", fixedUrl.Url);
        Assert.Equal(target.Id, fixedUrl.Id);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    private static Package CreatePackage(AssetWithUrlReference asset, AssetObjectTest target, out AssetItem assetItem, out PackageSession session)
    {
        var projectDir = new UFile(Path.Combine(Environment.CurrentDirectory, "testxk"));
        var package = new Package { FullPath = projectDir };
        assetItem = new AssetItem("test", asset);
        package.Assets.Add(assetItem);
        // A new asset item starts dirty
        assetItem.IsDirty = false;
        // The referenced asset keeps its id and has been moved to a new location
        package.Assets.Add(new AssetItem("new/location", target));
        session = new PackageSession(package);
        return package;
    }

    private static LoggerResult ProcessAssetReferences(Package package)
    {
        var analysis = new PackageAnalysis(package, new PackageAnalysisParameters { IsProcessingAssetReferences = true });
        return analysis.Run();
    }
}

[DataContract("AssetWithUrlReference")]
[AssetDescription(".sdtesturl")]
public class AssetWithUrlReference : Asset
{
    public UrlReference<AssetObjectTest>? Url { get; set; }
    public UrlReference? Untyped { get; set; }
    public List<UrlReference<AssetObjectTest>> Urls { get; set; } = new();
    public UrlReference<AssetObjectTest>[] UrlArray { get; set; } = [];
    public Dictionary<string, UrlReference<AssetObjectTest>> UrlMap { get; set; } = new();
    public HashSet<UrlReference<AssetObjectTest>> UrlSet { get; set; } = new();
}
