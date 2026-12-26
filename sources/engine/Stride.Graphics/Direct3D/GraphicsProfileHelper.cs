// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_GRAPHICS_API_DIRECT3D

using System;

using Silk.NET.Core.Native;

namespace Stride.Graphics;

/// <summary>
///   Provides utility methods for converting between <see cref="GraphicsProfile"/> and <see cref="D3DFeatureLevel"/>.
/// </summary>
internal static class GraphicsProfileHelper
{
    /// <summary>
    ///   Converts an array of <see cref="GraphicsProfile"/>s to an array of corresponding <see cref="D3DFeatureLevel"/>s.
    /// </summary>
    /// <param name="profiles">An array of <see cref="GraphicsProfile"/>s to convert.</param>
    /// <returns>An array of Direct3D <see cref="D3DFeatureLevel"/>s, or <see langword="null"/> if <paramref name="profiles"/> is <see langword="null"/> or empty.</returns>
    public static D3DFeatureLevel[] ToFeatureLevel(this GraphicsProfile[] profiles) => profiles is null ? null : ToFeatureLevel((ReadOnlySpan<GraphicsProfile>) profiles);

    /// <summary>
    ///   Converts a span of <see cref="GraphicsProfile"/>s to an array of corresponding <see cref="D3DFeatureLevel"/>s.
    /// </summary>
    /// <param name="profiles">A span of <see cref="GraphicsProfile"/>s to convert.</param>
    /// <returns>An array of Direct3D <see cref="D3DFeatureLevel"/>s, or <see langword="null"/> if <paramref name="profiles"/> is empty.</returns>
    public static D3DFeatureLevel[] ToFeatureLevel(this ReadOnlySpan<GraphicsProfile> profiles)
    {
        if (profiles.IsEmpty)
            return null;

        D3DFeatureLevel[] featureLevels = new D3DFeatureLevel[profiles.Length];
        for (int i = 0; i < profiles.Length; i++)
            featureLevels[i] = profiles[i].ToFeatureLevel();
        return featureLevels;
    }

    /// <summary>
    ///   Converts a <see cref="GraphicsProfile"/> to its corresponding <see cref="D3DFeatureLevel"/>.
    /// </summary>
    /// <param name="profile">A <see cref="GraphicsProfile"/> to convert.</param>
    /// <returns>A Direct3D <see cref="D3DFeatureLevel"/>.</returns>
    /// <remarks>
    ///   Level 11.2 is an API revision that Direct3D runs on feature level 11_1: there is no 11_2 feature level.
    /// </remarks>
    public static D3DFeatureLevel ToFeatureLevel(this GraphicsProfile profile) => profile switch
    {
        GraphicsProfile.Level_9_1 => D3DFeatureLevel.Level91,
        GraphicsProfile.Level_9_2 => D3DFeatureLevel.Level92,
        GraphicsProfile.Level_9_3 => D3DFeatureLevel.Level93,
        GraphicsProfile.Level_10_0 => D3DFeatureLevel.Level100,
        GraphicsProfile.Level_10_1 => D3DFeatureLevel.Level101,
        GraphicsProfile.Level_11_0 => D3DFeatureLevel.Level110,
        GraphicsProfile.Level_11_1 => D3DFeatureLevel.Level111,
        GraphicsProfile.Level_11_2 => D3DFeatureLevel.Level111,
        _ => throw new ArgumentOutOfRangeException(nameof(profile), profile, "No Direct3D feature level corresponds to this graphics profile."),
    };

    /// <summary>
    ///   Converts a <see cref="D3DFeatureLevel"/> to its corresponding <see cref="GraphicsProfile"/>.
    /// </summary>
    /// <param name="level">A <see cref="D3DFeatureLevel"/> to convert.</param>
    /// <returns>A Stride <see cref="GraphicsProfile"/>.</returns>
    public static GraphicsProfile FromFeatureLevel(D3DFeatureLevel level) => (GraphicsProfile) level;
}

#endif
