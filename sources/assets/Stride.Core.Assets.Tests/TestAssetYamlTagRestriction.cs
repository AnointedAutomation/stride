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
public class TestAssetYamlTagRestriction : TestBase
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

    /// <summary>
    /// Reading the header of an asset whose tag names a refused type warns with the asset path, so an asset that is
    /// refused is told apart from one whose type is missing.
    /// </summary>
    [Fact]
    public void HeaderReadWarningNamesTheAsset()
    {
        var loadingFile = WriteRefusedAsset(nameof(HeaderReadWarningNamesTheAsset));

        var globalMessages = new List<ILogMessage>();
        void Collect(ILogMessage message) => globalMessages.Add(message);
        GlobalLogger.GlobalMessageLogged += Collect;
        try
        {
            var context = new AssetMigrationContext(null, loadingFile.ToReference(), loadingFile.FilePath.FullPath, new LoggerResult());
            AssetMigration.MigrateAssetIfNeeded(context, loadingFile);
        }
        finally
        {
            GlobalLogger.GlobalMessageLogged -= Collect;
        }

        Assert.Contains(globalMessages, message => message.Type == LogMessageType.Warning
            && message.Text.Contains(loadingFile.FilePath.FullPath, StringComparison.Ordinal)
            && message.Text.Contains("tag type policy refuses", StringComparison.Ordinal));
    }

    /// <summary>
    /// Migrating an asset whose tag names a refused type warns with the asset path on the migration log, so the asset
    /// left unmigrated says why.
    /// </summary>
    [Fact]
    public void MigrationWarningNamesTheAsset()
    {
        var loadingFile = WriteRefusedAsset(nameof(MigrationWarningNamesTheAsset));
        var log = new LoggerResult();
        var context = new AssetMigrationContext(null, loadingFile.ToReference(), loadingFile.FilePath.FullPath, log);

        Assert.False(AssetMigration.MigrateAssetIfNeeded(context, loadingFile, "TestPackage"));

        var warning = Assert.Single(log.Messages, message => message.Type == LogMessageType.Warning);
        Assert.Contains(loadingFile.FilePath.FullPath, warning.Text, StringComparison.Ordinal);
        Assert.Contains("tag type policy refuses", warning.Text, StringComparison.Ordinal);
    }

    // An asset file whose root tag names the probe type: it resolves, and the tag type policy refuses it
    private PackageLoadingAssetFile WriteRefusedAsset(string name)
    {
        // The asset serializer only resolves tags in the assemblies of the engine, so the probe's assembly is registered here
        AssetYamlSerializer.Default.GetSerializerSettings().RegisterAssembly(typeof(PlainAssetTagType).Assembly);

        var directory = Path.Combine(DirectoryTestBase, nameof(TestAssetYamlTagRestriction));
        Directory.CreateDirectory(directory);
        var loadingFile = new PackageLoadingAssetFile(Path.Combine(directory, name + ".sdobj"), DirectoryTestBase);
        File.WriteAllText(loadingFile.FilePath.FullPath, $"!{PlainTagTypeName()}\nId: 00000000-0000-0000-0000-000000000000\nSerializedVersion:\n  TestPackage: 0.0.1\n");
        return loadingFile;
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
