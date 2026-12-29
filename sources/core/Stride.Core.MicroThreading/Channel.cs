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
        receiver.Result = data;
        return CompleteExchange(receiver, Preference == ChannelPreference.PreferReceiver);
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

        return CompleteExchange(senders.Dequeue(), Preference == ChannelPreference.PreferSender);
    }

    // Frame notifications have no awaiting sender. Only the receivers need awaiters.
    internal void ResumeAllReceivers(T data)
    {
        while (receivers.TryDequeue(out var receiver))
        {
            receiver.Result = data;
            receiver.Complete(Preference == ChannelPreference.PreferReceiver);
        }
    }

    private static ChannelMicroThreadAwaiter<T> CompleteExchange(ChannelMicroThreadAwaiter<T> waiting, bool preferWaiting)
    {
        // GetResult returns the awaiter to the pool, so each side must own a separate copy of the result.
        MicroThread? current = MicroThread.Current;
        ChannelMicroThreadAwaiter<T> caller = ChannelMicroThreadAwaiter<T>.New(current);
        caller.Result = waiting.Result;

        // A higher-priority caller would otherwise run again before the preferred peer.
        // Yield only this continuation, leaving the micro thread's own priority unchanged.
        if (preferWaiting && current != null && waiting.MicroThread is { } peer)
            caller.YieldPriority = Math.Max(current.Priority, peer.Priority);
        caller.IsCompleted = !caller.YieldPriority.HasValue;
        waiting.Complete(preferWaiting);
        return caller;
    }
}
