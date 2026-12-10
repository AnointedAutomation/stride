// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Text;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Keys;
using Stride.Core.Assets.Editor.Quantum.NodePresenters.Updaters;
using Stride.Core.Assets.Editor.Tests.Helpers;
using Stride.Core.Yaml;
using Stride.Rendering.Materials.ComputeColors;

namespace Stride.Assets.Editor.Tests;

public class VertexStreamPropertyGridTests
{
    /// <summary>
    /// Proves that the Index of a color vertex stream stays a visible row under the stream instead of being hidden with it.
    /// </summary>
    [Fact]
    public void ColorStream_IndexIsVisible()
    {
        var root = new PresenterTestContext().CreatePresenter(new ComputeVertexStreamColor());
        new InlineMemberNodeUpdater().FinalizeTree(root);

        var stream = PresenterTestContext.Child(root, nameof(ComputeVertexStreamBase.Stream));

        Assert.True(stream.IsVisible);
        Assert.True(PresenterTestContext.Child(stream, nameof(IndexedVertexStreamDefinition.Index)).IsVisible);
    }

    /// <summary>
    /// Proves that the Name of a custom vertex stream is a visible row, so a semantic like COLOR1 can be read and edited.
    /// </summary>
    [Fact]
    public void CustomStream_NameIsVisible()
    {
        var root = new PresenterTestContext().CreatePresenter(new ComputeVertexStreamScalar { Stream = new VertexUserStreamDefinition() });
        new InlineMemberNodeUpdater().FinalizeTree(root);

        var stream = PresenterTestContext.Child(root, nameof(ComputeVertexStreamBase.Stream));

        Assert.True(stream.IsVisible);
        Assert.True(PresenterTestContext.Child(stream, nameof(VertexUserStreamDefinition.Name)).IsVisible);
    }

    /// <summary>
    /// Proves that the stream is no longer treated as an inlined property, which renamed and hid it and its members.
    /// </summary>
    [Fact]
    public void StreamIsNotInlined()
    {
        var root = new PresenterTestContext().CreatePresenter(new ComputeVertexStreamColor());
        new InlineMemberNodeUpdater().FinalizeTree(root);

        Assert.DoesNotContain(root.Children, x => string.Equals(x.Name, InlineData.InlinedProperty));
    }

    /// <summary>
    /// Proves that removing the inlining does not change the YAML: a color stream's Index still round-trips.
    /// </summary>
    [Fact]
    public void Yaml_Unchanged()
    {
        var instance = new ComputeVertexStreamColor { Stream = new ColorVertexStreamDefinition(1) };
        string yaml;
        using (var stream = new MemoryStream())
        {
            AssetYamlSerializer.Default.Serialize(stream, instance);
            yaml = Encoding.UTF8.GetString(stream.ToArray());
        }

        var deserialized = (ComputeVertexStreamColor)AssetYamlSerializer.Default.Deserialize(new MemoryStream(Encoding.UTF8.GetBytes(yaml)));

        var streamDefinition = Assert.IsType<ColorVertexStreamDefinition>(deserialized.Stream);
        Assert.Equal(1, streamDefinition.Index);
    }
}
