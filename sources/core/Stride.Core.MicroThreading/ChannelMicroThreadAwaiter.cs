// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.CompilerServices;

namespace Stride.Core.MicroThreading;

public class ChannelMicroThreadAwaiter<T> : ICriticalNotifyCompletion
{
    private static readonly List<ChannelMicroThreadAwaiter<T>> pool = [];

    private bool isCompleted;

    internal MicroThread? MicroThread;
    private Action? continuation;
    internal T Result;
    internal long? YieldPriority;

    public static ChannelMicroThreadAwaiter<T> New(MicroThread? microThread)
    {
        lock (pool)
        {
            if (pool.Count > 0)
            {
                var index = pool.Count - 1;
                var lastItem = pool[index];
                pool.RemoveAt(index);

                lastItem.MicroThread = microThread;

                return lastItem;
            }

            return new ChannelMicroThreadAwaiter<T>(microThread);
        }
    }

    public ChannelMicroThreadAwaiter(MicroThread? microThread)
    {
        MicroThread = microThread;
    }

    public ChannelMicroThreadAwaiter<T> GetAwaiter()
    {
        return this;
    }

    internal void Complete(bool preferred)
    {
        IsCompleted = true;
        if (continuation is not { } resume)
            return;

        if (MicroThread is { } peer)
            peer.ScheduleContinuation(preferred ? ScheduleMode.First : ScheduleMode.Last, resume);
        else
            ThreadPool.UnsafeQueueUserWorkItem(static action => action(), resume, preferLocal: false);
    }

    public void OnCompleted(Action continuation)
    {
        MicroThread? microThread = MicroThread;
        if (YieldPriority is { } priority && microThread != null)
        {
            microThread.ScheduleContinuation(ScheduleMode.Last, continuation, priority);
            return;
        }

        this.continuation = continuation;
    }

    public void UnsafeOnCompleted(Action continuation) => OnCompleted(continuation);

    public T GetResult()
    {
        // Check Task Result (exception, etc...)
        if (MicroThread != null)
        {
            MicroThread.CancellationToken.ThrowIfCancellationRequested();
        }

        var result = Result;

        // After result has been taken, we can reuse this item, so put it in the pool
        // We mitigate pool size, but another approach than hard limit might be interesting
        lock (pool)
        {
            if (pool.Count < 4096)
            {
                isCompleted = false;
                MicroThread = null;
                continuation = null;
                Result = default;
                YieldPriority = null;
                pool.Add(this);
            }
        }

        return result;
    }

    public bool IsCompleted
    {
        get { return isCompleted || MicroThread is { IsOver: true }; }
        set { isCompleted = value; }
    }
}
