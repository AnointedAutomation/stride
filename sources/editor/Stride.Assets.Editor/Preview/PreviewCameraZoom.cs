// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Core.Mathematics;

namespace Stride.Assets.Editor.Preview;

/// <summary>
/// The mouse-wheel zoom of the entity asset preview: it keeps the camera at a distance from the target that is a
/// fraction of the previewed asset's bounding sphere radius, so that the asset stays visible and the camera never
/// goes through it.
/// </summary>
internal static class PreviewCameraZoom
{
    /// <summary>The closest the camera gets to the target, as a multiple of the bounding sphere radius.</summary>
    internal const float MinDistanceRadiusRatio = 0.5f;

    /// <summary>The farthest the camera gets from the target, as a multiple of the bounding sphere radius.</summary>
    internal const float MaxDistanceRadiusRatio = 50f;

    /// <summary>
    /// Zooms the camera by <paramref name="wheelDelta"/> notches and keeps the distance between
    /// <see cref="MinDistanceRadiusRatio"/> and <see cref="MaxDistanceRadiusRatio"/> times <paramref name="targetRadius"/>.
    /// </summary>
    /// <param name="distance">The current distance from the target.</param>
    /// <param name="wheelDelta">The wheel delta: positive zooms in, negative zooms out.</param>
    /// <param name="targetRadius">The radius of the previewed asset's bounding sphere.</param>
    /// <returns>The new distance, always positive and finite.</returns>
    internal static float Zoom(float distance, float wheelDelta, float targetRadius)
    {
        // An exponential stays positive and finite for every delta, unlike the division by 1 + wheelDelta / 8 it replaces
        float radius = Math.Max(targetRadius, 2 * MathUtil.ZeroTolerance);
        float next = distance * MathF.Exp(-wheelDelta / 8f);
        return Math.Clamp(next, radius * MinDistanceRadiusRatio, radius * MaxDistanceRadiusRatio);
    }
}
