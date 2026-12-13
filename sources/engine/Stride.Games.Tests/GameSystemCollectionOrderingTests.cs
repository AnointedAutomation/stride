// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;
using Xunit;

namespace Stride.Games.Tests;

/// <summary>Checks the update and draw scheduling of <see cref="GameSystemCollection"/>.</summary>
public class GameSystemCollectionOrderingTests
{
    /// <summary>A system with a lower update order runs first, whatever the add order.</summary>
    [Fact]
    public void Update_RunsSystemsInAscendingUpdateOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, 30));
        collection.Add(RecordingSystem.Create("B", log, 10));
        collection.Add(RecordingSystem.Create("C", log, 20));

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:B", "Update:C", "Update:A" }, log);
    }

    /// <summary>Systems with an equal update order run in the order they were added.</summary>
    [Fact]
    public void Update_EqualUpdateOrder_KeepsAddOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, 5));
        collection.Add(RecordingSystem.Create("B", log, 5));
        collection.Add(RecordingSystem.Create("C", log, 5));

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A", "Update:B", "Update:C" }, log);
    }

    /// <summary>A negative update order runs before order 0, and order 0 before a positive one.</summary>
    [Fact]
    public void Update_HandlesNegativeZeroAndPositiveOrders()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, 0));
        collection.Add(RecordingSystem.Create("B", log, -1));
        collection.Add(RecordingSystem.Create("C", log, 1));

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:B", "Update:A", "Update:C" }, log);
    }

    /// <summary>A system whose Enabled is false is not updated.</summary>
    [Fact]
    public void Update_SkipsDisabledSystems()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log));
        var b = RecordingSystem.Create("B", log);
        collection.Add(b);
        collection.Add(RecordingSystem.Create("C", log));
        b.Enabled = false;

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A", "Update:C" }, log);
    }

    /// <summary>A system whose Enabled and Visible were never set is neither updated nor drawn.</summary>
    [Fact]
    public void UpdateAndDraw_SkipSystemThatWasNeverEnabledOrVisible()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(new RecordingSystem("A", log));

        collection.Update(gameTime);
        collection.Draw(gameTime);

        Assert.Empty(log);
    }

    /// <summary>Setting Enabled to true after the add makes the next update run the system.</summary>
    [Fact]
    public void Update_EnablingSystemAfterAdd_TakesEffect()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = new RecordingSystem("A", log);
        collection.Add(a);

        collection.Update(gameTime);
        Assert.Empty(log);

        a.Enabled = true;
        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A" }, log);
    }

    /// <summary>The update gives the systems the very GameTime instance of the call.</summary>
    [Fact]
    public void Update_PassesTheGameTimeToSystems()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        GameTime? received = null;
        a.OnUpdate = t => received = t;

        collection.Update(gameTime);

        Assert.Same(gameTime, received);
    }

    /// <summary>A raised update order moves the system to its new place in the update order.</summary>
    [Fact]
    public void Update_ChangingUpdateOrder_MovesSystem()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log, 1);
        collection.Add(a);
        collection.Add(RecordingSystem.Create("B", log, 2));
        collection.Add(RecordingSystem.Create("C", log, 3));
        a.UpdateOrder = 4;

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:B", "Update:C", "Update:A" }, log);
    }

    /// <summary>A system that takes an update order equal to another one is placed after it.</summary>
    [Fact]
    public void Update_ChangingUpdateOrderToEqualValue_PlacesSystemAfterEqualOnes()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, 1));
        collection.Add(RecordingSystem.Create("B", log, 2));
        var c = RecordingSystem.Create("C", log, 3);
        collection.Add(c);
        c.UpdateOrder = 1;

        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A", "Update:C", "Update:B" }, log);
    }

    /// <summary>A system added by a running system waits for the next update.</summary>
    [Fact]
    public void Update_SystemAddedDuringUpdate_RunsOnNextUpdate()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        var b = RecordingSystem.Create("B", log);
        var added = false;
        a.OnUpdate = _ =>
        {
            if (!added)
            {
                added = true;
                collection.Add(b);
            }
        };

        collection.Update(gameTime);
        Assert.Equal(new[] { "Update:A" }, log);

        log.Clear();
        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A", "Update:B" }, log);
    }

    /// <summary>A system removed during an update does not run in the next update.</summary>
    [Fact]
    public void Update_SystemRemovedDuringUpdate_DoesNotRunOnNextUpdate()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        var b = RecordingSystem.Create("B", log);
        collection.Add(b);
        a.OnUpdate = _ => collection.Remove(b);

        collection.Update(gameTime);

        log.Clear();
        collection.Update(gameTime);

        Assert.Equal(new[] { "Update:A" }, log);
    }

    /// <summary>A removed system is neither updated nor drawn after its removal.</summary>
    [Fact]
    public void Remove_StopsSystemFromBeingUpdatedAndDrawn()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log));
        var b = RecordingSystem.Create("B", log);
        collection.Add(b);

        Assert.True(collection.Remove(b));
        collection.Update(gameTime);
        collection.Draw(gameTime);

        Assert.Equal(new[] { "Update:A", "BeginDraw:A", "Draw:A", "EndDraw:A" }, log);
    }

    /// <summary>A change of order on a removed system has no effect on the collection.</summary>
    [Fact]
    public void Remove_UnsubscribesOrderChangeHandlers()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        collection.Remove(a);
        a.UpdateOrder = 9;
        a.DrawOrder = 9;

        collection.Update(gameTime);
        collection.Draw(gameTime);

        Assert.Empty(log);
    }

    /// <summary>Clear leaves the collection empty, so nothing is updated or drawn.</summary>
    [Fact]
    public void Clear_RemovesAllSystemsFromUpdateAndDraw()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log));
        collection.Add(RecordingSystem.Create("B", log));

        collection.Clear();
        collection.Update(gameTime);
        collection.Draw(gameTime);

        Assert.Empty(collection);
        Assert.Empty(log);
    }

    /// <summary>A system that is only a game system stays in the collection but is never updated or drawn.</summary>
    [Fact]
    public void UpdateAndDraw_IgnoreSystemsThatAreNotUpdateableOrDrawable()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(new PlainSystem("P", log));
        collection.Add(RecordingSystem.Create("A", log));

        collection.Update(gameTime);
        collection.Draw(gameTime);

        Assert.Equal(2, collection.Count);
        Assert.Equal(new[] { "Update:A", "BeginDraw:A", "Draw:A", "EndDraw:A" }, log);
    }

    /// <summary>A system with a lower draw order is drawn first, with BeginDraw and EndDraw around it.</summary>
    [Fact]
    public void Draw_RunsVisibleSystemsInAscendingDrawOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, drawOrder: 2));
        collection.Add(RecordingSystem.Create("B", log, drawOrder: 1));

        collection.Draw(gameTime);

        Assert.Equal(new[] { "BeginDraw:B", "Draw:B", "EndDraw:B", "BeginDraw:A", "Draw:A", "EndDraw:A" }, log);
    }

    /// <summary>Systems with an equal draw order are drawn in the order they were added.</summary>
    [Fact]
    public void Draw_EqualDrawOrder_KeepsAddOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, drawOrder: 7));
        collection.Add(RecordingSystem.Create("B", log, drawOrder: 7));
        collection.Add(RecordingSystem.Create("C", log, drawOrder: 7));

        collection.Draw(gameTime);

        var draws = log.Where(e => e.StartsWith("Draw:")).ToList();
        Assert.Equal(new[] { "Draw:A", "Draw:B", "Draw:C" }, draws);
    }

    /// <summary>A system whose Visible is false is not drawn at all.</summary>
    [Fact]
    public void Draw_SkipsInvisibleSystems()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log));
        var b = RecordingSystem.Create("B", log);
        collection.Add(b);
        collection.Add(RecordingSystem.Create("C", log));
        b.Visible = false;

        collection.Draw(gameTime);

        var draws = log.Where(e => e.StartsWith("Draw:")).ToList();
        Assert.Equal(new[] { "Draw:A", "Draw:C" }, draws);
        Assert.DoesNotContain("BeginDraw:B", log);
    }

    /// <summary>A system whose BeginDraw returns false gets no Draw and no EndDraw.</summary>
    [Fact]
    public void Draw_WhenBeginDrawReturnsFalse_SkipsDrawAndEndDraw()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        var a = RecordingSystem.Create("A", log);
        collection.Add(a);
        a.BeginDrawResult = false;

        collection.Draw(gameTime);

        Assert.Equal(new[] { "BeginDraw:A" }, log);
    }

    /// <summary>A changed draw order moves the system to its new place in the draw order.</summary>
    [Fact]
    public void Draw_ChangingDrawOrder_MovesSystem()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, drawOrder: 1));
        collection.Add(RecordingSystem.Create("B", log, drawOrder: 2));
        var c = RecordingSystem.Create("C", log, drawOrder: 3);
        collection.Add(c);
        c.DrawOrder = 0;

        collection.Draw(gameTime);

        var draws = log.Where(e => e.StartsWith("Draw:")).ToList();
        Assert.Equal(new[] { "Draw:C", "Draw:A", "Draw:B" }, draws);
    }

    /// <summary>The update order and the draw order are separate: each call follows its own order.</summary>
    [Fact]
    public void UpdateOrderAndDrawOrder_AreIndependent()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var gameTime = new GameTime();
        collection.Add(RecordingSystem.Create("A", log, updateOrder: 2, drawOrder: 1));
        collection.Add(RecordingSystem.Create("B", log, updateOrder: 1, drawOrder: 2));

        collection.Update(gameTime);
        Assert.Equal(new[] { "Update:B", "Update:A" }, log);

        log.Clear();
        collection.Draw(gameTime);
        var draws = log.Where(e => e.StartsWith("Draw:")).ToList();
        Assert.Equal(new[] { "Draw:A", "Draw:B" }, draws);
    }

    /// <summary>The collection itself is a list in add order, whatever the update order.</summary>
    [Fact]
    public void Collection_KeepsAddOrderRegardlessOfUpdateOrder()
    {
        var log = new List<string>();
        var collection = new GameSystemCollection(new ServiceRegistry());
        var a = RecordingSystem.Create("A", log, 3);
        collection.Add(a);
        var b = RecordingSystem.Create("B", log, 1);
        collection.Add(b);

        Assert.Equal(2, collection.Count);
        Assert.Same(a, collection[0]);
        Assert.Same(b, collection[1]);
    }
}
