// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Buffers.Binary;

namespace Stride.Core.Serialization.Contents;

/// <summary>
/// This class describes the header of an asset serialized in a blob file. Its (serialized) size has to remain constant
/// </summary>
public sealed class ChunkHeader
{
    public const int CurrentVersion = 1;

    public const int Magic = 0x43484E4B; // "CHNK"
    public int Version { get; set; }
    public string Type { get; set; }
    public int OffsetToObject { get; set; }
    public int OffsetToReferences { get; set; }

    public ChunkHeader()
    {
        Version = CurrentVersion;
        OffsetToObject = -1;
        OffsetToReferences = -1;
    }

    private ChunkHeader(int version)
    {
        Version = version;
        OffsetToObject = -1;
        OffsetToReferences = -1;
    }

    public void Write(SerializationStream stream)
    {
        stream.Write(Magic);
        stream.Write(Version);
        if (Version == 1)
        {
            stream.Write(Type);
            stream.Write(OffsetToObject);
            stream.Write(OffsetToReferences);
        }
    }

    public static ChunkHeader Read(SerializationStream stream)
    {
        // Data shorter than the magic is not a chunk
        Span<byte> magic = stackalloc byte[sizeof(int)];
        int bytesRead = stream.UnderlyingStream.ReadAtLeast(magic, magic.Length, throwOnEndOfStream: false);
        if (bytesRead < magic.Length || BinaryPrimitives.ReadInt32LittleEndian(magic) != Magic)
        {
            // Rewind
            stream.UnderlyingStream.Seek(-bytesRead, SeekOrigin.Current);
            return null;
        }

        int version = stream.ReadInt32();
        var header = new ChunkHeader(version);
        if (version == 1)
        {
            header.Type = stream.ReadString();
            header.OffsetToObject = stream.ReadInt32();
            header.OffsetToReferences = stream.ReadInt32();
        }
        return header;
    }
}