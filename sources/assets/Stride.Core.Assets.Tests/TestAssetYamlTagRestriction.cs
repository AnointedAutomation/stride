// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Text;
using Stride.Core.Diagnostics;
using Stride.Core.Yaml;
using Stride.Core.Yaml.Serialization;

namespace Stride.Core.Assets.Tests;

public class TestAssetYamlTagRestriction
{
    [DataContract("TagRestrictionHolder")]
    public class TagRestrictionHolder
    {
        public object? Value { get; set; }
    }

    [Fact]
    public void AssetSerializerRejectsPlainType()
    {
        var tag = "!" + Uri.EscapeDataString(typeof(PlainAssetTagType).FullName!);
        var yaml = $"Value: {tag}\n  Name: probe";

        var log = new LoggerResult();
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(yaml));
        var holder = (TagRestrictionHolder)AssetYamlSerializer.Default.Deserialize(stream, typeof(TagRestrictionHolder), new SerializerContextSettings { Logger = log });

        // The member is replaced by a proxy that remembers why it could not be loaded.
        var unloadable = Assert.IsAssignableFrom<IUnloadable>(holder.Value);
        Assert.Contains(typeof(PlainAssetTagType).FullName!, unloadable.Error);
        Assert.Contains(nameof(TagRestrictionHolder.Value), unloadable.Error);

        Assert.Contains(log.Messages, message => message.Type == LogMessageType.Warning && message.Text.Contains(typeof(PlainAssetTagType).FullName!, StringComparison.Ordinal));
    }
}

public class PlainAssetTagType
{
    public string? Name { get; set; }
}
