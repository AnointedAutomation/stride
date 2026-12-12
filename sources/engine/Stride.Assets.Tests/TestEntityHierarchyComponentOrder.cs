// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Linq;
using Stride.Assets.Entities;
using Stride.Assets.Quantum;
using Stride.Core.Assets.Quantum;
using Stride.Core.Assets.Quantum.Tests.Helpers;
using Stride.Core.Quantum;
using Stride.Engine;
using Xunit;

namespace Stride.Assets.Tests;

/// <summary>
/// Reconciling a derived prefab whose entity has a component before its transform must not assume the transform is first.
/// </summary>
public class TestEntityHierarchyComponentOrder
{
    /// <summary>
    /// Proves that resetting the overrides of a derived prefab keeps the entity's own TransformComponent when another
    /// component comes first in the collection.
    /// </summary>
    [Fact]
    public void ResetOverrides_ComponentBeforeTransform_KeepsTransform()
    {
        DeriveAssetTest<PrefabAsset, EntityHierarchyPropertyGraph> context = DeriveAsset(CreateBaseAsset());
        Entity entity = context.DerivedAsset.Hierarchy.RootParts.Single();
        EntityComponentCollection components = entity.Components;
        TransformComponent transformComponent = components.Get<TransformComponent>();
        ModelComponent modelComponent = components.Get<ModelComponent>();

        IObjectNode componentsNode = context.DerivedGraph.Container.NodeContainer.GetNode(components);
        componentsNode.Remove(modelComponent, new NodeIndex(components.IndexOf(modelComponent)));
        componentsNode.Add(modelComponent, new NodeIndex(0));

        Assert.Equal(1, components.IndexOf(transformComponent));

        ResetPartOverrides(context, entity);

        Assert.Equal(2, entity.Components.Count);
        Assert.Single(entity.Components.OfType<TransformComponent>());
        Assert.Same(transformComponent, entity.Components.Get<TransformComponent>());
    }

    /// <summary>
    /// Proves that resetting the overrides of a derived prefab whose transform is first still keeps that transform.
    /// </summary>
    [Fact]
    public void ResetOverrides_TransformFirst_Unchanged()
    {
        DeriveAssetTest<PrefabAsset, EntityHierarchyPropertyGraph> context = DeriveAsset(CreateBaseAsset());
        Entity entity = context.DerivedAsset.Hierarchy.RootParts.Single();
        TransformComponent transformComponent = entity.Components.Get<TransformComponent>();

        Assert.Equal(0, entity.Components.IndexOf(transformComponent));

        ResetPartOverrides(context, entity);

        Assert.Equal(2, entity.Components.Count);
        Assert.Same(transformComponent, entity.Components.Get<TransformComponent>());
    }

    private static PrefabAsset CreateBaseAsset()
    {
        Entity entity = new Entity { Name = "Entity" };
        entity.Add(new ModelComponent());

        PrefabAsset asset = new PrefabAsset();
        asset.Hierarchy.Parts.Add(new EntityDesign(entity));
        asset.Hierarchy.RootParts.Add(entity);
        return asset;
    }

    private static DeriveAssetTest<PrefabAsset, EntityHierarchyPropertyGraph> DeriveAsset(PrefabAsset baseAsset)
    {
        return DeriveAssetTest<PrefabAsset, EntityHierarchyPropertyGraph>.DeriveAsset(baseAsset, deriveTwice: false);
    }

    // Decision: reset the part node instead of context.DerivedGraph.RootNode. Only the part reset reconciles the
    // component collection of the part through CloneValueFromBase, which is the code the fix repairs.
    private static void ResetPartOverrides(DeriveAssetTest<PrefabAsset, EntityHierarchyPropertyGraph> context, Entity entity)
    {
        IAssetObjectNode partNode = (IAssetObjectNode)context.DerivedGraph.Container.NodeContainer.GetNode(entity);
        partNode.ResetOverrideRecursively();
    }
}
