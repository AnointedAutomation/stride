// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Analysis;
using Stride.Core.Assets.Diagnostics;
using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// An asset of a package that another package of the same session already holds, by id or by URL: the analysis logs one
/// error that names both files and both packages, with the code of the collision.
/// </summary>
public class TestAssetCollisionAcrossPackages : TestBase
{
    private const string SharedNamespace = "MyGame";

    private static (PackageSession Session, Package GamePackage, Package WindowsPackage, AssetItem GameItem, AssetItem WindowsItem) CreatePackages(string gameLocation, string windowsLocation, bool shareId)
    {
        var gamePackage = new Package
        {
            FullPath = "Project/Game/Game.sdpkg",
            AssetNamespace = SharedNamespace,
            Meta = { Name = "Game" },
        };
        var windowsPackage = new Package
        {
            FullPath = "Project/Windows/Windows.sdpkg",
            AssetNamespace = SharedNamespace,
            Meta = { Name = "Windows" },
        };

        // The game package belongs to the session before its asset is added: the container qualifies the asset location
        var session = new PackageSession(gamePackage);
        var gameItem = new AssetItem(gameLocation, new AssetObjectTest()) { SourceFolder = "Assets" };
        gamePackage.Assets.Add(gameItem);

        // The Windows package holds its asset before the session sees the package: a session refuses an asset id another
        // package of the session already holds, while two packages loaded from disk can share one
        var windowsAsset = new AssetObjectTest();
        if (shareId)
            windowsAsset.Id = gameItem.Id;
        var windowsItem = new AssetItem(windowsLocation, windowsAsset) { SourceFolder = "Assets" };
        windowsPackage.Assets.Add(windowsItem);
        session.Projects.Add(new StandalonePackage(windowsPackage));

        // The Windows package depends on the game package, where the analysis looks for the same asset
        windowsPackage.Container.FlattenedDependencies.Add(new Dependency(gamePackage));

        return (session, gamePackage, windowsPackage, gameItem, windowsItem);
    }

    /// <summary>
    /// Proves that an asset whose URL another package of the session already holds logs one error with the URL code,
    /// a reference to the new asset, and text naming both files and both packages, so the new file is named too.
    /// </summary>
    [Fact]
    public void UrlCollisionNamesBothFilesAndBothPackages()
    {
        var setup = CreatePackages("Capsule", "Capsule", shareId: false);
        using var session = setup.Session;
        var log = new LoggerResult();

        AssetAnalysis.Run(setup.WindowsItem, log, new AssetAnalysisParameters());

        var message = Assert.Single(log.Messages.OfType<AssetLogMessage>());
        Assert.Equal(LogMessageType.Error, message.Type);
        Assert.Equal(AssetMessageCode.AssetUrlCollisionAcrossPackages, message.MessageCode);
        Assert.NotNull(message.AssetReference);
        Assert.Equal(setup.WindowsItem.Id, message.AssetReference.Id);
        Assert.Contains(setup.WindowsItem.FullPath.ToString(), message.Text);
        Assert.Contains(setup.WindowsPackage.FullPath.ToString(), message.Text);
        Assert.Contains($"[{setup.WindowsItem.Location}]", message.Text);
        Assert.Contains(setup.GameItem.FullPath.ToString(), message.Text);
        Assert.Contains(setup.GamePackage.FullPath.ToString(), message.Text);
    }

    /// <summary>
    /// Proves that an asset whose id another package of the same session already holds logs one error with the id code
    /// and the id in its text, rather than the URL code.
    /// </summary>
    [Fact]
    public void IdCollisionUsesItsOwnCode()
    {
        var setup = CreatePackages("Capsule", "Sphere", shareId: true);
        using var session = setup.Session;
        var log = new LoggerResult();

        AssetAnalysis.Run(setup.WindowsItem, log, new AssetAnalysisParameters());

        var message = Assert.Single(log.Messages.OfType<AssetLogMessage>());
        Assert.Equal(LogMessageType.Error, message.Type);
        Assert.Equal(AssetMessageCode.AssetIdCollisionAcrossPackages, message.MessageCode);
        Assert.NotNull(message.AssetReference);
        Assert.Equal(setup.WindowsItem.Id, message.AssetReference.Id);
        Assert.Contains($"[{setup.WindowsItem.Id}]", message.Text);
        Assert.Contains(setup.WindowsItem.FullPath.ToString(), message.Text);
        Assert.Contains(setup.WindowsPackage.FullPath.ToString(), message.Text);
        Assert.Contains(setup.GameItem.FullPath.ToString(), message.Text);
        Assert.Contains(setup.GamePackage.FullPath.ToString(), message.Text);
    }

    /// <summary>
    /// Proves that assets of distinct URLs and ids log no collision error, so the check does not fire on every asset.
    /// </summary>
    [Fact]
    public void DistinctUrlsLogNoCollision()
    {
        var setup = CreatePackages("Capsule", "Sphere", shareId: false);
        using var session = setup.Session;
        var log = new LoggerResult();

        AssetAnalysis.Run(setup.WindowsItem, log, new AssetAnalysisParameters());

        Assert.DoesNotContain(log.Messages.OfType<AssetLogMessage>(),
            x => x.MessageCode == AssetMessageCode.AssetIdCollisionAcrossPackages || x.MessageCode == AssetMessageCode.AssetUrlCollisionAcrossPackages);
    }
}
