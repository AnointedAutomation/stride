// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Text;
using Xunit;
using Stride.Core.IO;
using Stride.Core.Serialization.Contents;
using Stride.Core.Storage;

namespace Stride.Core.Tests.Serialization;

[Collection("Non-Parallel Collection")]
public class ContentIndexMapTests
{
    private static string CreateIndexName()
    {
        VirtualFileSystem.CreateDirectory(VirtualFileSystem.ApplicationDatabasePath);
        return "index-" + Guid.NewGuid().ToString("N");
    }

    private static void WriteEntry(string indexName, string url, ObjectId objectId)
    {
        using var writer = ContentIndexMap.NewTool(indexName);
        writer[url] = objectId;
        if (writer.UseTransaction)
        {
            writer.Save();
        }
    }

    /// <summary>
    /// Proves that a URL that starts with '#' survives a write and a read of the index file, like any other URL.
    /// </summary>
    [Theory]
    [InlineData("#MainScene")]
    [InlineData("#Scene/MainScene")]
    [InlineData("MainScene")]
    [InlineData("Folder/#Child")]
    public void UrlRoundTripsThroughIndexFile(string url)
    {
        var indexName = CreateIndexName();
        var objectId = ObjectId.New();

        WriteEntry(indexName, url, objectId);

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.True(reader.TryGetValue(url, out var readId));
        Assert.Equal(objectId, readId);
    }

    /// <summary>
    /// Proves that an empty line in the index file adds no entry and breaks no entry that comes before it.
    /// </summary>
    [Fact]
    public void EmptyLinesAreIgnored()
    {
        var indexName = CreateIndexName();
        var url = "MainScene";
        var objectId = ObjectId.New();
        WriteEntry(indexName, url, objectId);

        using (var stream = VirtualFileSystem.OpenStream(
            VirtualFileSystem.ApplicationDatabasePath + '/' + indexName,
            VirtualFileMode.Open,
            VirtualFileAccess.ReadWrite,
            VirtualFileShare.ReadWrite))
        {
            stream.Position = stream.Length;
            var newLine = Encoding.UTF8.GetBytes("\n");
            stream.Write(newLine, 0, newLine.Length);
        }

        using var reader = ContentIndexMap.NewTool(indexName);
        reader.LoadNewValues();

        Assert.Single(reader.GetValues());
        Assert.True(reader.TryGetValue(url, out var readId));
        Assert.Equal(objectId, readId);
    }
}
