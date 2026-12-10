// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Core.Mathematics;
using Stride.Rendering.ComputeEffect.LambertianPrefiltering;
using Xunit;

namespace Stride.Engine.Tests;

/// <summary>
/// The group counts of the Lambertian SH prefiltering second pass fit the device limit of 65535 groups per dimension.
/// </summary>
public class LambertianPrefilteringSHGroupCountTests
{
    /// <summary>
    /// Proves that a group count within the device limit is dispatched on Y alone, so ordinary cubemaps keep the plain one-dimensional dispatch.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(65535)]
    public void SmallCounts_StayOnY(int groupCount)
    {
        Int2 groupCounts = LambertianPrefilteringSH.ComputePass2GroupCounts(groupCount);

        Assert.Equal(1, groupCounts.X);
        Assert.Equal(groupCount, groupCounts.Y);
    }

    /// <summary>
    /// Proves that a group count over the device limit is spread over X and Y without losing or adding a group,
    /// so a huge cubemap stays inside the limits while the shader still reads the same number of groups.
    /// </summary>
    [Theory]
    [InlineData(65536)]
    [InlineData(131072)]
    [InlineData(196608)]
    [InlineData(1 << 22)]
    public void LargeCounts_SplitAcrossXAndY(int groupCount)
    {
        Int2 groupCounts = LambertianPrefilteringSH.ComputePass2GroupCounts(groupCount);

        Assert.Equal(groupCount, groupCounts.X * groupCounts.Y);
        Assert.InRange(groupCounts.X, 1, 65535);
        Assert.InRange(groupCounts.Y, 1, 65535);
    }

    /// <summary>
    /// Proves that a group count over the device limit that cannot be halved evenly is refused with a clear exception
    /// instead of being dispatched with a lost or duplicated group.
    /// </summary>
    [Fact]
    public void OddCountOverLimit_Throws()
    {
        Assert.Throws<NotSupportedException>(() => LambertianPrefilteringSH.ComputePass2GroupCounts(65537));
    }
}
