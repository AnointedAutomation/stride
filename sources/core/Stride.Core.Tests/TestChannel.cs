// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.MicroThreading;
using Xunit;

namespace Stride.Core.Tests;

[Collection("Non-Parallel Collection")]
public class TestChannel
{
    /// <summary>
    /// Proves that with the default preference a send to a waiting receiver delivers the value, and that the receiver runs before the sender.
    /// </summary>
    [Fact]
    public void Send_PreferReceiverWithWaitingReceiver_ReceiverResumesFirst()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        scheduler.Add(async () =>
        {
            await channel.Send(42);
            log.Add("sent");
        });
        scheduler.Run();

        Assert.Equal(new[] { "received:42", "sent" }, log);
    }

    /// <summary>
    /// Proves that with <see cref="ChannelPreference.PreferSender"/> a send to a waiting receiver delivers the value, and that the sender runs before the receiver.
    /// </summary>
    [Fact]
    public void Send_PreferSenderWithWaitingReceiver_SenderResumesFirst()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        scheduler.Add(async () =>
        {
            await channel.Send(42);
            log.Add("sent");
        });
        scheduler.Run();

        Assert.Equal(new[] { "sent", "received:42" }, log);
    }

    /// <summary>
    /// Proves that with <see cref="ChannelPreference.PreferSender"/> a receive from a waiting sender delivers the value, and that the sender runs before the receiver.
    /// </summary>
    [Fact]
    public void Receive_PreferSenderWithWaitingSender_SenderResumesFirst()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            await channel.Send(7);
            log.Add("sent");
        });
        scheduler.Run();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        Assert.Equal(new[] { "sent", "received:7" }, log);
    }

    /// <summary>
    /// Proves that with the default preference a receive from a waiting sender delivers the value, and that the receiver runs before the sender.
    /// </summary>
    [Fact]
    public void Receive_PreferReceiverWithWaitingSender_ReceiverResumesFirst()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            await channel.Send(7);
            log.Add("sent");
        });
        scheduler.Run();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        Assert.Equal(new[] { "received:7", "sent" }, log);
    }

    /// <summary>
    /// Proves that a send from outside a micro thread delivers the value to a waiting receiver and leaves nothing in the channel.
    /// </summary>
    [Fact]
    public void Send_OutsideMicroThreadWithWaitingReceiver_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        channel.Send(42);
        scheduler.Run();

        Assert.Equal(new[] { "received:42" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that a send from outside a micro thread with the PreferSender preference delivers the value to a waiting
    /// receiver and leaves nothing in the channel.
    /// </summary>
    [Fact]
    public void Send_OutsideMicroThreadWithWaitingReceiver_PreferSender_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        channel.Send(42);
        scheduler.Run();

        Assert.Equal(new[] { "received:42" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that a receive from outside a micro thread, with a waiting sender, delivers the value and that
    /// the caller continues immediately while the sender runs when the scheduler is next pumped.
    /// </summary>
    [Fact]
    public async Task Receive_OutsideMicroThreadWithWaitingSender_PreferReceiver_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            await channel.Send(7);
            log.Add("sent");
        });
        scheduler.Run();

        ChannelMicroThreadAwaiter<int> awaiter = channel.Receive();
        Assert.True(awaiter.IsCompleted);
        int value = await awaiter;
        log.Add($"received:{value}");
        scheduler.Run();

        Assert.Equal(new[] { "received:7", "sent" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that a receive from outside a micro thread with a waiting sender and PreferSender delivers the value
    /// and that the caller continues immediately, with the sender running when the scheduler is next pumped.
    /// </summary>
    [Fact]
    public async Task Receive_OutsideMicroThreadWithWaitingSender_PreferSender_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            await channel.Send(7);
            log.Add("sent");
        });
        scheduler.Run();

        ChannelMicroThreadAwaiter<int> awaiter = channel.Receive();
        Assert.True(awaiter.IsCompleted);
        int value = await awaiter;
        log.Add($"received:{value}");
        scheduler.Run();

        Assert.Equal(new[] { "received:7", "sent" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that a receive from a sender queued outside a micro thread delivers the value with the default preference, and that the receiver continues at once.
    /// </summary>
    [Fact]
    public void Receive_PreferReceiverFromSenderOutsideMicroThread_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        channel.Send(7);
        Assert.Equal(1, channel.Balance);

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        Assert.Equal(new[] { "received:7" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that a receive from a sender queued outside a micro thread delivers the value with <see cref="ChannelPreference.PreferSender"/>, and that the receiver continues at once.
    /// </summary>
    [Fact]
    public void Receive_PreferSenderFromSenderOutsideMicroThread_DeliversValue()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        List<string> log = new List<string>();

        channel.Send(7);
        Assert.Equal(1, channel.Balance);

        scheduler.Add(async () =>
        {
            int value = await channel.Receive();
            log.Add($"received:{value}");
        });
        scheduler.Run();

        Assert.Equal(new[] { "received:7" }, log);
        Assert.Equal(0, channel.Balance);
    }

    /// <summary>
    /// Proves that with the default preference every value of a series of sends and receives arrives, in order.
    /// </summary>
    [Fact]
    public void SendReceive_ManyValues_AllDeliveredInOrder()
    {
        Scheduler scheduler = new Scheduler();
        Channel<int> channel = new Channel<int>();
        List<string> log = new List<string>();

        scheduler.Add(async () =>
        {
            for (int i = 0; i < 3; i++)
            {
                log.Add($"received:{await channel.Receive()}");
            }
        });
        scheduler.Run();

        scheduler.Add(async () =>
        {
            for (int i = 1; i <= 3; i++)
            {
                await channel.Send(i);
            }
        });
        scheduler.Run();

        var received = log.Where(entry => entry.StartsWith("received:", StringComparison.Ordinal));
        Assert.Equal(new[] { "received:1", "received:2", "received:3" }, received);
    }
}
