// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Graphics;
using Stride.Graphics.GeometricPrimitives;
using Stride.Rendering;

namespace Stride.Extensions
{
    /// <summary>
    /// An extension class for the <see cref="GeometricPrimitive"/>
    /// </summary>
    public static class GeometricPrimitiveExtensions
    {
        /// <summary>
        /// Creates a <see cref="MeshDraw"/> from the vertices and indices of this primitive.
        /// </summary>
        /// <typeparam name="T">The vertex type of the primitive.</typeparam>
        /// <param name="primitive">The primitive to convert.</param>
        /// <returns>A mesh draw with the primitive's vertex and index buffers.</returns>
        /// <remarks>
        /// The vertex buffer holds only the fields of <typeparamref name="T"/>: no tangents or bitangents are generated, so a material with a normal map renders wrong on it. To get tangents, use a procedural model based on <see cref="Stride.Rendering.ProceduralModels.PrimitiveProceduralModelBase"/>, which generates them.
        /// </remarks>
        public static MeshDraw ToMeshDraw<T>(this GeometricPrimitive<T> primitive) where T : unmanaged, IVertex
        {
            var vertexBufferBinding = new VertexBufferBinding(primitive.VertexBuffer, new T().GetLayout(), primitive.VertexBuffer.ElementCount);
            var indexBufferBinding = new IndexBufferBinding(primitive.IndexBuffer, primitive.IsIndex32Bits, primitive.IndexBuffer.ElementCount);
            var data = new MeshDraw
            {
                StartLocation = 0, 
                PrimitiveType = PrimitiveType.TriangleList, 
                VertexBuffers = new[] { vertexBufferBinding }, 
                IndexBuffer = indexBufferBinding, 
                DrawCount = primitive.IndexBuffer.ElementCount,
            };

            return data;
        }
    }
}
