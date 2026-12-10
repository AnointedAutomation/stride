// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Text;
using Stride.Core.Diagnostics;
using Stride.Core.Reflection;
using Stride.Core.Yaml;
using Stride.Core.Yaml.Serialization;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// The asset YAML serializers apply the tag type policy and report a refused tag against the member being read.
/// </summary>
public class TestAssetYamlTagRestriction
{
    [DataContract("TagRestrictionHolder")]
    public class TagRestrictionHolder
    {
        public object? Value { get; set; }
    }

    [DataContract("TagRestrictionKeyHolder")]
    public class TagRestrictionKeyHolder
    {
        public PropertyKey? Key { get; set; }
    }

    /// <summary>
    /// The asset serializer refuses a tag naming a type without [DataContract] and reports it on the member.
    /// </summary>
    [Fact]
    public void AssetSerializerRejectsPlainType()
    {
        var typeName = PlainTagTypeName();
        var tag = "!" + Uri.EscapeDataString(typeName);
        var yaml = $"Value: {tag}\n  Name: probe";

        var log = new LoggerResult();
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(yaml));
        var holder = (TagRestrictionHolder)AssetYamlSerializer.Default.Deserialize(stream, typeof(TagRestrictionHolder), new SerializerContextSettings { Logger = log });

        // The member is replaced by a proxy that remembers why it could not be loaded.
        var unloadable = Assert.IsAssignableFrom<IUnloadable>(holder.Value);
        Assert.Contains(typeName, unloadable.Error);
        Assert.Contains(nameof(TagRestrictionHolder.Value), unloadable.Error);

        Assert.Contains(log.Messages, message => message.Type == LogMessageType.Warning && message.Text.Contains(typeName, StringComparison.Ordinal));
    }

    /// <summary>
    /// The PropertyKey serializer reports a refused owner class with the scalar position.
    /// </summary>
    [Fact]
    public void PropertyKeySerializerReportsRefusedOwnerClass()
    {
        var typeName = PlainTagTypeName();
        var yaml = $"Key: {typeName}.SomeKey";

        var settings = new SerializerSettings
        {
            Attributes = new AttributeRegistry(),
            RestrictTagTypes = true,
        };
        // The asset serializers first: the test assembly holds a copy of the PropertyKey serializer.
        settings.RegisterAssembly(typeof(AssetYamlSerializer).Assembly);
        settings.RegisterAssembly(typeof(PlainAssetTagType).Assembly);
        var serializer = new Serializer(settings);

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize(yaml, typeof(TagRestrictionKeyHolder)));

        Assert.Contains(typeName, exception.Message);
        Assert.Contains("Lin:", exception.Message);
    }

    private static string PlainTagTypeName()
    {
        string? typeName = typeof(PlainAssetTagType).FullName;
        Assert.NotNull(typeName);
        return typeName;
    }
}

public class PlainAssetTagType
{
    public string? Name { get; set; }
}
