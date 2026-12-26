// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.IO;
using Stride.Core.Serialization;
using Stride.Core.Serialization.Contents;
using Xunit;

namespace Stride.Core.Tests.Serialization;

/// <summary>
/// The chunk header probe treats data that is too short to be a header as raw content.
/// </summary>
public class ChunkHeaderTests
{
    /// <summary>
    /// An empty stream is raw data with no chunk header, and the probe reads nothing from it.
    /// </summary>
    [Fact]
    public void ReadReturnsNullForEmptyStream()
    {
        var stream = new MemoryStream();

        Assert.Null(ChunkHeader.Read(new BinarySerializationReader(stream)));
        Assert.Equal(0L, stream.Position);
    }

    /// <summary>
    /// A stream shorter than the four-byte magic is raw data, and the probe leaves it at its start.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ReadReturnsNullForStreamShorterThanMagic(int length)
    {
        var stream = new MemoryStream(new byte[length]);

        Assert.Null(ChunkHeader.Read(new BinarySerializationReader(stream)));
        Assert.Equal(0L, stream.Position);
    }

    /// <summary>
    /// A stream that does not start with the magic is raw data, and the probe rewinds the four bytes it read.
    /// </summary>
    [Fact]
    public void ReadReturnsNullAndRewindsForRawData()
    {
        var stream = new MemoryStream([1, 2, 3, 4, 5, 6, 7, 8]);

        Assert.Null(ChunkHeader.Read(new BinarySerializationReader(stream)));
        Assert.Equal(0L, stream.Position);
    }

    /// <summary>
    /// A written header reads back with the same version, type and offsets.
    /// </summary>
    [Fact]
    public void ReadRoundTripsWrittenHeader()
    {
        var header = new ChunkHeader { Type = "T", OffsetToObject = 5, OffsetToReferences = 9 };
        var stream = new MemoryStream();
        var writer = new BinarySerializationWriter(stream);
        header.Write(writer);
        writer.Flush();
        stream.Seek(0, SeekOrigin.Begin);

        var read = ChunkHeader.Read(new BinarySerializationReader(stream));

        Assert.NotNull(read);
        Assert.Equal(header.Version, read.Version);
        Assert.Equal(header.Type, read.Type);
        Assert.Equal(header.OffsetToObject, read.OffsetToObject);
        Assert.Equal(header.OffsetToReferences, read.OffsetToReferences);
    }

    /// <summary>
    /// A stream that starts with the magic but ends inside the header is corrupt, so it still throws.
    /// </summary>
    [Fact]
    public void ReadThrowsWhenHeaderIsTruncated()
    {
        // The magic of a real chunk, then nothing: the header is corrupt rather than raw data.
        var stream = new MemoryStream();
        var writer = new BinarySerializationWriter(stream);
        writer.Write(ChunkHeader.Magic);
        writer.Flush();
        stream.Seek(0, SeekOrigin.Begin);

        Assert.Throws<EndOfStreamException>(() => ChunkHeader.Read(new BinarySerializationReader(stream)));
    }

    /// <summary>
    /// Cuts a real header at every length. Fewer bytes than the magic is raw data, the magic without the whole header
    /// is corruption, and only the whole header is a header.
    /// </summary>
    [Fact]
    public void ReadClassifiesEveryTruncationOfARealHeader()
    {
        var full = new MemoryStream();
        var writer = new BinarySerializationWriter(full);
        new ChunkHeader { Type = "T", OffsetToObject = 5, OffsetToReferences = 9 }.Write(writer);
        writer.Flush();
        var bytes = full.ToArray();

        for (var length = 0; length <= bytes.Length; length++)
        {
            var reader = new BinarySerializationReader(new MemoryStream(bytes[..length]));
            if (length < sizeof(int))
                Assert.Null(ChunkHeader.Read(reader));
            else if (length < bytes.Length)
                Assert.Throws<EndOfStreamException>(() => ChunkHeader.Read(reader));
            else
                Assert.NotNull(ChunkHeader.Read(reader));
        }
    }

    /// <summary>
    /// What counts is the bytes left to read, not the length of the stream: the probe also runs in the middle of one.
    /// </summary>
    [Theory]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(4)]
    public void ReadLeavesRawDataUnreadFromAnyPosition(int position)
    {
        var stream = new MemoryStream(new byte[8]) { Position = position };

        Assert.Null(ChunkHeader.Read(new BinarySerializationReader(stream)));
        Assert.Equal(position, stream.Position);
    }

    /// <summary>
    /// A header in a compressed stream reads back when the stream was not told its uncompressed size.
    /// </summary>
    [Fact]
    public void ReadFindsHeaderInCompressedStreamOfUnknownSize()
    {
        var compressed = new MemoryStream();
        using (var lz4 = new Stride.Core.LZ4.LZ4Stream(compressed, System.IO.Compression.CompressionMode.Compress))
        {
            var writer = new BinarySerializationWriter(lz4);
            new ChunkHeader { Type = "T", OffsetToObject = 5, OffsetToReferences = 9 }.Write(writer);
            writer.Flush();
        }
        using var stream = new Stride.Core.LZ4.LZ4Stream(new MemoryStream(compressed.ToArray()), System.IO.Compression.CompressionMode.Decompress);

        Assert.NotNull(ChunkHeader.Read(new BinarySerializationReader(stream)));
    }
}
