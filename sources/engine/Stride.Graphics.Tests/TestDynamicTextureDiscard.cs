// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Core.Mathematics;
using Stride.Graphics.Regression;

namespace Stride.Graphics.Tests;

/// <summary>
///   <see cref="Texture.SetData{TData}(CommandList, TData[], int, int, ResourceRegion?)"/> on a Dynamic texture uploads the
///   data, where the image memory is device-local and cannot be mapped.
/// </summary>
public class TestDynamicTextureDiscard : GraphicTestGameBase
{
    private const int Size = 4;
    private const int PixelCount = Size * Size;

    /// <summary>
    ///   Proves that SetData on a Dynamic texture reaches the image: GetData returns the 16 distinct colors that were set.
    /// </summary>
    [Fact]
    public void SetDataUploadsDynamicTexture()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;
            var commandList = game.GraphicsContext.CommandList;

            using var texture = Texture.New2D(device, Size, Size, PixelFormat.R8G8B8A8_UNorm, TextureFlags.ShaderResource, usage: GraphicsResourceUsage.Dynamic);

            var expected = new Color[PixelCount];
            for (var i = 0; i < expected.Length; i++)
                expected[i] = new Color((byte) (i * 16), (byte) (255 - i * 16), (byte) (i * 37), (byte) 255);

            texture.SetData(commandList, expected);

            Assert.Equal(expected, texture.GetData<Color>(commandList));
        });
    }

    /// <summary>
    ///   Proves that the second SetData of a Dynamic texture in the same frame wins: GetData returns only the last color.
    /// </summary>
    [Fact]
    public void SetDataTwiceKeepsLastData()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;
            var commandList = game.GraphicsContext.CommandList;

            using var texture = Texture.New2D(device, Size, Size, PixelFormat.R8G8B8A8_UNorm, TextureFlags.ShaderResource, usage: GraphicsResourceUsage.Dynamic);

            var red = new Color[PixelCount];
            var blue = new Color[PixelCount];
            for (var i = 0; i < PixelCount; i++)
            {
                red[i] = Color.Red;
                blue[i] = Color.Blue;
            }

            texture.SetData(commandList, red);
            texture.SetData(commandList, blue);

            Assert.All(texture.GetData<Color>(commandList), pixel => Assert.Equal(Color.Blue, pixel));
        });
    }

    /// <summary>
    ///   Proves that mapping a Dynamic texture for writing fails with a clear error instead of mapping device-local memory.
    /// </summary>
    [Fact]
    public void MapWriteOnDynamicTextureThrows()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;
            var commandList = game.GraphicsContext.CommandList;

            using var texture = Texture.New2D(device, Size, Size, PixelFormat.R8G8B8A8_UNorm, TextureFlags.ShaderResource, usage: GraphicsResourceUsage.Dynamic);

            Assert.Throws<InvalidOperationException>(() => { commandList.MapSubResource(texture, 0, MapMode.Write); });
        });
    }
}
