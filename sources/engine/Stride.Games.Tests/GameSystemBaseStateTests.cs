// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;

namespace Stride.Games.Tests;

/// <summary>Checks the default state and the change events of <see cref="GameSystemBase"/>.</summary>
public class GameSystemBaseStateTests
{
    /// <summary>A new system starts disabled and invisible, at order 0, and BeginDraw returns true.</summary>
    [Fact]
    public void NewSystem_HasDefaultState()
    {
        var system = new RecordingSystem("A", new List<string>());

        Assert.False(system.Enabled);
        Assert.False(system.Visible);
        Assert.Equal(0, system.UpdateOrder);
        Assert.Equal(0, system.DrawOrder);
        Assert.True(system.BeginDraw());
    }

    /// <summary>EnabledChanged fires only when Enabled really changes, with the system as sender.</summary>
    [Fact]
    public void Enabled_RaisesEnabledChangedOnlyWhenValueChanges()
    {
        var system = new RecordingSystem("A", new List<string>());
        var senders = new List<object?>();
        system.EnabledChanged += (sender, _) => senders.Add(sender);

        system.Enabled = true;
        system.Enabled = true;
        system.Enabled = false;

        Assert.Equal(2, senders.Count);
        Assert.All(senders, s => Assert.Same(system, s));
        Assert.False(system.Enabled);
    }

    /// <summary>VisibleChanged fires only when Visible really changes, with the system as sender.</summary>
    [Fact]
    public void Visible_RaisesVisibleChangedOnlyWhenValueChanges()
    {
        var system = new RecordingSystem("A", new List<string>());
        var senders = new List<object?>();
        system.VisibleChanged += (sender, _) => senders.Add(sender);

        system.Visible = true;
        system.Visible = true;
        system.Visible = false;

        Assert.Equal(2, senders.Count);
        Assert.All(senders, s => Assert.Same(system, s));
        Assert.False(system.Visible);
    }

    /// <summary>UpdateOrderChanged fires only when UpdateOrder really changes, with the system as sender.</summary>
    [Fact]
    public void UpdateOrder_RaisesUpdateOrderChangedOnlyWhenValueChanges()
    {
        var system = new RecordingSystem("A", new List<string>());
        var senders = new List<object?>();
        system.UpdateOrderChanged += (sender, _) => senders.Add(sender);

        system.UpdateOrder = 0;
        system.UpdateOrder = 5;
        system.UpdateOrder = 5;
        system.UpdateOrder = 0;

        Assert.Equal(2, senders.Count);
        Assert.All(senders, s => Assert.Same(system, s));
        Assert.Equal(0, system.UpdateOrder);
    }

    /// <summary>DrawOrderChanged fires only when DrawOrder really changes, with the system as sender.</summary>
    [Fact]
    public void DrawOrder_RaisesDrawOrderChangedOnlyWhenValueChanges()
    {
        var system = new RecordingSystem("A", new List<string>());
        var senders = new List<object?>();
        system.DrawOrderChanged += (sender, _) => senders.Add(sender);

        system.DrawOrder = 0;
        system.DrawOrder = 5;
        system.DrawOrder = 5;
        system.DrawOrder = 0;

        Assert.Equal(2, senders.Count);
        Assert.All(senders, s => Assert.Same(system, s));
        Assert.Equal(0, system.DrawOrder);
    }
}
