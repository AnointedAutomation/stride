// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Generic;
using Stride.Core;
using Stride.Core.Annotations;
using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Graphics.Data;
using Buffer = Stride.Graphics.Buffer;

namespace Stride.Rendering.ProceduralModels
{
    /// <summary>
    /// Base class for primitive procedural model.
    /// </summary>
    /// <remarks>
    /// When a graphics device is available, the model created by <see cref="Generate(IServiceRegistry)"/> holds vertex and index buffers created on that device.
    /// Those GPU buffers are owned by the caller: removing the entity that uses the model, or letting the model be garbage collected, does not release them.
    /// Dispose them when the model is no longer used:
    /// <code>
    /// foreach (var mesh in model.Meshes)
    /// {
    ///     for (var i = 0; i &lt; mesh.Draw.VertexBuffers.Length; i++)
    ///     {
    ///         mesh.Draw.VertexBuffers[i].Buffer.Dispose();
    ///     }
    ///
    ///     if (mesh.Draw.IndexBuffer != null)
    ///     {
    ///         mesh.Draw.IndexBuffer.Buffer.Dispose();
    ///     }
    /// }
    /// </code>
    /// Models loaded through the <see cref="Stride.Core.Serialization.Contents.ContentManager"/> are not affected.
    /// </remarks>
    [DataContract]
    public abstract class PrimitiveProceduralModelBase : IProceduralModel
    {
        protected PrimitiveProceduralModelBase()
        {
            MaterialInstance = new MaterialInstance();
            UvScale = Vector2.One;
        }

        public void SetMaterial(string name, Material material)
        {
            if (name == "Material")
            {
                MaterialInstance.Material = material;
            }
        }

        [DataMember(510)]
        public Vector3 Scale = Vector3.One;

        /// <summary>
        /// Gets or sets the UV scale.
        /// </summary>
        /// <value>The UV scale</value>
        /// <userdoc>The scale to apply to the UV coordinates of the shape. This can be used to tile a texture on it.</userdoc>
        [DataMember(520)]
        [Display("UV Scale")]
        public Vector2 UvScale { get; set; }

        /// <summary>
        /// Gets or sets the local offset that will be applied to the procedural model's vertexes.
        /// </summary>
        [DataMember(530)]
        public Vector3 LocalOffset { get; set; }

        /// <summary>
        /// Gets or sets the number of texture coordinate channels to generate. A value between 1 and 10, inclusive.
        /// </summary>
        /// <value>
        /// The number of texure coordinate channels.
        /// </value>
        [DataMember(540)]
        [DataMemberRange(minimum: 1, maximum: 10, decimalPlaces: 0)]
        [Display("Number of texture coordinate channels")]
        public int NumberOfTextureCoordinates  { get; set; } = 10;

        /// <summary>
        /// Gets the material instance.
        /// </summary>
        /// <value>The material instance.</value>
        /// <userdoc>The reference material asset to use with this model.</userdoc>
        [DataMember(600)]
        [NotNull]
        [Display("Material")]
        public MaterialInstance MaterialInstance { get; private set; }

        /// <inheritdoc/>
        [DataMemberIgnore]
        public IEnumerable<KeyValuePair<string, MaterialInstance>> MaterialInstances { get { yield return new KeyValuePair<string, MaterialInstance>("Material", MaterialInstance); } }

        /// <summary>
        /// Generates a new model from this procedural model.
        /// </summary>
        /// <param name="services">The services registry, which provides the graphics device that the model's buffers are created on.</param>
        /// <returns>The generated model. Its GPU buffers are owned by the caller.</returns>
        /// <remarks>
        /// When a graphics device is available, the vertex and index buffers of the returned model are GPU resources that the caller must dispose when the model is no longer used; see the remarks on <see cref="PrimitiveProceduralModelBase"/> for how to do it.
        /// </remarks>
        public Model Generate(IServiceRegistry services)
        {
            var model = new Model();

            Generate(services, model);

            return model;
        }

