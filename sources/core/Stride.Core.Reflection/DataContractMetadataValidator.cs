// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Reflection;

namespace Stride.Core.Reflection;

/// <summary>
/// Checks that every member of a <see cref="DataContractMetadataTypeAttribute"/> metadata class has a member with the same name and type on its data contract.
/// </summary>
public static class DataContractMetadataValidator
{
    /// <summary>
    /// Finds the members of the metadata classes of a data contract type that have no field or property with the same name and type on the data contract or its base classes.
    /// </summary>
    /// <param name="dataContractType">The data contract type to check.</param>
    /// <param name="attributeRegistry">The attribute registry that filters the metadata members, the same one the type descriptors use.</param>
    /// <returns>One message per unmatched metadata member, and an empty list when every member matches.</returns>
    public static IReadOnlyList<string> FindMismatches(Type dataContractType, IAttributeRegistry attributeRegistry)
    {
        ArgumentNullException.ThrowIfNull(dataContractType);
        ArgumentNullException.ThrowIfNull(attributeRegistry);

        List<string> messages = [];

        foreach (DataContractMetadataTypeAttribute metadataTypeAttribute in dataContractType.GetCustomAttributes<DataContractMetadataTypeAttribute>(inherit: true))
        {
            Type metadataType = metadataTypeAttribute.MetadataClassType;
            foreach ((MemberInfo memberInfo, Type memberType) in ObjectDescriptor.CollectMetadataMembers(metadataType, attributeRegistry))
            {
                if (HasMatchingMember(dataContractType, memberInfo.Name, memberType))
                    continue;

                messages.Add($"DataContractMetadataType: member '{memberInfo.Name}' ({memberType.FullName}) of metadata type '{metadataType.FullName}' has no field or property with the same name and type on '{dataContractType.FullName}'.");
            }
        }

        return messages;
    }

    /// <summary>
    /// Says whether the type or one of its base classes has a field or property with the given name and type.
    /// </summary>
    private static bool HasMatchingMember(Type type, string name, Type memberType)
    {
        const BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        for (Type? currentType = type; currentType != null && currentType != typeof(object); currentType = currentType.BaseType)
        {
            foreach (PropertyInfo propertyInfo in currentType.GetProperties(bindingFlags))
            {
                if (propertyInfo.Name == name && propertyInfo.PropertyType == memberType)
                    return true;
            }

            foreach (FieldInfo fieldInfo in currentType.GetFields(bindingFlags))
            {
                if (fieldInfo.Name == name && fieldInfo.FieldType == memberType)
                    return true;
            }
        }

        return false;
    }
}
