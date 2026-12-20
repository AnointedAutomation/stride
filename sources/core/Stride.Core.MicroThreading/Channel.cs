// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
namespace Stride.Core.MicroThreading;

/// <summary>
/// Provides a communication mechanism between <see cref="MicroThread"/>.
/// </summary>
/// <remarks>
/// <see cref="MicroThread"/> can send and receive to a <see cref="Channel{T}"/>. Depending on the <see cref="Channel{T}.Preference"/>,
/// sending or receiving <see cref="MicroThread"/> might be suspended and yield execution to another <see cref="MicroThread"/>.
/// </remarks>
/// <typeparam name="T">The type of element handled by this channel.</typeparam>
// TODO: Thread-safety
public class Channel<T>
{
    private readonly Queue<ChannelMicroThreadAwaiter<T>> receivers = [];
    private readonly Queue<ChannelMicroThreadAwaiter<T>> senders = [];

    public Channel()
    {
        Preference = ChannelPreference.PreferReceiver;
    }

    public void Reset()
    {
        receivers.Clear();
        senders.Clear();
    }

    /// <summary>
    /// Gets or sets the preference, allowing you to customize how <see cref="Send"/> and <see cref="Receive"/> behave regarding scheduling.
    /// </summary>
    /// <value>
    /// The preference.
    /// </value>
    public ChannelPreference Preference { get; set; }

    /// <summary>
    /// Gets the balance, which is the number of <see cref="MicroThread"/> waiting to send (if greater than 0) or receive (if smaller than 0).
    /// </summary>
    /// <value>
    /// The balance.
    /// </value>
    public int Balance { get { return senders.Count - receivers.Count; } }

    /// <summary>
    /// Sends a value over the channel. If no other <see cref="MicroThread"/> is waiting for data, the sender will be blocked.
    /// If someone was waiting for data, which of the sender or receiver continues next depends on <see cref="Preference"/>.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <returns>Awaitable data.</returns>
    public ChannelMicroThreadAwaiter<T> Send(T data)
    {
        if (receivers.Count == 0)
        {
            // Nobody receiving, let's wait until something comes up
            var microThread = MicroThread.Current;
            var waitingMicroThread = ChannelMicroThreadAwaiter<T>.New(microThread);
            waitingMicroThread.Result = data;
            senders.Enqueue(waitingMicroThread);
            return waitingMicroThread;
        }

        ChannelMicroThreadAwaiter<T> receiver = receivers.Dequeue();
        // Receive queues a receiver only inside a micro thread, so this one can be resumed.
        MicroThread? receiverMicroThread = receiver.MicroThread;
        if (receiverMicroThread == null)
        {
            throw new InvalidOperationException("A waiting receiver has no micro thread.");
        }
        receiver.Result = data;
        // Complete the receiver before it runs, so its continuation sees the value.
        receiver.IsCompleted = true;

        MicroThread? current = MicroThread.Current;
        ChannelMicroThreadAwaiter<T> senderAwaiter = ChannelMicroThreadAwaiter<T>.New(current);
        senderAwaiter.Result = data;

        if (Preference == ChannelPreference.PreferSender)
        {
            receiverMicroThread.ScheduleContinuation(ScheduleMode.Last, receiver.Continuation);
            senderAwaiter.IsCompleted = true;
        }
        else if (Preference == ChannelPreference.PreferReceiver)
        {
            receiverMicroThread.ScheduleContinuation(ScheduleMode.First, receiver.Continuation);
            if (current == null)
            {
                // Nothing to yield outside a micro thread: the caller continues at once.
                senderAwaiter.IsCompleted = true;
            }
            else
            {
                senderAwaiter.YieldOnAwait = true;
            }
        }

        return senderAwaiter;
    }

    /// <summary>
    /// Receives a value over the channel. If no other <see cref="MicroThread"/> is sending data, the receiver will be blocked.
    /// If someone was sending data, which of the sender or receiver continues next depends on <see cref="Preference"/>.
    /// </summary>
    /// <returns>Awaitable data.</returns>
    public ChannelMicroThreadAwaiter<T> Receive()
    {
        if (senders.Count == 0)
        {
            MicroThread? microThread = MicroThread.Current;
            if (microThread == null)
            {
                throw new InvalidOperationException("Cannot receive out of micro-thread context.");
            }
            var waitingMicroThread = ChannelMicroThreadAwaiter<T>.New(microThread);
            receivers.Enqueue(waitingMicroThread);
            return waitingMicroThread;
        }

        ChannelMicroThreadAwaiter<T> sender = senders.Dequeue();
        // Complete the sender before it runs, so its continuation sees the send.
        sender.IsCompleted = true;

        MicroThread? current = MicroThread.Current;
        ChannelMicroThreadAwaiter<T> receiverAwaiter = ChannelMicroThreadAwaiter<T>.New(current);
        receiverAwaiter.Result = sender.Result;

        if (Preference == ChannelPreference.PreferReceiver)
        {
            MicroThread? senderMicroThread = sender.MicroThread;
            if (senderMicroThread != null)
            {
                senderMicroThread.ScheduleContinuation(ScheduleMode.Last, sender.Continuation);
            }
            receiverAwaiter.IsCompleted = true;
        }
        else if (Preference == ChannelPreference.PreferSender)
        {
            MicroThread? senderMicroThread = sender.MicroThread;
            if (senderMicroThread == null)
            {
                // A sender queued outside a micro thread has nothing to resume, so the receiver continues at once.
                receiverAwaiter.IsCompleted = true;
            }
            else
            {
                senderMicroThread.ScheduleContinuation(ScheduleMode.First, sender.Continuation);
                if (current == null)
                {
                    // Nothing to yield outside a micro thread: the caller continues at once.
                    receiverAwaiter.IsCompleted = true;
                }
                else
                {
                    receiverAwaiter.YieldOnAwait = true;
                }
            }
        }

        return receiverAwaiter;
    }
}
