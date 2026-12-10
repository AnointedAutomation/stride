// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Xunit;
using Stride.Core.MicroThreading;

namespace Stride.Core.Tests;

[Collection("Non-Parallel Collection")]
public class TestSwitchToAwaiter
{
    /// <summary>Proves that awaiting <see cref="SwitchToAwaiter"/> schedules the continuation as a micro thread that runs inside the target scheduler on its next <see cref="Scheduler.Run"/>.</summary>
    [Fact]
    public void AwaitingSwitchTo_RunsTheContinuationInsideTheSchedulerOnNextRun()
    {
        var scheduler = new Scheduler();
        MicroThread? continuationThread = null;
        var continued = false;

        var task = SwitchAndRecord(scheduler, t =>
        {
            continuationThread = t;
            continued = true;
        });

        Assert.False(continued);
        Assert.Single(scheduler.MicroThreads);

        scheduler.Run();

        Assert.True(continued);
        Assert.NotNull(continuationThread);
        Assert.Same(scheduler, continuationThread.Scheduler);
        Assert.True(task.IsCompletedSuccessfully);
    }

    /// <summary>Proves that <see cref="SwitchToAwaiter"/> is never completed synchronously and returns itself from <c>GetAwaiter</c>, so awaiting it always yields.</summary>
    [Fact]
    public void SwitchToAwaiter_IsNeverCompletedSynchronously()
    {
        Assert.False(new SwitchToAwaiter(new Scheduler()).IsCompleted);

        var awaiter = new SwitchToAwaiter(new Scheduler());
        Assert.Same(awaiter, awaiter.GetAwaiter());
    }

    private static async Task SwitchAndRecord(Scheduler scheduler, Action<MicroThread?> record)
    {
        using (await new SwitchToAwaiter(scheduler))
        {
            record(Scheduler.CurrentMicroThread);
        }
    }
}
