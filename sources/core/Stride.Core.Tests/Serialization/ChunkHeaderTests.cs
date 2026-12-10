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
}
