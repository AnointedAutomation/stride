// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Mathematics;
using Stride.Editor.EditorGame.Game;
using Stride.Games;

namespace Stride.Editor.Tests;

/// <summary>
/// The updates of an editor game: a game whose scripts threw still ends its loop when the editor asks it to.
/// </summary>
public class EditorServiceGameTests
{
    /// <summary>
    /// Proves that a faulted game ends its loop when it is asked to exit, and that the update ending it runs no script.
    /// </summary>
    [Fact]
    public void FaultedGame_ExitsOnShutdown()
    {
        using var game = new TestEditorGame();
        var scriptRan = false;
        game.Script.AddTask(() => { scriptRan = true; return Task.CompletedTask; });

        game.Faulted = true;
        game.ExitRequested = true;
        game.UpdateOnce();

        Assert.True(game.LoopEnded);
        Assert.False(scriptRan);
    }

    /// <summary>
    /// Proves that a game that was not asked to exit stays paused after a fault, so the editor can still resume it.
    /// </summary>
    [Fact]
    public void FaultedGame_StaysPausedWithoutShutdown()
    {
        using var game = new TestEditorGame();
        game.Faulted = true;

        game.UpdateOnce();

        Assert.False(game.LoopEnded);
    }

    private sealed class TestEditorGame : EditorServiceGame
    {
        public bool LoopEnded { get; private set; }

        protected override void ExitLoop() => LoopEnded = true;

        public void UpdateOnce() => Update(new GameTime());

        public override Vector3 GetPositionInScene(Vector2 mousePosition) => Vector3.Zero;

        public override void TriggerActiveRenderStageReevaluation() { }
    }
}
