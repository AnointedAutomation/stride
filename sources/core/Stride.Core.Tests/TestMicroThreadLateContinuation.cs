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

    /// <summary>
    /// Proves that posting to the context of a completed microthread does not throw on the calling thread.
    /// </summary>
    [Fact]
    public void Post_AfterCompletion_DoesNotThrow()
    {
        var (_, context, _) = RunToCompletion();
        Assert.Null(Record.Exception(() => context.Post(_ => { }, null)));
    }

    /// <summary>
    /// Proves that a continuation posted after completion runs on the scheduler inside a new microthread, not on the caller's thread and not on the finished one.
    /// </summary>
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

    /// <summary>
    /// Proves that a continuation posted from a thread pool thread after completion still runs on the scheduler.
    /// </summary>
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

    /// <summary>
    /// Proves that a continuation posted to the context of a failed microthread is not lost and runs on the next scheduler run in a new microthread.
    /// </summary>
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

    /// <summary>
    /// Proves that a continuation posted to the context of a canceled microthread is not lost and runs on the next scheduler run in a new microthread.
    /// </summary>
    [Fact]
    public void Post_AfterCancellation_RunsCallback()
    {
        var scheduler = new Scheduler();
        SynchronizationContext? context = null;
        var microThread = scheduler.Add(() =>
        {
            context = SynchronizationContext.Current;
            throw new OperationCanceledException();
        }, MicroThreadFlags.IgnoreExceptions);
        scheduler.Run();

        Assert.Equal(MicroThreadState.Canceled, microThread.State);
        Assert.NotNull(context);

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

    /// <summary>
    /// Proves that a continuation posted from inside a running microthread still runs inline, so live microthreads keep their previous behaviour.
    /// </summary>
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

    /// <summary>
    /// Proves that a late continuation inherits the IgnoreExceptions flag of the finished microthread, so a throw inside it does not escape <see cref="Scheduler.Run"/>.
    /// </summary>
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
