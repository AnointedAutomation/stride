// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;

namespace Stride.Games.Tests;

public class GameTimeTests
{
    [Fact]
    public void Constructor_Default_StartsAtZeroWithFactorOne()
    {
        var gameTime = new GameTime();

        Assert.Equal(TimeSpan.Zero, gameTime.Total);
        Assert.Equal(TimeSpan.Zero, gameTime.Elapsed);
        Assert.Equal(TimeSpan.Zero, gameTime.WarpElapsed);
        Assert.Equal(TimeSpan.Zero, gameTime.TimePerFrame);
        Assert.Equal(0, gameTime.FrameCount);
        Assert.Equal(0f, gameTime.FramePerSecond);
        Assert.False(gameTime.FramePerSecondUpdated);
        Assert.Equal(1.0, gameTime.Factor);
    }

    [Fact]
    public void Constructor_WithTimes_SetsTotalAndElapsed()
    {
        var gameTime = new GameTime(TimeSpan.FromSeconds(5), TimeSpan.FromMilliseconds(16));

        Assert.Equal(TimeSpan.FromSeconds(5), gameTime.Total);
        Assert.Equal(TimeSpan.FromMilliseconds(16), gameTime.Elapsed);
        Assert.Equal(0, gameTime.FrameCount);
        Assert.False(gameTime.FramePerSecondUpdated);
        Assert.Equal(1.0, gameTime.Factor);
    }

    [Theory]
    [InlineData(2.5, 2.5)]
    [InlineData(0.5, 0.5)]
    [InlineData(0.0, 0.0)]
    [InlineData(-1.0, 0.0)]
    [InlineData(-0.25, 0.0)]
    public void Factor_Set_StoresPositiveValuesAndClampsOthersToZero(double value, double expected)
    {
        var gameTime = new GameTime();

        gameTime.Factor = value;

        Assert.Equal(expected, gameTime.Factor);
    }

    [Fact]
    public void ResetTimeFactor_RestoresFactorToOne()
    {
        var gameTime = new GameTime();
        gameTime.Factor = 3.0;

        gameTime.ResetTimeFactor();

        Assert.Equal(1.0, gameTime.Factor);

        gameTime.Factor = 0.0;

        gameTime.ResetTimeFactor();

        Assert.Equal(1.0, gameTime.Factor);
    }

    [Fact]
    public void Update_SetsTotalElapsedAndIncrementsFrameCount()
    {
        var gameTime = new GameTime();

        gameTime.Update(TimeSpan.FromSeconds(10), TimeSpan.FromMilliseconds(20), true);

        Assert.Equal(TimeSpan.FromSeconds(10), gameTime.Total);
        Assert.Equal(TimeSpan.FromMilliseconds(20), gameTime.Elapsed);
        Assert.Equal(1, gameTime.FrameCount);
        Assert.False(gameTime.FramePerSecondUpdated);
    }

    [Fact]
    public void Update_WithoutIncrement_DoesNotCountFrame()
    {
        var gameTime = new GameTime();

        gameTime.Update(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(20), false);

        Assert.Equal(TimeSpan.FromSeconds(1), gameTime.Total);
        Assert.Equal(TimeSpan.FromMilliseconds(20), gameTime.Elapsed);
        Assert.Equal(0, gameTime.FrameCount);
        Assert.False(gameTime.FramePerSecondUpdated);
    }

    [Fact]
    public void Update_FrameCount_CountsOnlyIncrementingUpdates()
    {
        var gameTime = new GameTime();

        gameTime.Update(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(10), true);
        gameTime.Update(TimeSpan.FromSeconds(2), TimeSpan.FromMilliseconds(10), false);
        gameTime.Update(TimeSpan.FromSeconds(3), TimeSpan.FromMilliseconds(10), true);

        Assert.Equal(2, gameTime.FrameCount);
        Assert.Equal(TimeSpan.FromSeconds(3), gameTime.Total);
    }

    [Theory]
    [InlineData(1.0, 20, 20)]
    [InlineData(0.5, 20, 10)]
    [InlineData(2.0, 20, 40)]
    [InlineData(0.0, 20, 0)]
    public void Update_WarpElapsed_IsElapsedMultipliedByFactor(double factor, int elapsedMs, int expectedWarpMs)
    {
        var gameTime = new GameTime();
        gameTime.Factor = factor;

        gameTime.Update(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(elapsedMs), true);

        Assert.Equal(TimeSpan.FromMilliseconds(expectedWarpMs), gameTime.WarpElapsed);
    }

    [Fact]
    public void Update_FramePerSecondUpdated_IsTrueOnlyAfterMoreThanOneSecondAccumulated()
    {
        var gameTime = new GameTime();

        gameTime.Update(TimeSpan.FromSeconds(0.5), TimeSpan.FromMilliseconds(500), true);
        Assert.False(gameTime.FramePerSecondUpdated);

        gameTime.Update(TimeSpan.FromSeconds(1.0), TimeSpan.FromMilliseconds(500), true);
        Assert.False(gameTime.FramePerSecondUpdated);
        Assert.Equal(0f, gameTime.FramePerSecond);
        Assert.Equal(TimeSpan.Zero, gameTime.TimePerFrame);

        gameTime.Update(TimeSpan.FromSeconds(1.5), TimeSpan.FromMilliseconds(500), true);
        Assert.True(gameTime.FramePerSecondUpdated);
        Assert.True(gameTime.FramePerSecond > 0f);
        Assert.True(gameTime.TimePerFrame > TimeSpan.Zero);

        gameTime.Update(TimeSpan.FromSeconds(2.0), TimeSpan.FromMilliseconds(500), true);
        Assert.False(gameTime.FramePerSecondUpdated);
        Assert.Equal(4, gameTime.FrameCount);
    }

    [Fact]
    public void Reset_SetsTotalAndClearsElapsedAndFrameCount()
    {
        var gameTime = new GameTime();
        gameTime.Update(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(20), true);
        gameTime.Update(TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(20), true);
        gameTime.Factor = 2.0;

        gameTime.Reset(TimeSpan.FromSeconds(7));

        Assert.Equal(TimeSpan.FromSeconds(7), gameTime.Total);
        Assert.Equal(TimeSpan.Zero, gameTime.Elapsed);
        Assert.Equal(TimeSpan.Zero, gameTime.WarpElapsed);
        Assert.Equal(0, gameTime.FrameCount);
        Assert.False(gameTime.FramePerSecondUpdated);
        Assert.Equal(2.0, gameTime.Factor);
    }

    [Fact]
    public void Reset_ClearsAccumulatedFrameTime()
    {
        var gameTime = new GameTime();

        gameTime.Update(TimeSpan.FromSeconds(0.5), TimeSpan.FromMilliseconds(500), true);
        gameTime.Update(TimeSpan.FromSeconds(1.0), TimeSpan.FromMilliseconds(500), true);

        gameTime.Reset(TimeSpan.Zero);

        gameTime.Update(TimeSpan.FromSeconds(0.5), TimeSpan.FromMilliseconds(500), true);
        Assert.False(gameTime.FramePerSecondUpdated);

        gameTime.Update(TimeSpan.FromSeconds(1.0), TimeSpan.FromMilliseconds(500), true);
        Assert.False(gameTime.FramePerSecondUpdated);

        gameTime.Update(TimeSpan.FromSeconds(1.5), TimeSpan.FromMilliseconds(500), true);
        Assert.True(gameTime.FramePerSecondUpdated);
    }
}
