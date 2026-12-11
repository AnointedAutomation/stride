// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Quantum;
using Stride.Core.Quantum;
using Stride.UI;
using Stride.UI.Controls;
using Stride.UI.Editor.Services;
using Stride.UI.Panels;

namespace Stride.GameStudio.Avalonia.Tests;

/// <summary>
/// The order of the children of a panel on the game side of the UI editor: a child added or moved in the visual tree
/// is inserted at the index it has in the asset, so the preview always shows the tree order.
/// </summary>
public class UIEditorGameSideOrderTests
{
    /// <summary>Proves that a child inserted at index 0 becomes the first child of the game-side panel.</summary>
    [Fact]
    public void InsertIntoPanel_AtZero_PutsChildFirst()
    {
        StackPanel panel = CreatePanel(out TextBlock a, out TextBlock b);
        AssetNodeContainer container = CreateContainer(panel);
        TextBlock c = new TextBlock();

        UIEditorController.InsertIntoPanel(container, panel, c, 0);

        Assert.Equal(new UIElement[] { c, a, b }, panel.Children);
    }

    /// <summary>Proves that a child inserted in the middle of the game-side panel keeps the order of the asset, instead
    /// of landing last as an append does.</summary>
    [Fact]
    public void InsertIntoPanel_InMiddle_KeepsOrder()
    {
        StackPanel panel = CreatePanel(out TextBlock a, out TextBlock b);
        AssetNodeContainer container = CreateContainer(panel);
        TextBlock c = new TextBlock();

        UIEditorController.InsertIntoPanel(container, panel, c, 1);

        Assert.Equal(new UIElement[] { a, c, b }, panel.Children);
    }

    /// <summary>Proves that a child inserted at the count of the game-side panel lands last.</summary>
    [Fact]
    public void InsertIntoPanel_AtCount_Appends()
    {
        StackPanel panel = CreatePanel(out TextBlock a, out TextBlock b);
        AssetNodeContainer container = CreateContainer(panel);
        TextBlock c = new TextBlock();

        UIEditorController.InsertIntoPanel(container, panel, c, panel.Children.Count);

        Assert.Equal(new UIElement[] { a, b, c }, panel.Children);
    }

    /// <summary>Proves that dragging a child above its sibling in the tree moves it on the game side too: the reported
    /// scenario, where the old append left the panel in its previous order.</summary>
    [Fact]
    public void MoveUp_RemoveThenInsert_MatchesTree()
    {
        StackPanel panel = CreatePanel(out TextBlock a, out TextBlock b);
        AssetNodeContainer container = CreateContainer(panel);
        IObjectNode? childrenNode = container.GetNode(panel.Children);
        Assert.NotNull(childrenNode);

        // A move in the tree is a removal and an insertion at the new index, as RemovePart and AddPart do
        childrenNode.Remove(b, new NodeIndex(1));
        UIEditorController.InsertIntoPanel(container, panel, b, 0);

        Assert.Equal(new UIElement[] { b, a }, panel.Children);
    }

    private static StackPanel CreatePanel(out TextBlock first, out TextBlock second)
    {
        StackPanel panel = new StackPanel();
        first = new TextBlock();
        second = new TextBlock();
        panel.Children.Add(first);
        panel.Children.Add(second);
        return panel;
    }

    private static AssetNodeContainer CreateContainer(UIElement element)
    {
        AssetNodeContainer container = new AssetNodeContainer { NodeBuilder = { NodeFactory = new AssetNodeFactory() } };
        container.GetOrCreateNode(element);
        return container;
    }
}
