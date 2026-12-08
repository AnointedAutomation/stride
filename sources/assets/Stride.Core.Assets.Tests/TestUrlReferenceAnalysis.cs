// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Analysis;
using Stride.Core.Diagnostics;
using Stride.Core.IO;
using Stride.Core.Serialization;

namespace Stride.Core.Assets.Tests;

public class TestUrlReferenceAnalysis : TestBase
{
    [Fact]
    public void StaleUrlIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { Url = new UrlReference<AssetObjectTest>(target.Id, "old/location") };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        Assert.Equal("new/location", asset.Url.Url);
        Assert.Equal(target.Id, asset.Url.Id);
        Assert.IsType<UrlReference<AssetObjectTest>>(asset.Url);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

    [Fact]
    public void StaleUntypedUrlIsFixedById()
    {
        var target = new AssetObjectTest();
        var asset = new AssetWithUrlReference { Untyped = new UrlReference(target.Id, "old/location") };
        var package = CreatePackage(asset, target, out var assetItem, out var session);

        var result = ProcessAssetReferences(package);

        Assert.False(result.HasErrors);
        Assert.Equal("new/location", asset.Untyped.Url);
        Assert.Equal(target.Id, asset.Untyped.Id);
        Assert.IsType<UrlReference>(asset.Untyped);
        Assert.True(assetItem.IsDirty);
        GC.KeepAlive(session);
    }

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

    [Fact]
    public void VisitReturnsUrlReferenceLink()
    {
        var url = new UrlReference<AssetObjectTest>(AssetId.New(), "some/location");
        var asset = new AssetWithUrlReference { Url = url };

        Assert.Contains(AssetReferenceAnalysis.Visit(asset), link => ReferenceEquals(link.Reference, url));
    }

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
        Assert.Equal(outputs[0].Id, copy.Url.Id);
        Assert.Equal(outputs[0].Location.ToString(), copy.Url.Url);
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
    public UrlReference<AssetObjectTest> Url { get; set; }
    public UrlReference Untyped { get; set; }
    public List<UrlReference<AssetObjectTest>> Urls { get; set; } = new();
}
