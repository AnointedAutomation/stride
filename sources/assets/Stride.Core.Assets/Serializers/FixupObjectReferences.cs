// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Yaml;
using Stride.Core.Diagnostics;
using Stride.Core.Reflection;

namespace Stride.Core.Assets.Serializers;

/// <summary>
/// A static class that can be used to fix up object references.
/// </summary>
public static class FixupObjectReferences
{
    /// <summary>
    /// Fix up references represented by the <paramref name="objectReferences"/> dictionary into the <paramref name="root"/> object, by visiting the object
    /// to find all <see cref="IIdentifiable"/> instances it references, and modify the references described by <paramref name="objectReferences"/> to point
    /// to the proper identifiable object matching the same <see cref="Guid"/>.
    /// </summary>
    /// <param name="root">The root object to fix up.</param>
    /// <param name="objectReferences">The path to each object reference and the <see cref="Guid"/> of the tar</param>
    /// <param name="clearBrokenObjectReferences">If true, any object refernce that cannot be resolved will be reset to null.</param>
    /// <param name="throwOnDuplicateIds">If true, an exception will be thrown if two <see cref="IIdentifiable"/></param>
    /// <param name="logger">An optional logger.</param>
    public static void RunFixupPass(object root, YamlAssetMetadata<Guid> objectReferences, bool clearBrokenObjectReferences, bool throwOnDuplicateIds, ILogger? logger = null)
    {
        // First collect IIdentifiable objects
        var referenceTargets = CollectReferenceableObjects(root, objectReferences, throwOnDuplicateIds, logger);

        // Then resolve and update object references
        FixupReferences(root, objectReferences, referenceTargets, clearBrokenObjectReferences, logger);
    }

    public static Dictionary<Guid, IIdentifiable> CollectReferenceableObjects(object root, YamlAssetMetadata<Guid> objectReferences, bool throwOnDuplicateIds, ILogger? logger = null)
    {
        var referencePaths = new HashSet<MemberPath>();
        foreach (var objectReference in objectReferences)
        {
            if (objectReference.Key.TryToMemberPath(root, out var referencePath))
                referencePaths.Add(referencePath);
            else
                logger?.Warning($"Object reference [{objectReference.Key}] no longer matches the asset and was removed");
        }

        var visitor = new FixupObjectReferenceVisitor(referencePaths, throwOnDuplicateIds, logger);
        visitor.Visit(root);
        return visitor.ReferenceableObjects;
    }

    public static void FixupReferences(object root, YamlAssetMetadata<Guid> objectReferences, Dictionary<Guid, IIdentifiable> referenceTargets, bool clearMissingReferences, ILogger? logger = null)
    {
        FixupReferences(root, objectReferences, referenceTargets, clearMissingReferences, (p, r, v) => p.Apply(r, MemberPathAction.ValueSet, v), logger);
    }

    public static void FixupReferences(object root, YamlAssetMetadata<Guid> objectReferences, Dictionary<Guid, IIdentifiable> referenceTargets, bool clearMissingReferences, Action<MemberPath, object, object?> applyAction, ILogger? logger = null)
    {
        var unresolvedReferences = new List<YamlAssetPath>();
        foreach (var objectReference in objectReferences)
        {
            if (!objectReference.Key.TryToMemberPath(root, out var path))
            {
                logger?.Warning($"Object reference [{objectReference.Key}] no longer matches the asset and was removed");
                unresolvedReferences.Add(objectReference.Key);
                continue;
            }

            if (!referenceTargets.TryGetValue(objectReference.Value, out var target))
            {
                logger?.Warning($"Unable to resolve target object [{objectReference.Value}] of reference [{objectReference.Key}]");
                if (clearMissingReferences)
                    applyAction(path, root, null);
            }
            else
            {
                var current = path.GetValue(root);
                if (!Equals(current, target))
                {
                    applyAction(path, root, target);
                }
            }
        }

        // Drop the references that no longer resolve, so that saving the asset does not write them back.
        foreach (var unresolvedReference in unresolvedReferences)
        {
            objectReferences.Remove(unresolvedReference);
        }
    }

    private class FixupObjectReferenceVisitor : DataVisitorBase
    {
        public readonly Dictionary<Guid, IIdentifiable> ReferenceableObjects = [];
        private readonly HashSet<MemberPath> objectReferences;
        private readonly bool throwOnDuplicateIds;
        private readonly ILogger? logger;

        public FixupObjectReferenceVisitor(HashSet<MemberPath> objectReferences, bool throwOnDuplicateIds, ILogger? logger = null)
        {
            this.objectReferences = objectReferences;
            this.throwOnDuplicateIds = throwOnDuplicateIds;
            this.logger = logger;
        }

        public override void VisitObject(object obj, ObjectDescriptor descriptor, bool visitMembers)
        {
            if (obj is IIdentifiable identifiable)
            {
                // Skip reference, we're looking for real objects
                if (!objectReferences.Any(x => x.Match(CurrentPath)))
                {
                    if (ReferenceableObjects.ContainsKey(identifiable.Id))
                    {
                        var message = $"Multiple identifiable objects with the same id {identifiable.Id}";
                        logger?.Error(message);
                        if (throwOnDuplicateIds)
                            throw new InvalidOperationException(message);
                    }
                    ReferenceableObjects[identifiable.Id] = identifiable;
                }
            }
            base.VisitObject(obj, descriptor, visitMembers);
        }
    }
}
