// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Presentation.ViewModels;
using Stride.Core.Assets.Editor.ViewModels;
using Stride.Core.Assets.Presentation.ViewModels;
using Stride.Core.Presentation.Quantum.ViewModels;

namespace Stride.Assets.Editor.ViewModels;

/// <summary>
/// The reference of a property whose type can hold both a content asset and an entity component, such as
/// <c>IIdentifiable</c>: it takes either of them and keeps the messages of the one it delegates to.
/// </summary>
internal sealed class ComponentOrContentReferenceViewModel : IAddReferenceViewModel
{
    private readonly IAddReferenceViewModel content;
    private readonly ComponentReferenceViewModel component = new();

    public ComponentOrContentReferenceViewModel(IAddReferenceViewModel content)
    {
        this.content = content;
    }

    public void SetTargetNode(NodeViewModel node)
    {
        component.SetTargetNode(node);
        content.SetTargetNode(node);
    }

    public bool CanAddChildren(IReadOnlyCollection<object> children, AddChildModifiers modifiers, out string message)
    {
        return children.All(x => x is EntityViewModel)
            ? component.CanAddChildren(children, modifiers, out message)
            : content.CanAddChildren(children, modifiers, out message);
    }

    public void AddChildren(IReadOnlyCollection<object> children, AddChildModifiers modifiers)
    {
        if (children.All(x => x is EntityViewModel))
            component.AddChildren(children, modifiers);
        else
            content.AddChildren(children, modifiers);
    }
}
