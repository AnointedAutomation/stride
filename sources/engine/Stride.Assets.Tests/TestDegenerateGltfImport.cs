// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Graphics.Data;
using Stride.Importer.ThreeD;
using Xunit;

namespace Stride.Assets.Tests;

public class TestDegenerateGltfImport
{
    /// <summary>
    /// A glTF whose second primitive is a line loop (mode 2) with fewer indices than the mode needs imports without
    /// killing the process: Assimp drops that primitive, only the good primitive becomes a mesh, and its tangents are
    /// unit length.
    /// </summary>
    [Fact]
    public void ImportsFileWithDegeneratePrimitive()
    {
        var vertices = ImportTriangleAndDegenerateLineLoop();

        Assert.Equal(3, vertices.Count);
        // The surviving mesh is the triangle, not the dropped line loop.
        Assert.Equal(
            new[] { new Vector3(0, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 0, 0) },
            vertices.Select(v => v.Position).OrderBy(p => p.X).ThenBy(p => p.Y).ThenBy(p => p.Z));
        Assert.All(vertices, v => Assert.Equal(1.0f, new Vector3(v.Tangent.X, v.Tangent.Y, v.Tangent.Z).Length(), 3));
    }

    private static List<(Vector3 Position, Vector4 Tangent)> ImportTriangleAndDegenerateLineLoop()
    {
        // A triangle facing +Z with the image's up along +Y (glTF V points down the image).
        var positions = new float[] { 0, 0, 0, 1, 0, 0, 0, 1, 0 };
        var normals = new float[] { 0, 0, 1, 0, 0, 1, 0, 0, 1 };
        var uvs = new float[] { 0, 1, 1, 1, 0, 0 };
        var triangleIndices = new ushort[] { 0, 1, 2 };
        // A line loop needs at least two indices. Assimp drops the primitive with a warning; a build that instead
        // reads past its index buffer brings the process down before any managed code can catch it.
        var lineLoopIndices = new ushort[] { 0 };

        var streams = new (byte[] Data, int ComponentType, int Count, string Type)[]
        {
            (MemoryMarshal.AsBytes(positions.AsSpan()).ToArray(), 5126, 3, "VEC3"),
            (MemoryMarshal.AsBytes(normals.AsSpan()).ToArray(), 5126, 3, "VEC3"),
            (MemoryMarshal.AsBytes(uvs.AsSpan()).ToArray(), 5126, 3, "VEC2"),
            (MemoryMarshal.AsBytes(triangleIndices.AsSpan()).ToArray(), 5123, 3, "SCALAR"),
            (MemoryMarshal.AsBytes(lineLoopIndices.AsSpan()).ToArray(), 5123, 1, "SCALAR"),
        };

        // Each view starts on a 4 byte boundary, which the float streams need anyway.
        var offsets = new int[streams.Length];
        for (var i = 1; i < streams.Length; i++)
            offsets[i] = (offsets[i - 1] + streams[i - 1].Data.Length + 3) & ~3;
        var bytes = new byte[(offsets[^1] + streams[^1].Data.Length + 3) & ~3];
        for (var i = 0; i < streams.Length; i++)
            streams[i].Data.CopyTo(bytes, offsets[i]);

        var gltf = new
        {
            asset = new { version = "2.0" },
            scene = 0,
            scenes = new[] { new { nodes = new[] { 0 } } },
            nodes = new[] { new { mesh = 0 } },
            meshes = new[]
            {
                new
                {
                    primitives = new object[]
                    {
                        new { attributes = new { POSITION = 0, NORMAL = 1, TEXCOORD_0 = 2 }, indices = 3, mode = 4 },
                        // LINE_LOOP, with one index where the mode needs at least two.
                        new { attributes = new { POSITION = 0, NORMAL = 1, TEXCOORD_0 = 2 }, indices = 4, mode = 2 },
                    }
                }
            },
            buffers = new[] { new { byteLength = bytes.Length, uri = "data:application/octet-stream;base64," + Convert.ToBase64String(bytes) } },
            bufferViews = streams.Select((s, i) => new { buffer = 0, byteOffset = offsets[i], byteLength = s.Data.Length }).ToArray(),
            accessors = streams.Select((s, i) => (object)new { bufferView = i, componentType = s.ComponentType, count = s.Count, type = s.Type }).ToArray(),
        };

        var path = Path.Combine(Path.GetTempPath(), $"stride-degenerate-{Guid.NewGuid():N}.gltf");
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(gltf));

            var model = new MeshConverter(null).Convert(path, path, false);
            var mesh = Assert.Single(model.Meshes);
            var binding = mesh.Draw.VertexBuffers[0];

            var elements = binding.Declaration.EnumerateWithOffsets().ToList();
            var tangent = Assert.Single(elements, e => e.VertexElement.SemanticName == "TANGENT");
            Assert.Equal(PixelFormat.R32G32B32A32_Float, tangent.VertexElement.Format);
            var position = Assert.Single(elements, e => e.VertexElement.SemanticName == "POSITION");

            var data = binding.Buffer.GetSerializationData().Content;
            return Enumerable.Range(0, binding.Count).Select(v => binding.Offset + v * binding.Declaration.VertexStride)
                .Select(start => (Position: MemoryMarshal.Read<Vector3>(data.AsSpan(start + position.Offset)), Tangent: MemoryMarshal.Read<Vector4>(data.AsSpan(start + tangent.Offset))))
                .ToList();
        }
        finally { File.Delete(path); }
    }
}