        /// <summary>
        /// Generates the model into an existing <see cref="Model"/> instance.
        /// </summary>
        /// <param name="services">The services registry, which provides the graphics device that the model's buffers are created on.</param>
        /// <param name="model">The model instance to fill with the generated meshes.</param>
        /// <remarks>
        /// When a graphics device is available, the vertex and index buffers added to <paramref name="model"/> are GPU resources that the caller must dispose when the model is no longer used; see the remarks on <see cref="PrimitiveProceduralModelBase"/> for how to do it.
        /// </remarks>
        public void Generate(IServiceRegistry services, Model model)
        {
            ArgumentNullException.ThrowIfNull(model);

            var needsTempDevice = false;
            var graphicsDevice = services?.GetSafeServiceAs<IGraphicsDeviceService>().GraphicsDevice;
            if (graphicsDevice == null)
            {
                graphicsDevice = GraphicsDevice.New();
                needsTempDevice = true;
            }

            var data = CreatePrimitiveMeshData();

            if (data.Vertices.Length == 0)
            {
                throw new InvalidOperationException("Invalid GeometricPrimitive [{0}]. Expecting non-zero Vertices array");
            }

            if (LocalOffset != Vector3.Zero)
            {
                for (var index = 0; index < data.Vertices.Length; index++)
                {
                    data.Vertices[index].Position += LocalOffset;
                }
            }

            //Scale if necessary
            if (Scale != Vector3.One)
            {
                var inverseMatrix = Matrix.Scaling(Scale);
                inverseMatrix.Invert();
                for (var index = 0; index < data.Vertices.Length; index++)
                {
                    data.Vertices[index].Position *= Scale;
                    Vector3.TransformNormal(ref data.Vertices[index].Normal, ref inverseMatrix, out data.Vertices[index].Normal);
                    data.Vertices[index].Normal.Normalize();
                }
            }

            var boundingBox = BoundingBox.Empty;
            for (int i = 0; i < data.Vertices.Length; i++)
                BoundingBox.Merge(ref boundingBox, ref data.Vertices[i].Position, out boundingBox);

            BoundingSphere boundingSphere;
            unsafe
            {
                fixed (void* verticesPtr = data.Vertices)
                    BoundingSphere.FromPoints((IntPtr)verticesPtr, 0, data.Vertices.Length, VertexPositionNormalTexture.Size, out boundingSphere);
            }

            var originalLayout = data.Vertices[0].GetLayout();

            // Generate Tangent/BiNormal vectors
            var resultWithTangentBiNormal = VertexHelper.GenerateTangentBinormal(originalLayout, data.Vertices, data.Indices);

            // Generate Multitexcoords
            var maxTexCoords = MathUtil.Clamp(NumberOfTextureCoordinates, 1, 10) - 1;
            var result = VertexHelper.GenerateMultiTextureCoordinates(resultWithTangentBiNormal, vertexStride: 0, maxTexCoords);

            var meshDraw = new MeshDraw();

            var layout = result.Layout;
            var vertexBufferData = result.VertexBuffer;
            var indices = data.Indices;

            if (indices.Length < 0xFFFF)
            {
                var indicesShort = new ushort[indices.Length];
                for (int i = 0; i < indicesShort.Length; i++)
                {
                    indicesShort[i] = (ushort)indices[i];
                }
                meshDraw.IndexBuffer = new IndexBufferBinding(Buffer.Index.New(graphicsDevice, indicesShort), false, indices.Length);
                if (needsTempDevice)
                {
                    var indexData = BufferData.New(BufferFlags.IndexBuffer, indicesShort);
                    meshDraw.IndexBuffer = new IndexBufferBinding(indexData.ToSerializableVersion(), false, indices.Length);
                }
            }
            else
            {
                if (!graphicsDevice.Features.HasIndex32Bits)
                {
                    throw new InvalidOperationException("Cannot generate more than 65535 indices: this device does not support 32-bit index buffers.");
                }

                meshDraw.IndexBuffer = new IndexBufferBinding(Buffer.Index.New(graphicsDevice, indices), true, indices.Length);
                if (needsTempDevice)
                {
                    var indexData = BufferData.New(BufferFlags.IndexBuffer, indices);
                    meshDraw.IndexBuffer = new IndexBufferBinding(indexData.ToSerializableVersion(), true, indices.Length);
                }
            }

            var vertexBuffer = Buffer.New(graphicsDevice, vertexBufferData, BufferFlags.VertexBuffer, GraphicsResourceUsage.Default);
            meshDraw.VertexBuffers = [ new VertexBufferBinding(vertexBuffer, layout, data.Vertices.Length) ];
            if (needsTempDevice)
            {
                var vertexData = BufferData.New(BufferFlags.VertexBuffer, vertexBufferData);
                meshDraw.VertexBuffers = [ new VertexBufferBinding(vertexData.ToSerializableVersion(), layout, data.Vertices.Length) ];
            }

            meshDraw.DrawCount = indices.Length;
            meshDraw.PrimitiveType = PrimitiveType.TriangleList;

            var mesh = new Mesh { Draw = meshDraw, BoundingBox = boundingBox, BoundingSphere = boundingSphere };

            model.BoundingBox = boundingBox;
            model.BoundingSphere = boundingSphere;
            model.Add(mesh);

            if (MaterialInstance?.Material != null)
            {
                model.Materials.Add(MaterialInstance);
            }

            if (needsTempDevice)
            {
                graphicsDevice.Dispose();
            }
        }

        protected abstract GeometricMeshData<VertexPositionNormalTexture> CreatePrimitiveMeshData();
    }
}
