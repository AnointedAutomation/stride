// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Stride.Core.Serialization.Contents;
using Stride.Core.Storage;
using Xunit;

namespace Stride.Core.Tests.Serialization;

[Collection("Non-Parallel Collection")]
public class ContentIndexMapTests
{
    private static string NewIndexName()
    {
        VirtualFileSystem.CreateDirectory(VirtualFileSystem.ApplicationDatabasePath);
        return "index-" + Guid.NewGuid().ToString("N");
    }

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
}
