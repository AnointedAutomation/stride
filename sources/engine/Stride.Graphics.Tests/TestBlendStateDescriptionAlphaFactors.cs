// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;

namespace Stride.Graphics.Tests;

/// <summary>
/// The two-argument <see cref="BlendStateDescription"/> constructor writes the alpha form of a color factor
/// into the alpha slots, which is the only form Direct3D accepts there.
/// </summary>
public class TestBlendStateDescriptionAlphaFactors
{
    /// <summary>
    /// Proves that a color factor becomes its alpha form in the alpha slots and stays unchanged in the color slots.
    /// </summary>
    [Theory]
    [InlineData(Blend.SourceColor, Blend.SourceAlpha)]
    [InlineData(Blend.InverseSourceColor, Blend.InverseSourceAlpha)]
    [InlineData(Blend.DestinationColor, Blend.DestinationAlpha)]
    [InlineData(Blend.InverseDestinationColor, Blend.InverseDestinationAlpha)]
    [InlineData(Blend.SecondarySourceColor, Blend.SecondarySourceAlpha)]
    [InlineData(Blend.InverseSecondarySourceColor, Blend.InverseSecondarySourceAlpha)]
    public void Constructor_MapsColorFactorToAlphaFactor(Blend color, Blend expectedAlpha)
    {
        BlendStateDescription description = new(color, color);

        Assert.Equal(color, description.RenderTargets[0].ColorSourceBlend);
        Assert.Equal(color, description.RenderTargets[0].ColorDestinationBlend);
        Assert.Equal(expectedAlpha, description.RenderTargets[0].AlphaSourceBlend);
        Assert.Equal(expectedAlpha, description.RenderTargets[0].AlphaDestinationBlend);
    }

    /// <summary>
    /// Proves that a factor which is already an alpha factor reaches both slots unchanged.
    /// </summary>
    [Theory]
    [InlineData(Blend.Zero)]
    [InlineData(Blend.One)]
    [InlineData(Blend.SourceAlpha)]
    [InlineData(Blend.InverseSourceAlpha)]
    [InlineData(Blend.BlendFactor)]
    [InlineData(Blend.SourceAlphaSaturate)]
    public void Constructor_KeepsNonColorFactors(Blend blend)
    {
        BlendStateDescription description = new(blend, blend);

        Assert.Equal(blend, description.RenderTargets[0].ColorSourceBlend);
        Assert.Equal(blend, description.RenderTargets[0].ColorDestinationBlend);
        Assert.Equal(blend, description.RenderTargets[0].AlphaSourceBlend);
        Assert.Equal(blend, description.RenderTargets[0].AlphaDestinationBlend);
    }

    /// <summary>
    /// Proves that multiply blending, which Direct3D rejects with a color factor in an alpha slot, gets valid alpha factors.
    /// </summary>
    [Fact]
    public void Multiply_HasValidAlphaFactors()
    {
        BlendStateDescription description = new(Blend.DestinationColor, Blend.Zero);

        Assert.Equal(Blend.DestinationColor, description.RenderTargets[0].ColorSourceBlend);
        Assert.Equal(Blend.Zero, description.RenderTargets[0].ColorDestinationBlend);
        Assert.Equal(Blend.DestinationAlpha, description.RenderTargets[0].AlphaSourceBlend);
        Assert.Equal(Blend.Zero, description.RenderTargets[0].AlphaDestinationBlend);
    }
}
