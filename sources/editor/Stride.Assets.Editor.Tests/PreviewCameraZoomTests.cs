// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Editor.Preview;

namespace Stride.Assets.Editor.Tests;

/// <summary>
/// The mouse-wheel zoom of the entity asset preview: it stays between a fraction of the previewed asset's bounding
/// sphere radius, and no wheel delta makes the distance infinite or negative.
/// </summary>
public class PreviewCameraZoomTests
{
    /// <summary>Proves that a wheel delta of 0 leaves the camera at its current distance.</summary>
    [Fact]
    public void Zoom_ZeroDelta_KeepsDistance()
    {
        float distance = PreviewCameraZoom.Zoom(10f, 0f, 5f);

        Assert.Equal(10f, distance, 1e-4f);
    }

    /// <summary>Proves that the sign of the wheel delta is the direction of the zoom: one notch toward the user
    /// brings the camera closer, one notch away from the user moves it farther.</summary>
    [Fact]
    public void Zoom_SmallDelta_MovesCloserAndFarther()
    {
        float closer = PreviewCameraZoom.Zoom(10f, 1f, 5f);
        float farther = PreviewCameraZoom.Zoom(10f, -1f, 5f);

        Assert.True(closer < 10f, $"Zooming in moved the camera to {closer} instead of closer than 10.");
        Assert.True(farther > 10f, $"Zooming out moved the camera to {farther} instead of farther than 10.");
    }

    /// <summary>Proves that a large wheel delta in one frame still gives a finite, positive distance, clamped to the
    /// farthest allowed: the old formula gave an infinite or a negative distance from a delta of -8 or less.</summary>
    [Theory]
    [InlineData(-8f)]
    [InlineData(-16f)]
    [InlineData(-1000f)]
    public void Zoom_LargeNegativeDelta_IsFiniteAndPositive(float wheelDelta)
    {
        float distance = PreviewCameraZoom.Zoom(10f, wheelDelta, 5f);

        Assert.True(float.IsFinite(distance), $"Zooming out by {wheelDelta} gave {distance}.");
        Assert.True(distance > 0f, $"Zooming out by {wheelDelta} gave {distance}.");
        Assert.True(distance <= 5f * PreviewCameraZoom.MaxDistanceRadiusRatio, $"Zooming out by {wheelDelta} gave {distance}, past the farthest allowed distance.");
    }

    /// <summary>Proves that zooming in repeatedly stops at the minimum distance, half the bounding sphere radius,
    /// instead of the camera entering the asset.</summary>
    [Fact]
    public void Zoom_RepeatedZoomIn_StopsAtMinimum()
    {
        float distance = 10f;
        for (int i = 0; i < 500; i++)
            distance = PreviewCameraZoom.Zoom(distance, 1f, 5f);

        Assert.Equal(5f * PreviewCameraZoom.MinDistanceRadiusRatio, distance, 1e-4f);
    }

    /// <summary>Proves that zooming out repeatedly stops at the maximum distance, fifty times the bounding sphere
    /// radius, instead of the asset shrinking to a dot.</summary>
    [Fact]
    public void Zoom_RepeatedZoomOut_StopsAtMaximum()
    {
        float distance = 10f;
        for (int i = 0; i < 500; i++)
            distance = PreviewCameraZoom.Zoom(distance, -1f, 5f);

        Assert.Equal(5f * PreviewCameraZoom.MaxDistanceRadiusRatio, distance, 1e-4f);
    }

    /// <summary>Proves that an asset with no volume, whose bounding sphere radius is 0, still leaves the camera at a
    /// positive distance rather than at the target's center.</summary>
    [Fact]
    public void Zoom_ZeroRadius_StillPositive()
    {
        float distance = PreviewCameraZoom.Zoom(1f, 100f, 0f);

        Assert.True(distance > 0f, $"The distance was {distance}.");
    }
}
