// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Stride.Core.Serialization.Contents;
using Stride.Core.Storage;
using Xunit;

namespace Stride.Core.Tests.Serialization;

[Collection("Non-Parallel Collection")]
public class ContentIndexMapTests : IDisposable
{
    private readonly List<string> indexNames = [];

    public void Dispose()
    {
        foreach (var indexName in indexNames)
            VirtualFileSystem.FileDelete(VirtualFileSystem.ApplicationDatabasePath + '/' + indexName);
    }

    private string NewIndexName()
    {
        VirtualFileSystem.CreateDirectory(VirtualFileSystem.ApplicationDatabasePath);
        var indexName = "index-" + Guid.NewGuid().ToString("N");
        indexNames.Add(indexName);
        return indexName;
    }

    /// <summary>
    /// Proves that an asset URL round-trips through the index file, including URLs that start with '#'.
    /// </summary>
    [Theory]
    [InlineData("#MainScene")]
    [InlineData("#Scene/MainScene")]
    [InlineData("MainScene")]
    [InlineData("Folder/#Child")]
    public void UrlRoundTripsThroughIndexFile(string url)
    {
        var indexName = NewIndexName();
        var objectId = ObjectId.New();

        using (var writer = ContentIndexMap.NewTool(indexName))
        {
            writer[url] = objectId;
            writer.Save();
        }

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.True(reader.TryGetValue(url, out var id));
        Assert.Equal(objectId, id);
    }

    /// <summary>
    /// Proves that an empty line in the index file is skipped instead of failing the load.
    /// </summary>
    [Fact]
    public void EmptyLinesAreIgnored()
    {
        var indexName = NewIndexName();
        var objectId = ObjectId.New();

        using (var writer = ContentIndexMap.NewTool(indexName))
        {
            writer["MainScene"] = objectId;
            writer.Save();
        }

        using (var stream = VirtualFileSystem.OpenStream(
            VirtualFileSystem.ApplicationDatabasePath + '/' + indexName,
            VirtualFileMode.Append,
            VirtualFileAccess.Write,
            VirtualFileShare.ReadWrite))
        {
            stream.WriteByte((byte)'\n');
            stream.Flush();
        }

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.True(reader.TryGetValue("MainScene", out var id));
        Assert.Equal(objectId, id);
        Assert.Single(reader.GetMergedIdMap());
    }

    /// <summary>
    /// The writer accepts any URL, so the reader must give back every URL the writer accepted. Checks each printable
    /// ASCII character as the first, middle and last character of a URL, all in one index file.
    /// </summary>
    [Fact]
    public void EveryPrintableCharacterRoundTripsAtEveryPosition()
    {
        var indexName = NewIndexName();
        var expected = new Dictionary<string, ObjectId>();
        for (var c = '!'; c <= '~'; c++)
        {
            foreach (var url in new[] { $"{c}Scene", $"Sc{c}ene", $"Scene{c}", $"Folder/{c}Scene" })
                expected[url] = ObjectId.New();
        }

        using (var writer = ContentIndexMap.NewTool(indexName))
        {
            foreach (var entry in expected)
                writer[entry.Key] = entry.Value;
            writer.Save();
        }

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.Equal(
            expected.OrderBy(x => x.Key, StringComparer.Ordinal),
            reader.GetMergedIdMap().OrderBy(x => x.Key, StringComparer.Ordinal));
    }

    /// <summary>
    /// The index is append-only and the last entry of a URL wins. A skipped entry would leave the first build's object.
    /// </summary>
    [Fact]
    public void RebuiltUrlLoadsItsLastObject()
    {
        var indexName = NewIndexName();
        var rebuilt = ObjectId.New();
        foreach (var objectId in new[] { ObjectId.New(), rebuilt })
        {
            using var writer = ContentIndexMap.NewTool(indexName);
            writer["#MainScene"] = objectId;
            writer.Save();
        }

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.Equal(rebuilt, Assert.Single(reader.GetMergedIdMap()).Value);
    }

    /// <summary>
    /// A line that is not an entry is corruption, with or without a leading '#': it is reported, not skipped.
    /// </summary>
    [Theory]
    [InlineData("MainScene")]
    [InlineData("#MainScene")]
    [InlineData("MainScene notAnObjectId")]
    [InlineData("#MainScene notAnObjectId")]
    public void LineThatIsNotAnEntryThrows(string line)
    {
        var indexName = NewIndexName();
        using (var stream = VirtualFileSystem.OpenStream(
            VirtualFileSystem.ApplicationDatabasePath + '/' + indexName,
            VirtualFileMode.Create,
            VirtualFileAccess.Write))
        {
            stream.Write(System.Text.Encoding.UTF8.GetBytes(line + "\n"));
        }

        using var reader = ContentIndexMap.NewTool(indexName);

        Assert.Throws<InvalidOperationException>(() => reader.LoadNewValues());
    }

    /// <summary>
    /// The path a game takes: content written to the object database is still found after the database is reopened.
    /// </summary>
    [Fact]
    public void ReopenedDatabaseFindsContentWhoseUrlStartsWithHash()
    {
        var directory = Directory.CreateTempSubdirectory("stride-content-index-");
        try
        {
            var root = "/content_index_" + Guid.NewGuid().ToString("N");
            using var mount = VirtualFileSystem.MountFileSystem(root, directory.FullName);
            using (var database = new ObjectDatabase(root, "index", loadDefaultBundle: false))
            using (var provider = new DatabaseFileProvider(database))
            using (var stream = provider.OpenStream("#MainScene", VirtualFileMode.Create, VirtualFileAccess.Write))
            {
                stream.WriteByte(42);
            }

            using var reopenedDatabase = new ObjectDatabase(root, "index", loadDefaultBundle: false);
            using var reopened = new DatabaseFileProvider(reopenedDatabase);

            Assert.True(reopened.FileExists("#MainScene"));
            using var content = reopened.OpenStream("#MainScene", VirtualFileMode.Open, VirtualFileAccess.Read);
            Assert.Equal(42, content.ReadByte());
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
