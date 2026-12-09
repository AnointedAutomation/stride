// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Editor.Tests.Helpers;
using Stride.Assets.Editor.ViewModels;
using Stride.Assets.Entities;
using Stride.Assets.Materials;
using Stride.Assets.Presentation.ViewModels;
using Stride.Core;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Keys;
using Stride.Core.Assets.Presentation.ViewModels;
using Stride.Core.Presentation.Quantum.Presenters;
using Stride.Core.Presentation.Quantum.ViewModels;
using Stride.Core.Quantum;
using Stride.Engine;

namespace Stride.Assets.Editor.Tests;

/// <summary>
/// A property whose type can hold both a content asset and an entity component, such as <c>IIdentifiable</c>, takes
/// either of them: the entity's property grid loads, and the value accepts both kinds of drop.
/// </summary>
public sealed class ComponentOrContentReferenceTests
{
    [DataContract]
    public sealed class IdentifiableHolderComponent : EntityComponent
    {
        public IIdentifiable? Target { get; set; }
    }

    [DataContract]
    public sealed class ComponentHolderComponent : EntityComponent
    {
        public TransformComponent? Target { get; set; }
    }

    /// <summary>
    /// Proves that the property grid of an entity whose component has a property of a type that is both content and a
    /// component builds its properties instead of failing on the duplicate reference key.
    /// </summary>
    [Fact]
    public async Task EntityWithAnInterfacePropertyOfContentAndComponentShowsItsProperties()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);

            var properties = await ShowAsync(fixture, holder);

            // Before the fix the duplicate reference key failed the property grid, which gave nothing back
            Assert.NotNull(properties);
            Assert.NotNull(properties.RootNode);
            var components = properties.RootNode.GetChild(nameof(Entity.Components));
            Assert.NotNull(components);
            var component = components.Children.Single(x => x.NodeValue is IdentifiableHolderComponent);
            Assert.NotNull(component.GetChild(nameof(IdentifiableHolderComponent.Target)));
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that the property gets a reference that accepts both kinds of value, in place of the content reference the
    /// session put on it.
    /// </summary>
    [Fact]
    public async Task InterfacePropertyOfContentAndComponentGetsTheCombinedReference()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);

            var reference = Presenter(Property(properties, typeof(IdentifiableHolderComponent))).AttachedProperties.Get(ReferenceData.Key);

            Assert.IsType<ComponentOrContentReferenceViewModel>(reference);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that the combined reference accepts a drop of an entity that has a component of the property type, and names it
    /// the way the component reference does.
    /// </summary>
    [Fact]
    public async Task CombinedReferenceAcceptsAnEntityWithAMatchingComponent()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);
            var target = Property(properties, typeof(IdentifiableHolderComponent));
            var reference = Assert.IsType<ComponentOrContentReferenceViewModel>(Presenter(target).AttachedProperties.Get(ReferenceData.Key));
            reference.SetTargetNode(target);

            var other = EntityHierarchyEditorTests.FindEntity(editor, "Other");

            Assert.True(reference.CanAddChildren([other], AddChildModifiers.None, out var message), message);
            Assert.Equal("Reference Other", message);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that the combined reference still accepts a drop of an asset whose content type implements the property type.
    /// </summary>
    [Fact]
    public async Task CombinedReferenceAcceptsAScene()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);
            var target = Property(properties, typeof(IdentifiableHolderComponent));
            var reference = Assert.IsType<ComponentOrContentReferenceViewModel>(Presenter(target).AttachedProperties.Get(ReferenceData.Key));
            reference.SetTargetNode(target);

            var scene = fixture.Asset<SceneViewModel>("MainScene");

            Assert.True(reference.CanAddChildren([scene], AddChildModifiers.None, out var message), message);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that the combined reference refuses an asset the content reference cannot accept, with the message of that
    /// reference, instead of letting the drop through.
    /// </summary>
    [Fact]
    public async Task CombinedReferenceRefusesAnIncompatibleAsset()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()), ("Material", new MaterialAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);
            var target = Property(properties, typeof(IdentifiableHolderComponent));
            var reference = Assert.IsType<ComponentOrContentReferenceViewModel>(Presenter(target).AttachedProperties.Get(ReferenceData.Key));
            reference.SetTargetNode(target);

            var material = fixture.Asset("Material");

            Assert.False(reference.CanAddChildren([material], AddChildModifiers.None, out var message));
            Assert.Equal("Incompatible asset", message);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that a drop that mixes an entity with an asset is refused, with the message of the content reference, and is
    /// not taken for either kind of value.
    /// </summary>
    [Fact]
    public async Task CombinedReferenceRefusesAMixedDrop()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()), ("Material", new MaterialAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);
            var target = Property(properties, typeof(IdentifiableHolderComponent));
            var reference = Assert.IsType<ComponentOrContentReferenceViewModel>(Presenter(target).AttachedProperties.Get(ReferenceData.Key));
            reference.SetTargetNode(target);

            var other = EntityHierarchyEditorTests.FindEntity(editor, "Other");
            var material = fixture.Asset("Material");

            Assert.False(reference.CanAddChildren([other, material], AddChildModifiers.None, out var message));
            Assert.Equal("The selection is not an asset", message);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that adding an entity sets the property to the component of that entity, as the component reference does.
    /// </summary>
    [Fact]
    public async Task CombinedReferenceAddsAnEntityComponentToTheTarget()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: false);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);
            var target = Property(properties, typeof(IdentifiableHolderComponent));
            var reference = Assert.IsType<ComponentOrContentReferenceViewModel>(Presenter(target).AttachedProperties.Get(ReferenceData.Key));
            reference.SetTargetNode(target);

            var other = EntityHierarchyEditorTests.FindEntity(editor, "Other");
            var expected = other.AssetSideEntity.Components.OfType<TransformComponent>().Single();

            reference.AddChildren([other], AddChildModifiers.None);

            Assert.Same(expected, target.NodeValue);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Proves that a property of a component type that is not content keeps the plain component reference.
    /// </summary>
    [Fact]
    public async Task PlainComponentPropertyStillGetsTheComponentReference()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        var editor = await EntityHierarchyEditorTests.OpenEditorAsync(fixture);
        try
        {
            var holder = AddHolder(fixture, editor, addComponentHolder: true);
            var properties = await ShowAsync(fixture, holder);
            Assert.NotNull(properties);

            var reference = Presenter(Property(properties, typeof(ComponentHolderComponent))).AttachedProperties.Get(ReferenceData.Key);

            Assert.IsType<ComponentReferenceViewModel>(reference);
        }
        finally
        {
            fixture.Session.Dispatcher.Invoke(editor.Destroy);
        }
    }

    /// <summary>
    /// Adds an entity named "Holder" with the test components, plus an "Other" entity to drop on it, and returns the view
    /// model of "Holder".
    /// </summary>
    private static EntityViewModel AddHolder(AssetsSessionFixture fixture, SceneEditorViewModel editor, bool addComponentHolder)
    {
        var entity = EntityHierarchyEditorTests.AddEntity(fixture, editor, "Holder", null, 0);
        var components = fixture.Session.AssetNodeContainer.GetNode(entity)![nameof(Entity.Components)].Target;
        Assert.NotNull(components);
        var undoRedo = fixture.Session.UndoRedoService!;
        using (undoRedo.CreateTransaction())
        {
            components.Add(new IdentifiableHolderComponent(), new NodeIndex(entity.Components.Count));
            if (addComponentHolder)
                components.Add(new ComponentHolderComponent(), new NodeIndex(entity.Components.Count));
        }
        EntityHierarchyEditorTests.AddEntity(fixture, editor, "Other", null, 1);
        return EntityHierarchyEditorTests.FindEntity(editor, "Holder");
    }

    private static Task<GraphViewModel?> ShowAsync(AssetsSessionFixture fixture, EntityViewModel entity)
    {
        return fixture.Session.AssetViewProperties.GenerateSelectionPropertiesAsync([entity]);
    }

    /// <summary>
    /// The <c>Target</c> node of the component of the given type, in the properties of the selected entity.
    /// </summary>
    private static NodeViewModel Property(GraphViewModel graph, Type componentType)
    {
        var components = graph.RootNode.GetChild(nameof(Entity.Components))!;
        return components.Children.Single(x => x.NodeValue?.GetType() == componentType).GetChild(nameof(IdentifiableHolderComponent.Target))!;
    }

    private static INodePresenter Presenter(NodeViewModel node) => node.NodePresenters.Single();
}
