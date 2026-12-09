// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Stride.Core.MicroThreading;
using Xunit;

namespace Stride.Core.Tests;

[Collection("Non-Parallel Collection")]
public class TestMicroThreadLateContinuation
{
    private static (Scheduler Scheduler, SynchronizationContext Context, MicroThread MicroThread) RunToCompletion(MicroThreadFlags flags = MicroThreadFlags.None)
    {
        var scheduler = new Scheduler();
        SynchronizationContext? context = null;
        var microThread = scheduler.Add(() =>
        {
            context = SynchronizationContext.Current;
            return Task.CompletedTask;
        }, flags);
        scheduler.Run();

        Assert.Equal(MicroThreadState.Completed, microThread.State);
        Assert.NotNull(context);
        return (scheduler, context, microThread);
    }

    [Fact]
    public void Post_AfterCompletion_DoesNotThrow()
    {
        var (_, context, _) = RunToCompletion();
        Assert.Null(Record.Exception(() => context.Post(_ => { }, null)));
    }

    [Fact]
    public void Post_AfterCompletion_RunsOnSchedulerInNewMicroThread()
    {
        var (scheduler, context, microThread) = RunToCompletion();

        var ran = false;
        MicroThread? runningDuringCallback = null;
        context.Post(_ =>
        {
            runningDuringCallback = scheduler.RunningMicroThread;
            ran = true;
        }, null);

        Assert.False(ran);
        scheduler.Run();
        Assert.True(ran);
        Assert.NotNull(runningDuringCallback);
        Assert.NotSame(microThread, runningDuringCallback);
    }

    [Fact]
    public async Task Post_AfterCompletion_FromOtherThread_Runs()
    {
        var (scheduler, context, _) = RunToCompletion();

        var ran = false;
        await Task.Run(() => context.Post(_ => ran = true, null));

        Assert.False(ran);
        scheduler.Run();
        Assert.True(ran);
    }

    [Fact]
    public void Post_AfterFailure_RunsCallback()
    {
        var scheduler = new Scheduler();
        SynchronizationContext? context = null;
        var microThread = scheduler.Add(() =>
        {
            context = SynchronizationContext.Current;
            throw new InvalidOperationException("boom");
        }, MicroThreadFlags.IgnoreExceptions);
        scheduler.Run();

        Assert.Equal(MicroThreadState.Failed, microThread.State);
        Assert.NotNull(context);

        var ran = false;
        context.Post(_ => ran = true, null);
        Assert.False(ran);
        scheduler.Run();
        Assert.True(ran);
    }

    [Fact]
    public void Post_WhileRunning_StillRunsInline()
    {
        var scheduler = new Scheduler();
        var ran = false;
        scheduler.Add(() =>
        {
            SynchronizationContext? current = SynchronizationContext.Current;
            Assert.NotNull(current);
            current.Post(_ => ran = true, null);
            Assert.True(ran);
            return Task.CompletedTask;
        });
        scheduler.Run();
        Assert.True(ran);
    }

    [Fact]
    public void Post_AfterCompletion_InheritsIgnoreExceptionsFlag()
    {
        // The finished microthread carried IgnoreExceptions, so the late continuation runs in a
        // microthread that inherits it: a throw inside the continuation must not escape Run.
        var (scheduler, context, _) = RunToCompletion(MicroThreadFlags.IgnoreExceptions);

        context.Post(_ => throw new InvalidOperationException("boom"), null);

        Assert.Null(Record.Exception(() => scheduler.Run()));
    }
}
