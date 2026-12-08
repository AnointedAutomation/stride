// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Xunit;
using Stride.Core.MicroThreading;

namespace Stride.Core.Tests;

[Collection("Non-Parallel Collection")]
public class TestScheduler
{
    [Fact]
    public void Run_ExecutesMicroThreadsInAddOrderAndForgetsThem()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        var first = scheduler.Add(() => { order.Add("first"); return Task.CompletedTask; });
        var second = scheduler.Add(() => { order.Add("second"); return Task.CompletedTask; });

        scheduler.Run();

        Assert.Equal(new[] { "first", "second" }, order);
        Assert.Equal(MicroThreadState.Completed, first.State);
        Assert.Equal(MicroThreadState.Completed, second.State);
        Assert.Empty(scheduler.MicroThreads);
    }

    [Fact]
    public void Run_StartsMicroThreadsWithTheLowestPriorityValueFirst()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        var high = scheduler.Create();
        high.Priority = 10;
        high.Start(() => { order.Add("high"); return Task.CompletedTask; });

        var low = scheduler.Create();
        low.Priority = -5;
        low.Start(() => { order.Add("low"); return Task.CompletedTask; });

        scheduler.Run();

        Assert.Equal(new[] { "low", "high" }, order);
    }

    [Fact]
    public void ScheduleModeFirst_InsertsTheMicroThreadBeforeEarlierOnes()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        scheduler.Add(() => { order.Add("added-last"); return Task.CompletedTask; });
        scheduler.Create().Start(() => { order.Add("added-first"); return Task.CompletedTask; }, ScheduleMode.First);

        scheduler.Run();

        Assert.Equal(new[] { "added-first", "added-last" }, order);
    }

    [Fact]
    public void Yield_LetsAnotherPendingMicroThreadRunBeforeResuming()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        var yielder = scheduler.Add(async () =>
        {
            order.Add("yield");
            await Scheduler.Yield();
            order.Add("resume");
        });

        scheduler.Add(() => { order.Add("other"); return Task.CompletedTask; });

        scheduler.Run();

        Assert.Equal(new[] { "yield", "other", "resume" }, order);
        Assert.Equal(MicroThreadState.Completed, yielder.State);
    }

    [Fact]
    public void NextFrame_ResumesOncePerRun()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        var microThread = scheduler.Add(async () =>
        {
            Scheduler? current = Scheduler.Current;
            Assert.NotNull(current);
            order.Add("frame-1");
            await current.NextFrame();
            order.Add("frame-2");
            await current.NextFrame();
            order.Add("frame-3");
        });

        scheduler.Run();
        Assert.Equal(new[] { "frame-1" }, order);
        Assert.Equal(MicroThreadState.Running, microThread.State);

        scheduler.Run();
        Assert.Equal(new[] { "frame-1", "frame-2" }, order);

        scheduler.Run();
        Assert.Equal(new[] { "frame-1", "frame-2", "frame-3" }, order);
        Assert.Equal(MicroThreadState.Completed, microThread.State);
    }

    [Fact]
    public void Cancel_EndsTheMicroThreadAsCanceledAtItsNextResume()
    {
        var scheduler = new Scheduler();
        var microThread = scheduler.Add(async () =>
        {
            Scheduler? current = Scheduler.Current;
            Assert.NotNull(current);
            while (true)
                await current.NextFrame();
        });

        scheduler.Run();
        Assert.Equal(MicroThreadState.Running, microThread.State);

        // Cancelling only signals the token, the micro thread stops the next time it resumes
        microThread.Cancel();
        Assert.Equal(MicroThreadState.Running, microThread.State);

        scheduler.Run();
        Assert.Equal(MicroThreadState.Canceled, microThread.State);
        Assert.IsType<OperationCanceledException>(microThread.Exception);
    }

    [Fact]
    public void UnhandledException_IsThrownOutOfRun()
    {
        var scheduler = new Scheduler();
        var microThread = scheduler.Add(() => throw new InvalidOperationException("boom"));

        var exception = Assert.Throws<InvalidOperationException>(() => scheduler.Run());

        Assert.Equal("boom", exception.Message);
        Assert.Equal(MicroThreadState.Failed, microThread.State);
        Assert.Same(exception, microThread.Exception);
        Assert.Empty(scheduler.MicroThreads);
    }

    [Fact]
    public void UnhandledException_WithIgnoreExceptionsFlag_IsRecordedButNotThrown()
    {
        var scheduler = new Scheduler();
        var microThread = scheduler.Add(() => throw new InvalidOperationException("boom"), MicroThreadFlags.IgnoreExceptions);

        scheduler.Run();

        Assert.Equal(MicroThreadState.Failed, microThread.State);
        Assert.IsType<InvalidOperationException>(microThread.Exception);
    }

    [Fact]
    public void OperationCanceledException_EndsTheMicroThreadAsCanceledWithoutThrowing()
    {
        var scheduler = new Scheduler();
        var microThread = scheduler.Add(() => throw new OperationCanceledException());

        scheduler.Run();

        Assert.Equal(MicroThreadState.Canceled, microThread.State);
        Assert.IsType<OperationCanceledException>(microThread.Exception);
    }

    [Fact]
    public void WhenAll_ResumesOnlyAfterEveryMicroThreadCompleted()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();

        var first = scheduler.Create();
        var second = scheduler.Create();
        var waiter = scheduler.Create();

        waiter.Start(async () =>
        {
            await scheduler.WhenAll(first, second);
            order.Add("when-all");
        });
        first.Start(async () => { await Scheduler.Yield(); order.Add("first"); });
        second.Start(async () => { await Scheduler.Yield(); order.Add("second"); });

        scheduler.Run();

        Assert.Equal(new[] { "first", "second", "when-all" }, order);
    }

    [Fact]
    public void WhenAll_ThrowsAggregateExceptionWhenAMicroThreadAlreadyFailed()
    {
        var scheduler = new Scheduler();
        var failed = scheduler.Add(() => throw new InvalidOperationException("boom"), MicroThreadFlags.IgnoreExceptions);
        scheduler.Run();

        Exception? observed = null;
        var prober = scheduler.Create();
        prober.Start(async () =>
        {
            try
            {
                await scheduler.WhenAll(failed);
            }
            catch (Exception e)
            {
                observed = e;
            }
        });

        scheduler.Run();

        var aggregate = Assert.IsType<AggregateException>(observed);
        Assert.Same(failed.Exception, Assert.Single(aggregate.InnerExceptions));
        Assert.Equal(MicroThreadState.Completed, prober.State);
    }

    [Fact]
    public void LifecycleEvents_ReportTheMicroThreadTheyConcern()
    {
        var scheduler = new Scheduler();
        var started = new List<MicroThread>();
        var ended = new List<MicroThread>();
        var callbackStarts = new List<MicroThread>();
        var callbackEnds = new List<MicroThread>();

        scheduler.MicroThreadStarted += (_, e) => started.Add(e.MicroThread);
        scheduler.MicroThreadEnded += (_, e) => ended.Add(e.MicroThread);
        scheduler.MicroThreadCallbackStart += (_, e) => callbackStarts.Add(e.MicroThread);
        scheduler.MicroThreadCallbackEnd += (_, e) => callbackEnds.Add(e.MicroThread);

        var microThread = scheduler.Add(() => Task.CompletedTask);

        scheduler.Run();

        Assert.Equal(new[] { microThread }, started);
        Assert.Equal(new[] { microThread }, ended);
        Assert.Equal(new[] { microThread }, callbackStarts);
        Assert.Equal(new[] { microThread }, callbackEnds);
    }

    [Fact]
    public void Run_IsReentrantAndRestoresTheRunningMicroThread()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();
        MicroThread? nestedRun = null;

        var outer = scheduler.Create();
        var inner = scheduler.Create();

        outer.Start(async () =>
        {
            scheduler.Run();
            order.Add("outer-resumed");
            nestedRun = scheduler.RunningMicroThread;
            await Task.CompletedTask;
        });
        inner.Start(() => { order.Add("inner"); return Task.CompletedTask; });

        scheduler.Run();

        Assert.Equal(new[] { "inner", "outer-resumed" }, order);
        Assert.Same(outer, nestedRun);
        Assert.Null(scheduler.RunningMicroThread);
    }

    [Fact]
    public void StartTwice_Throws()
    {
        var scheduler = new Scheduler();
        var microThread = scheduler.Create();
        microThread.Start(() => Task.CompletedTask);

        var exception = Assert.Throws<InvalidOperationException>(() => microThread.Start(() => Task.CompletedTask));
        Assert.Equal("MicroThread was already started before.", exception.Message);
    }

    [Fact]
    public void RunOnAMicroThread_ReschedulesItAheadOfOtherPendingMicroThreads()
    {
        var scheduler = new Scheduler();
        var order = new List<string>();
        MicroThread? target = null;

        scheduler.Add(async () =>
        {
            scheduler.Add(() => { order.Add("other"); return Task.CompletedTask; });
            target = scheduler.Add(() => { order.Add("target"); return Task.CompletedTask; });
            await target.Run();
            order.Add("caller-resumed");
        });

        scheduler.Run();

        Assert.Equal(new[] { "target", "other", "caller-resumed" }, order);
        Assert.NotNull(target);
        Assert.Equal(MicroThreadState.Completed, target.State);
    }
}
