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
    /// Proves that a URL collision across packages is one error, attached to the new asset, that names the new file and
    /// package first, then the existing file and package, with the URL.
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
        Assert.Contains("[Capsule]", message.Text);
        var windowsFileIndex = message.Text.IndexOf(setup.WindowsItem.FullPath.ToString(), StringComparison.Ordinal);
        var windowsPackageIndex = message.Text.IndexOf(setup.WindowsPackage.FullPath.ToString(), StringComparison.Ordinal);
        var gameFileIndex = message.Text.IndexOf(setup.GameItem.FullPath.ToString(), StringComparison.Ordinal);
        var gamePackageIndex = message.Text.IndexOf(setup.GamePackage.FullPath.ToString(), StringComparison.Ordinal);
        Assert.True(windowsFileIndex >= 0, $"The message does not name {setup.WindowsItem.FullPath}: {message.Text}");
        Assert.True(windowsPackageIndex >= 0, $"The message does not name {setup.WindowsPackage.FullPath}: {message.Text}");
        Assert.True(gameFileIndex >= 0, $"The message does not name {setup.GameItem.FullPath}: {message.Text}");
        Assert.True(gamePackageIndex >= 0, $"The message does not name {setup.GamePackage.FullPath}: {message.Text}");
        Assert.True(windowsFileIndex < gameFileIndex, $"The message names the existing file before the new one: {message.Text}");
        Assert.True(windowsPackageIndex < gamePackageIndex, $"The message names the existing package before the new one: {message.Text}");
    }

    /// <summary>
    /// Proves that an id collision across packages has its own code and names both files and both packages.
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
    /// Proves that two different URLs across packages log neither of the cross-package collision codes.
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
