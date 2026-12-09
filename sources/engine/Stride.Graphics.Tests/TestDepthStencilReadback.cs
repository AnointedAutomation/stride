// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Graphics.Regression;

namespace Stride.Graphics.Tests;

public class TestDepthStencilReadback : GraphicTestGameBase
{
    /// <summary>
    ///   Proves that reading back a combined depth-stencil texture throws <see cref="NotSupportedException"/> on
    ///   Direct3D 12 and Vulkan, which copy one plane at a time, and still reads back on Direct3D 11.
    /// </summary>
    [SkippableFact]
    public void GetDataOnCombinedDepthStencilThrows()
    {
        PerformTest(
            game =>
            {
                var device = game.GraphicsDevice;
                var commandList = game.GraphicsContext.CommandList;

                Skip.If(GraphicsDevice.Platform == GraphicsPlatform.Null, "The null device has no readback.");

                using var texture = Texture.New2D(device, 4, 4, PixelFormat.D24_UNorm_S8_UInt, TextureFlags.DepthStencil | TextureFlags.ShaderResource);

                if (GraphicsDevice.Platform is GraphicsPlatform.Vulkan or GraphicsPlatform.Direct3D12)
                {
                    var exception = Assert.Throws<NotSupportedException>(() => texture.GetData<byte>(commandList));

                    Assert.Contains("D24_UNorm_S8_UInt", exception.Message);
                    Assert.Contains($"{GraphicsDevice.Platform}", exception.Message);
                }
                else
                {
                    // Direct3D 11 copies the depth and stencil planes of a combined format in a single copy.
                    texture.GetData<byte>(commandList);
                }
            },
            GraphicsProfile.Level_10_0);
    }

    /// <summary>
    ///   Proves that only the formats storing depth and stencil together count as combined, so depth-only formats
    ///   keep going through the staging copy as before.
    /// </summary>
    [Theory]
    [InlineData(PixelFormat.D24_UNorm_S8_UInt, true)]
    [InlineData(PixelFormat.D32_Float_S8X24_UInt, true)]
    [InlineData(PixelFormat.D32_Float, false)]
    [InlineData(PixelFormat.D16_UNorm, false)]
    public void HasDepthAndStencilMatchesTheFormat(PixelFormat format, bool expected)
    {
        Assert.Equal(expected, format.HasDepthAndStencil);
    }
}
