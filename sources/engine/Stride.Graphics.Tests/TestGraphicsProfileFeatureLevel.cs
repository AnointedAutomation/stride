// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_GRAPHICS_API_DIRECT3D

using System;

using Silk.NET.Core.Native;

using Xunit;

namespace Stride.Graphics.Tests;

/// <summary>
///   The Direct3D feature level a graphics profile asks for, in particular level 11.2 that has no feature level of its own.
/// </summary>
public class TestGraphicsProfileFeatureLevel
{
    /// <summary>
    ///   Proves that every graphics profile maps to the feature level of the same revision, and that level 11.2 runs on
    ///   feature level 11_1 because Direct3D has no 11_2.
    /// </summary>
    [Theory]
    [InlineData(GraphicsProfile.Level_9_1, D3DFeatureLevel.Level91)]
    [InlineData(GraphicsProfile.Level_9_2, D3DFeatureLevel.Level92)]
    [InlineData(GraphicsProfile.Level_9_3, D3DFeatureLevel.Level93)]
    [InlineData(GraphicsProfile.Level_10_0, D3DFeatureLevel.Level100)]
    [InlineData(GraphicsProfile.Level_10_1, D3DFeatureLevel.Level101)]
    [InlineData(GraphicsProfile.Level_11_0, D3DFeatureLevel.Level110)]
    [InlineData(GraphicsProfile.Level_11_1, D3DFeatureLevel.Level111)]
    [InlineData(GraphicsProfile.Level_11_2, D3DFeatureLevel.Level111)]
    public void ToFeatureLevel_MapsEveryProfile(GraphicsProfile profile, D3DFeatureLevel expected)
    {
        Assert.Equal(expected, profile.ToFeatureLevel());
    }

    /// <summary>
    ///   Proves that the array overload maps every item through the same rules instead of reinterpreting the memory.
    /// </summary>
    [Fact]
    public void ToFeatureLevel_Array_MapsEachItem()
    {
        var featureLevels = new[] { GraphicsProfile.Level_11_2, GraphicsProfile.Level_10_0 }.ToFeatureLevel();

        Assert.Equal(new[] { D3DFeatureLevel.Level111, D3DFeatureLevel.Level100 }, featureLevels);
    }

    /// <summary>
    ///   Proves that the span overload, which the display mode lookup uses, maps every item through the same rules.
    /// </summary>
    [Fact]
    public void ToFeatureLevel_Span_MapsEachItem()
    {
        var profiles = new[] { GraphicsProfile.Level_11_2, GraphicsProfile.Level_11_0 };

        Assert.Equal(new[] { D3DFeatureLevel.Level111, D3DFeatureLevel.Level110 }, profiles.AsSpan().ToFeatureLevel());
    }

    /// <summary>
    ///   Proves that a value outside the enum throws instead of being handed to Direct3D as a feature level.
    /// </summary>
    [Fact]
    public void ToFeatureLevel_UnknownValue_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((GraphicsProfile) 0xB300).ToFeatureLevel());
    }

    /// <summary>
    ///   Proves that an adapter able to create a 11_1 device also reports level 11.2 as supported.
    /// </summary>
    [SkippableFact]
    public void Adapter_SupportsLevel_11_2_WhenItSupportsLevel_11_1()
    {
        var adapter = GraphicsAdapterFactory.Adapters[0];
        Skip.IfNot(adapter.IsProfileSupported(GraphicsProfile.Level_11_1), "The first adapter does not support feature level 11_1.");

        Assert.True(adapter.IsProfileSupported(GraphicsProfile.Level_11_2));
    }
}

#endif
