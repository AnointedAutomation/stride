// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Stride.Core.Serialization;
using Stride.Core.Serialization.Contents;
using Stride.Core.Storage;
using Xunit;

namespace Stride.Core.Tests.Serialization;

/// <summary>
/// Raw content of any size, even empty, goes through a bundle unchanged.
/// </summary>
public class BundleRawContentTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ContentShorterThanAChunkHeaderReadsBackFromBundle(bool compressed)
    {
        var directory = Directory.CreateTempSubdirectory("stride-bundle-raw-");
        try
        {
            var root = "/bundle_raw_" + Guid.NewGuid().ToString("N");
            using var mount = VirtualFileSystem.MountFileSystem(root, directory.FullName);
            using var source = new FileOdbBackend(root + "/source", null, false);

            var contents = new Dictionary<ObjectId, byte[]>();
            foreach (var bytes in new byte[][] { [], [1], [1, 2, 3], [1, 2, 3, 4], [1, 2, 3, 4, 5], CreateChunk() })
                contents.Add(source.Write(ObjectId.Empty, new MemoryStream(bytes), bytes.Length, false), bytes);

            var ids = contents.Keys.ToArray();
            var uncompressed = compressed ? new HashSet<ObjectId>() : [.. ids];
            VirtualFileSystem.CreateDirectory(root + "/packed/bundles");
            BundleOdbBackend.CreateBundle(root + "/packed/bundles/default.bundle", source, ids, uncompressed, [], [], false);

            using var packed = new BundleOdbBackend(root + "/packed");
            await packed.LoadBundle("default", new ObjectDatabaseContentIndexMap());

            foreach (var (id, expected) in contents)
            {
                using var stream = packed.OpenStream(id);
                var isChunk = ChunkHeader.Read(new BinarySerializationReader(stream)) is not null;
                Assert.Equal(expected.Length > 5, isChunk);
                if (isChunk)
                    continue;

                Assert.Equal(expected.Length, stream.Length);
                using var actual = new MemoryStream();
                stream.CopyTo(actual);
                Assert.Equal(expected, actual.ToArray());
            }

            packed.UnloadBundle("default", new ObjectDatabaseContentIndexMap());
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    // A header, a 4-byte object and 4 bytes of references
    private static byte[] CreateChunk()
    {
        var stream = new MemoryStream();
        var writer = new BinarySerializationWriter(stream);
        var header = new ChunkHeader { Type = "T" };
        header.Write(writer);
        header.OffsetToObject = (int)stream.Position;
        header.OffsetToReferences = header.OffsetToObject + 4;
        writer.Write(42);
        writer.Write(0);
        stream.Position = 0;
        header.Write(writer);
        writer.Flush();
        return stream.ToArray();
    }
}
