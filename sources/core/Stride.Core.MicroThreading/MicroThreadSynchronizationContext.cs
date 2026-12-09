// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

namespace Stride.Core.MicroThreading;

public class MicroThreadSynchronizationContext : SynchronizationContext, IMicroThreadSynchronizationContext
{
    private readonly MicroThread microThread;

    public MicroThreadSynchronizationContext(MicroThread microThread)
    {
        this.microThread = microThread;
    }

    public override SynchronizationContext CreateCopy()
    {
        return this;
    }

    public override void Post(SendOrPostCallback d, object? state)
    {
        // There are three cases:
        // 1/ We are in the normal MicroThread inside Scheduler.Step() (CurrentThread test),
        // in which case we directly execute the callback to avoid further processing from scheduler.
        // Also, note that Wait() sends us events that are supposed to come back into scheduler.
        // Note: As it will end up on the callstack, it might be better to Schedule it instead (to avoid overflow)?
        // 2/ The owning microthread has finished (Completed, Failed or Canceled): the continuation arrived
        // late (e.g. a Task.Delay firing after it ended), so run it as fresh work on the scheduler rather than
        // throwing on the thread-pool thread or scheduling onto a microthread that never runs again.
        // 3/ Otherwise, we just received an external task continuation (i.e. Task.Sleep()), or a microthread triggering another,
        // so schedule it so that it comes back in our regular scheduler.
        if (microThread.Scheduler.RunningMicroThread == microThread)
        {
            d(state);
        }
        else if (microThread.State == MicroThreadState.Completed || microThread.State == MicroThreadState.Canceled || microThread.State == MicroThreadState.Failed)
        {
            // The microthread that owned this context has finished; run the late continuation as new scheduler work.
            microThread.Scheduler.Add(() =>
            {
                d(state);
                return Task.CompletedTask;
            }, microThread.Flags);
        }
        else
        {
            microThread.ScheduleContinuation(microThread.ScheduleMode, d, state);
        }
    }

    MicroThread IMicroThreadSynchronizationContext.MicroThread => microThread;
}
