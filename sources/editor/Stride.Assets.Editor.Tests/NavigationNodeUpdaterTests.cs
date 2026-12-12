// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Editor.Tests.Helpers;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Commands;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Keys;
using Stride.Core.Presentation.Quantum.ViewModels;
using Stride.Core.Reflection;
using Stride.Navigation;
using Stride.Navigation.Assets;
using Stride.Physics.Editor;

namespace Stride.Assets.Editor.Tests;

/// <summary>
/// The group picker of a navigation mesh only offers the groups that exist in the game settings.
/// </summary>
public sealed class NavigationNodeUpdaterTests
{
    static NavigationNodeUpdaterTests()
    {
        // The session reads the asset types of the assemblies it is given, as it does for the assembly of a package
        AssemblyRegistry.Register(typeof(NavigationMeshAsset).Assembly, AssemblyCommonCategories.Assets);
    }

    /// <summary>
    /// Proves that without Navigation settings in Game Settings the group picker offers None alone and names the missing
    /// settings, so that no group without settings is stored.
    /// </summary>
    [Fact]
    public async Task GroupPickerWithoutNavigationSettingsOffersOnlyNone()
    {
        GameSettingsAsset gameSettings = GameSettingsFactory.Create();
        gameSettings.SplashScreenTexture = null!;
        NavigationMeshAsset navigationMesh = new NavigationMeshAsset();
        navigationMesh.SelectedGroups.Add(Guid.Empty);
        await using AssetsSessionFixture fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false,
            ("GameSettings", gameSettings), ("NavigationMesh", navigationMesh));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new NavigationNodeUpdater(fixture.Session));

        NodeViewModel root = await fixture.PropertiesOf(fixture.Asset("NavigationMesh"));

        NodeViewModel groupId = GroupIdOf(root);
        List<AbstractNodeEntry> entries = EntriesOf(groupId);
        AbstractNodeEntry entry = Assert.Single(entries);
        Assert.Same(AbstractNodeValue.Null, entry);
        Assert.Equal("Add Navigation settings to Game Settings", groupId.AssociatedData[DisplayData.AttributeDisplayName]);
    }

    /// <summary>
    /// Proves that the groups of Navigation settings are listed with None, that the stored id selects its group by id, and
    /// that the field shows the name of the selected group.
    /// </summary>
    [Fact]
    public async Task GroupPickerListsTheGroupsOfNavigationSettings()
    {
        GameSettingsAsset gameSettings = GameSettingsFactory.Create();
        gameSettings.SplashScreenTexture = null!;
        NavigationSettings navigationSettings = new NavigationSettings();
        NavigationMeshGroup walkers = new NavigationMeshGroup { Name = "Walkers" };
        NavigationMeshGroup swimmers = new NavigationMeshGroup { Name = "Swimmers" };
        navigationSettings.Groups.Add(walkers);
        navigationSettings.Groups.Add(swimmers);
        gameSettings.Defaults.Add(navigationSettings);
        NavigationMeshAsset navigationMesh = new NavigationMeshAsset();
        navigationMesh.SelectedGroups.Add(swimmers.Id);
        await using AssetsSessionFixture fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false,
            ("GameSettings", gameSettings), ("NavigationMesh", navigationMesh));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new NavigationNodeUpdater(fixture.Session));

        NodeViewModel root = await fixture.PropertiesOf(fixture.Asset("NavigationMesh"));

        NodeViewModel groupId = GroupIdOf(root);
        List<AbstractNodeEntry> entries = EntriesOf(groupId);
        Assert.Equal(3, entries.Count);
        Assert.Contains(entries, x => ReferenceEquals(x, AbstractNodeValue.Null));
        List<AbstractNodeValue> groups = entries.OfType<AbstractNodeValue>().Where(x => x.Value != null).ToList();
        Assert.Equal(2, groups.Count);
        Assert.Contains(groups, x => ((NavigationMeshGroup)x.Value).Id == walkers.Id);
        Assert.Contains(groups, x => ((NavigationMeshGroup)x.Value).Id == swimmers.Id);
        Assert.Equal("Swimmers", groupId.AssociatedData[DisplayData.AttributeDisplayName]);
    }

    private static NodeViewModel GroupIdOf(NodeViewModel root)
    {
        NodeViewModel selectedGroups = root.GetChild(nameof(NavigationMeshAsset.SelectedGroups))
            ?? throw new InvalidOperationException("The navigation mesh asset has no selected groups.");
        return Assert.Single(selectedGroups.Children);
    }

    private static List<AbstractNodeEntry> EntriesOf(NodeViewModel groupId)
    {
        IEnumerable<AbstractNodeEntry> entries = Assert.IsAssignableFrom<IEnumerable<AbstractNodeEntry>>(
            groupId.AssociatedData[AbstractNodeEntryData.AbstractNodeMatchingEntries]);
        return entries.ToList();
    }
}
