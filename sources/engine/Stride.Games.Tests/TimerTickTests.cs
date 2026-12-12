// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;
using Stride.Games.Time;

namespace Stride.Games.Tests;

public class TimerTickTests
{
    [Fact]
    public void Constructor_Default_StartsAtZero()
    {
        var timerTick = new TimerTick();

        Assert.Equal(TimeSpan.Zero, timerTick.StartTime);
        Assert.Equal(TimeSpan.Zero, timerTick.TotalTime);
        Assert.Equal(TimeSpan.Zero, timerTick.TotalTimeWithPause);
        Assert.Equal(TimeSpan.Zero, timerTick.ElapsedTime);
        Assert.Equal(TimeSpan.Zero, timerTick.ElapsedTimeWithPause);
        Assert.Equal(1.0, timerTick.SpeedFactor);
        Assert.False(timerTick.IsPaused);
    }

    [Fact]
    public void Constructor_WithStartTime_SetsStartTimeAndTotalTime()
    {
        var timerTick = new TimerTick(TimeSpan.FromSeconds(5));

        Assert.Equal(TimeSpan.FromSeconds(5), timerTick.StartTime);
        Assert.Equal(TimeSpan.FromSeconds(5), timerTick.TotalTime);
        Assert.Equal(TimeSpan.Zero, timerTick.ElapsedTime);
        Assert.False(timerTick.IsPaused);
    }

    [Theory]
    [InlineData(0.25)]
    [InlineData(1.5)]
    [InlineData(2.0)]
    [InlineData(0.0)]
    public void SpeedFactor_RoundTrips(double value)
    {
        var timerTick = new TimerTick();

        timerTick.SpeedFactor = value;

        Assert.Equal(value, timerTick.SpeedFactor);
    }

    [Fact]
    public void PauseAndResume_AreCounted()
    {
        var timerTick = new TimerTick();

        timerTick.Pause();
        Assert.True(timerTick.IsPaused);

        timerTick.Pause();
        Assert.True(timerTick.IsPaused);

        timerTick.Resume();
        Assert.True(timerTick.IsPaused);

        timerTick.Resume();
        Assert.False(timerTick.IsPaused);
    }

    [Fact]
    public void Reset_ClearsPauseState()
    {
        var timerTick = new TimerTick();
        timerTick.Pause();
        timerTick.Pause();

        timerTick.Reset();

        Assert.False(timerTick.IsPaused);
    }

    [Fact]
    public void Reset_WithStartTime_SetsStartTimeAndTotalTime()
    {
        var timerTick = new TimerTick();

        timerTick.Reset(TimeSpan.FromSeconds(3));

        Assert.Equal(TimeSpan.FromSeconds(3), timerTick.StartTime);
        Assert.Equal(TimeSpan.FromSeconds(3), timerTick.TotalTime);
    }

    [Fact]
    public void Tick_WhilePaused_KeepsTotalTimeAndZeroesElapsedTime()
    {
        var timerTick = new TimerTick(TimeSpan.FromSeconds(5));
        timerTick.Pause();

        timerTick.Tick();

        Assert.Equal(TimeSpan.FromSeconds(5), timerTick.TotalTime);
        Assert.Equal(TimeSpan.Zero, timerTick.ElapsedTime);
        Assert.True(timerTick.IsPaused);
    }

    [Fact]
    public void Tick_WithZeroSpeedFactor_KeepsTotalTimesAtStartTime()
    {
        var timerTick = new TimerTick(TimeSpan.FromSeconds(5));
        timerTick.SpeedFactor = 0.0;

        timerTick.Tick();

        Assert.Equal(TimeSpan.FromSeconds(5), timerTick.TotalTime);
        Assert.Equal(TimeSpan.FromSeconds(5), timerTick.TotalTimeWithPause);
    }

    [Fact]
    public void Tick_NeverMovesTimeBackwards()
    {
        var timerTick = new TimerTick(TimeSpan.FromSeconds(5));

        timerTick.Tick();
        var first = timerTick.TotalTime;
        Assert.True(first >= TimeSpan.FromSeconds(5));

        timerTick.Tick();

        Assert.True(timerTick.TotalTime >= first);
        Assert.True(timerTick.ElapsedTime >= TimeSpan.Zero);
    }
}
