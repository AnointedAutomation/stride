// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Xunit;
using Stride.Core.MicroThreading;

namespace Stride.Core.Tests;

[Collection("Non-Parallel Collection")]
public class TestMicroThreadChannel
{
    /// <summary>Proves that <see cref="Channel{T}.Send"/> with no receiver suspends the sender and keeps the value owed on the channel.</summary>
    [Fact]
    public void SendWithoutReceiver_SuspendsTheSender()
    {
        var scheduler = new Scheduler();
        var channel = new Channel<int>();
        var sent = false;

        var sender = scheduler.Add(async () =>
        {
            await channel.Send(42);
            sent = true;
        });

        scheduler.Run();

        Assert.Equal(1, channel.Balance);
        Assert.False(sent);
        Assert.Equal(MicroThreadState.Running, sender.State);
    }

    /// <summary>Proves that <see cref="Channel{T}.Receive"/> with no sender suspends the receiver.</summary>
    [Fact]
    public void ReceiveWithoutSender_SuspendsTheReceiver()
    {
        var scheduler = new Scheduler();
        var channel = new Channel<int>();
        var received = false;

        var receiver = scheduler.Add(async () =>
        {
            await channel.Receive();
            received = true;
        });

        scheduler.Run();

        Assert.Equal(-1, channel.Balance);
        Assert.False(received);
        Assert.Equal(MicroThreadState.Running, receiver.State);
    }

    /// <summary>Proves that a send hands its value to a waiting receiver and that both micro threads then complete.</summary>
    [Fact]
    public void SendToWaitingReceiver_HandsTheValueToTheReceiver()
    {
        var scheduler = new Scheduler();
        var channel = new Channel<int> { Preference = ChannelPreference.PreferSender };
        var received = 0;

        var receiver = scheduler.Add(async () => received = await channel.Receive());
        scheduler.Run();
        Assert.Equal(-1, channel.Balance);
        Assert.Equal(0, received);

        // The value belongs to the receiver, so the sender must not take it by awaiting the handoff.
        var sender = scheduler.Add(() =>
        {
            channel.Send(7);
            return Task.CompletedTask;
        });
        scheduler.Run();

        Assert.Equal(7, received);
        Assert.Equal(0, channel.Balance);
        Assert.Equal(MicroThreadState.Completed, receiver.State);
        Assert.Equal(MicroThreadState.Completed, sender.State);
    }

    /// <summary>Proves that <see cref="Channel{T}.Reset"/> drops the waiting senders, so their values never reach a later receiver and a new receiver still waits.</summary>
    [Fact]
    public void Reset_DropsWaitingSenders()
    {
        var scheduler = new Scheduler();
        var channel = new Channel<int>();
        var sent = false;

        scheduler.Add(async () =>
        {
            await channel.Send(1);
            sent = true;
        });
        scheduler.Run();
        Assert.Equal(1, channel.Balance);

        channel.Reset();
        Assert.Equal(0, channel.Balance);

        var received = false;
        var receiver = scheduler.Add(async () =>
        {
            await channel.Receive();
            received = true;
        });
        scheduler.Run();

        Assert.False(sent);
        Assert.False(received);
        Assert.Equal(MicroThreadState.Running, receiver.State);
    }
}
