// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Editor.Quantum.NodePresenters.Updaters;
using Stride.Assets.Editor.Tests.Helpers;
using Stride.Assets.Editor.ViewModels;
using Stride.Assets.Entities;
using Stride.Assets.Materials;
using Stride.Assets.Models;
using Stride.Assets.Presentation.ViewModels;
using Stride.Assets.Rendering;
using Stride.Assets.Sprite;
using Stride.Core;
using Stride.Core.Assets;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Commands;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Keys;
using Stride.Core.Assets.Quantum;
using Stride.Core.IO;
using Stride.Core.Presentation.Quantum.ViewModels;
using Stride.Engine;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Compositing;
using Stride.Rendering.Materials;

namespace Stride.Assets.Editor.Tests;

/// <summary>
/// The node updaters shape the property grid of the Stride assets: the tests build the properties of real assets of a session
/// with the updaters registered, as the editor does.
/// </summary>
public sealed class NodeUpdaterTests
{
    [Fact]
    public async Task GameSettingsConfigurationsAreNamedAfterTheirTypeAndCanBeAddedAndRemoved()
    {
        var gameSettings = GameSettingsFactory.Create();
        gameSettings.SplashScreenTexture = null!;
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false, ("GameSettings", gameSettings));
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new GameSettingsAssetNodeUpdater());

        var root = await fixture.PropertiesOf(fixture.Asset("GameSettings"));

        var defaults = root.GetChild(nameof(GameSettingsAsset.Defaults));
        Assert.NotNull(defaults);
        Assert.NotNull(defaults.GetCommand(AddNewItemCommand.CommandName));
        Assert.NotNull(defaults.GetCommand(RemoveItemCommand.CommandName));
        var names = defaults.Children.Select(x => x.DisplayName).ToList();
        Assert.Contains(DisplayAttribute.GetDisplayName(typeof(RenderingSettings)), names);
        Assert.Contains(DisplayAttribute.GetDisplayName(typeof(EditorSettings)), names);
        // The configurations already present cannot be added a second time
        var addable = Assert.IsAssignableFrom<IEnumerable<AbstractNodeEntry>>(defaults.AssociatedData["AbstractNodeMatchingEntries"]);
        Assert.DoesNotContain(addable, x => x is AbstractNodeType type && type.Type == typeof(RenderingSettings));
    }

    [Fact]
    public async Task MaterialAttributesAreInlinedAndLayersAreNamed()
    {
        var material = new MaterialAsset();
        material.Layers.Add(new MaterialBlendLayer { Name = "Dirt" });
        material.Layers.Add(new MaterialBlendLayer());
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false, ("Material", material));
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new MaterialAssetNodeUpdater());

        var root = await fixture.PropertiesOf(fixture.Asset("Material"));

        // The Attributes node is bypassed: it is hidden and its members show directly under the asset
        Assert.False(root.GetChild(nameof(MaterialAsset.Attributes))!.IsVisible);
        Assert.Empty(root.GetChild(nameof(MaterialAsset.Attributes))!.Children);
        // ... grouped by the categories of the attributes (Diffuse is a shading attribute)
        Assert.Contains(root.Children.SelectMany(x => x.Children), x => x.Name == nameof(MaterialAttributes.Diffuse));
        var layers = root.GetChild(nameof(MaterialAsset.Layers));
        Assert.NotNull(layers);
        Assert.Equal(["Dirt", "Layer 1"], layers.Children.Select(x => x.DisplayName));
        Assert.All(layers.Children, layer =>
        {
            Assert.False(layer.GetChild(nameof(MaterialBlendLayer.Name))!.IsVisible);
            Assert.NotNull(layer.GetCommand(RenameStringKeyCommand.CommandName));
        });
    }

    [Fact]
    public async Task ModelMaterialsShowTheirInstanceAndMorphOptionsFollowTheImport()
    {
        var model = new ModelAsset { Source = new UFile("model.fbx"), ImportMorphTargets = false };
        model.Materials.Add(new ModelMaterial { Name = "Skin" });
        model.Materials.Add(new ModelMaterial());
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false, ("Model", model));
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new ModelAssetNodeUpdater());

        var root = await fixture.PropertiesOf(fixture.Asset("Model"));

        var materials = root.GetChild(nameof(ModelAsset.Materials));
        Assert.NotNull(materials);
        var visible = materials.Children.Where(x => x.IsVisible).ToList();
        Assert.Equal(["Skin", "Material 1"], visible.Select(x => x.DisplayName));
        Assert.All(visible, x => Assert.Equal(typeof(MaterialInstance), x.Type));
        // Without imported morph targets the delta sources cannot be chosen
        Assert.True(root.GetChild(nameof(ModelAsset.MorphNormals))!.IsReadOnly);
        Assert.True(root.GetChild(nameof(ModelAsset.MorphTangents))!.IsReadOnly);
        // Without a skeleton the import transform is editable
        Assert.True(root.GetChild(nameof(ModelAsset.PivotPosition))!.IsVisible);
        Assert.True(root.GetChild(nameof(ModelAsset.ScaleImport))!.IsVisible);
    }

    [Theory]
    [InlineData(SpriteSheetType.Sprite2D, nameof(SpriteInfo.Borders), nameof(SpriteInfo.Center))]
    [InlineData(SpriteSheetType.UI, nameof(SpriteInfo.Center), nameof(SpriteInfo.Borders))]
    public async Task SpriteSheetSpritesShowTheMembersOfTheirKind(SpriteSheetType type, string hidden, string shown)
    {
        var sheet = new SpriteSheetAsset { Type = type };
        sheet.Sprites.Add(new SpriteInfo { Name = "Sprite" });
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false, ("Sheet", sheet));
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new SpriteSheetAssetNodeUpdater());

        var root = await fixture.PropertiesOf(fixture.Asset("Sheet"));

        // The sprites are edited in the sprite sheet editor, not in the asset's property grid
        var sprites = root.GetChild(nameof(SpriteSheetAsset.Sprites));
        Assert.NotNull(sprites);
        Assert.False(sprites.IsVisible);
        var sprite = Assert.Single(sprites.Children);
        Assert.False(sprite.GetChild(hidden)!.IsVisible);
        Assert.True(sprite.GetChild(shown)!.IsVisible);
    }

    [Fact]
    public async Task ASharedRendererIsNamedAfterTheDisplayNameOfItsType()
    {
        var forward = new ForwardRenderer();
        var compositor = new GraphicsCompositorAsset { Game = new SceneCameraRenderer { Child = forward } };
        compositor.SharedRenderers.Add(forward);
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: false, ("Compositor", compositor));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        fixture.Session.AssetViewProperties.RegisterNodePresenterUpdater(new GraphicsCompositorAssetNodeUpdater());

        var root = await fixture.PropertiesOf(fixture.Asset("Compositor"));

        // The display name comes from the attribute registry, as in the WPF editor (it also knows the attributes registered at
        // run time); the forward renderer declares "Forward renderer"
        var child = root.GetChild(nameof(GraphicsCompositorAsset.Game))?.GetChild(nameof(SceneCameraRenderer.Child));
        Assert.NotNull(child);
        Assert.Equal("Shared: Forward renderer", child.AssociatedData[DisplayData.AttributeDisplayName]);
        var entries = Assert.IsAssignableFrom<IEnumerable<AbstractNodeEntry>>(child.AssociatedData[AbstractNodeEntryData.AbstractNodeMatchingEntries]);
        Assert.Contains(entries, x => x.DisplayValue == "Shared: Forward renderer");
    }

    [Fact]
    public async Task TheEditorPluginRegistersItsUpdatersWithTheSession()
    {
        var gameSettings = GameSettingsFactory.Create();
        gameSettings.SplashScreenTexture = null!;
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("GameSettings", gameSettings));

        var root = await fixture.PropertiesOf(fixture.Asset("GameSettings"));

        // The game settings updater ran: the configurations carry their display names
        var defaults = root.GetChild(nameof(GameSettingsAsset.Defaults));
        Assert.NotNull(defaults);
        Assert.Contains(defaults.Children, x => x.DisplayName == DisplayAttribute.GetDisplayName(typeof(RenderingSettings)));
    }

    /// <summary>
    /// Proves that the camera slot picker offers the slots of every compositor of the package with exactly one "None" entry:
    /// two compositors with one slot each give three entries.
    /// </summary>
    [Fact]
    public async Task CameraSlotListHasOneNoneEntryWithTwoCompositors()
    {
        var main = new GraphicsCompositorAsset();
        main.Cameras.Add(new SceneCameraSlot { Name = "Main" });
        var editor = new GraphicsCompositorAsset();
        editor.Cameras.Add(new SceneCameraSlot { Name = "Editor" });
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()), ("Main", main), ("Editor", editor));
        Assert.False(fixture.Result.HasErrors, fixture.Log);

        var scene = fixture.Asset<SceneViewModel>("MainScene");
        AddCameraEntity(fixture, scene);
        var slot = await PropertiesOfCameraSlotAsync(fixture, await OpenSceneEditorAsync(scene));

        var slotIds = EntriesOf(slot).OfType<AbstractNodeValue>().Select(x => x.Value).OfType<SceneCameraSlotId>().ToList();
        Assert.Single(slotIds, x => x.IsEmpty);
        Assert.Equal(2, slotIds.Count(x => !x.IsEmpty));
        // One entry per slot of the two compositors
        var mainCompositor = Assert.IsType<GraphicsCompositorAsset>(fixture.Asset("Main").Asset);
        var editorCompositor = Assert.IsType<GraphicsCompositorAsset>(fixture.Asset("Editor").Asset);
        Assert.Contains(mainCompositor.Cameras[0].ToSlotId(), slotIds);
        Assert.Contains(editorCompositor.Cameras[0].ToSlotId(), slotIds);
    }

    /// <summary>
    /// Proves that the camera slot picker lists the slots of a compositor that lives in another local package than the scene:
    /// the scene is in the library package, the compositor in the game package, and the picker offers its slot.
    /// </summary>
    [Fact]
    public async Task CameraSlotListIncludesCompositorsOfOtherLocalPackages()
    {
        var compositor = new GraphicsCompositorAsset();
        compositor.Cameras.Add(new SceneCameraSlot { Name = "Main" });
        await using var fixture = await AssetsSessionFixture.OpenWithLibraryAsync(initializeEditor: true,
            [("Compositor", compositor)],
            [("LibraryScene", new SceneAsset())]);
        Assert.False(fixture.Result.HasErrors, fixture.Log);

        var scene = fixture.LibraryAsset<SceneViewModel>("LibraryScene");
        AddCameraEntity(fixture, scene);
        var slot = await PropertiesOfCameraSlotAsync(fixture, await OpenSceneEditorAsync(scene));

        var slotIds = EntriesOf(slot).OfType<AbstractNodeValue>().Select(x => x.Value).OfType<SceneCameraSlotId>().ToList();
        var gameCompositor = Assert.IsType<GraphicsCompositorAsset>(fixture.Asset("Compositor").Asset);
        Assert.Contains(gameCompositor.Cameras[0].ToSlotId(), slotIds);
        Assert.Single(slotIds, x => x.IsEmpty);
    }

    private static async Task<SceneEditorViewModel> OpenSceneEditorAsync(SceneViewModel scene)
    {
        var editor = new SceneEditorViewModel(scene);
        Assert.True(await editor.Initialize());
        return editor;
    }

    /// <summary>
    /// Adds an entity with a camera component to the scene, through the property graph as the editor does.
    /// </summary>
    private static void AddCameraEntity(AssetsSessionFixture fixture, SceneViewModel scene)
    {
        var graph = (AssetCompositeHierarchyPropertyGraph<EntityDesign, Entity>)scene.PropertyGraph!;
        var undoRedo = fixture.Session.UndoRedoService ?? throw new InvalidOperationException("The session has no undo/redo service.");
        using (undoRedo.CreateTransaction())
        {
            var design = new EntityDesign(new Entity("Camera") { new CameraComponent() });
            graph.AddPartToAsset(new AssetPartCollection<EntityDesign, Entity> { design }, design, null, 0);
        }
    }

    /// <summary>
    /// The slot node of the camera component of the given scene, as the property grid builds it.
    /// </summary>
    private static async Task<NodeViewModel> PropertiesOfCameraSlotAsync(AssetsSessionFixture fixture, SceneEditorViewModel editor)
    {
        var camera = editor.HierarchyRoot.InnerSubEntities.BreadthFirstEntities().Single(x => x.Name == "Camera");
        var graph = await fixture.Session.AssetViewProperties.GenerateSelectionPropertiesAsync([camera]);
        var components = graph!.RootNode.GetChild(nameof(Entity.Components))!;
        var component = components.Children.Single(x => x.NodeValue is CameraComponent);
        return component.GetChild(nameof(CameraComponent.Slot))!;
    }

    private static IEnumerable<AbstractNodeEntry> EntriesOf(NodeViewModel node)
    {
        return Assert.IsAssignableFrom<IEnumerable<AbstractNodeEntry>>(node.AssociatedData[AbstractNodeEntryData.AbstractNodeMatchingEntries]);
    }
}
