// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Serializers;
using Stride.Core.Assets.Tests.Helpers;
using Stride.Core.Assets.Yaml;
using Stride.Core.Diagnostics;
using Stride.Core.Reflection;

namespace Stride.Core.Assets.Tests;

public class TestFixupObjectReferencesUnresolvablePath
{
    public class Holder
    {
        public IIdentifiable? Target { get; set; }
    }

    public class Identifiable : IIdentifiable
    {
        public Guid Id { get; set; }
    }

    public class Root
    {
        public List<Holder> Holders { get; set; } = [];
        public Identifiable? Target { get; set; }
    }

    /// <summary>
    /// Proves that a path through an item id that is no longer in the collection does not throw and is reported once as a warning.
    /// </summary>
    [Fact]
    public void RunFixupPass_UnknownItemId_DoesNotThrowAndLogsWarning()
    {
        var (root, objectReferences, _, brokenPath, _) = CreateFixture();
        var logger = new LoggerResult();

        var exception = Record.Exception(() => FixupObjectReferences.RunFixupPass(root, objectReferences, true, false, logger));

        Assert.Null(exception);
        var warning = Assert.Single(logger.Messages, x => x.Type == LogMessageType.Warning);
        Assert.Contains(brokenPath.ToString(), warning.Text);
    }

    /// <summary>
    /// Proves that the unresolvable reference is removed from the metadata, so saving the asset does not write it back.
    /// </summary>
    [Fact]
    public void RunFixupPass_UnknownItemId_RemovesEntry()
    {
        var (root, objectReferences, validPath, brokenPath, target) = CreateFixture();

        FixupObjectReferences.RunFixupPass(root, objectReferences, true, false);

        Assert.DoesNotContain(objectReferences, reference => reference.Key.Match(brokenPath));
        Assert.Contains(objectReferences, reference => reference.Key.Match(validPath) && reference.Value == target.Id);
    }

    /// <summary>
    /// Proves that a resolvable reference next to an unresolvable one is still fixed up, so one stale path does not affect the rest.
    /// </summary>
    [Fact]
    public void RunFixupPass_ValidReferenceNextToBrokenOne_IsStillResolved()
    {
        var (root, objectReferences, _, _, target) = CreateFixture();

        FixupObjectReferences.RunFixupPass(root, objectReferences, true, false);

        Assert.Same(target, root.Holders[0].Target);
    }

    /// <summary>
    /// Proves that <see cref="YamlAssetPath.ToMemberPath"/> keeps throwing for callers whose path does not resolve.
    /// </summary>
    [Fact]
    public void ToMemberPath_UnknownItemId_StillThrows()
    {
        var (root, _, _, brokenPath, _) = CreateFixture();

        Assert.Throws<InvalidOperationException>(() => brokenPath.ToMemberPath(root));
    }

    /// <summary>
    /// Proves that <see cref="YamlAssetPath.TryToMemberPath"/> reports a path that does not resolve instead of throwing.
    /// </summary>
    [Fact]
    public void TryToMemberPath_UnknownItemId_ReturnsFalse()
    {
        var (root, _, _, brokenPath, _) = CreateFixture();

        Assert.False(brokenPath.TryToMemberPath(root, out var memberPath));
        Assert.Null(memberPath);
    }

    private static (Root Root, YamlAssetMetadata<Guid> ObjectReferences, YamlAssetPath ValidPath, YamlAssetPath BrokenPath, Identifiable Target) CreateFixture()
    {
        ShadowObject.Enable = true;

        var root = new Root();
        root.Holders.Add(new Holder());
        var itemIds = CollectionItemIdHelper.GetCollectionItemIds(root.Holders);
        itemIds[0] = IdentifierGenerator.Get(1);

        var target = new Identifiable { Id = GuidGenerator.Get(1) };
        root.Target = target;

        var validPath = new YamlAssetPath();
        validPath.PushMember(nameof(Root.Holders));
        validPath.PushItemId(IdentifierGenerator.Get(1));
        validPath.PushMember(nameof(Holder.Target));

        // No item of the list has this id: the path goes through an item that is not there anymore.
        var brokenPath = new YamlAssetPath();
        brokenPath.PushMember(nameof(Root.Holders));
        brokenPath.PushItemId(IdentifierGenerator.Get(2));
        brokenPath.PushMember(nameof(Holder.Target));

        var objectReferences = new YamlAssetMetadata<Guid>();
        objectReferences.Set(validPath, target.Id);
        objectReferences.Set(brokenPath, GuidGenerator.Get(2));

        return (root, objectReferences, validPath, brokenPath, target);
    }
}
