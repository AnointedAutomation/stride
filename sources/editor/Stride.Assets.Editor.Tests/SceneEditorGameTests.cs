// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Assets.Editor.Tests.Helpers;
using Stride.Assets.Editor.ViewModels;
using Stride.Assets.Entities;
using Stride.Assets.Presentation.ViewModels;
using Stride.Core.Diagnostics;
using Stride.Editor.EditorGame.Game;
using Stride.Editor.Engine;
using Stride.Games;

namespace Stride.Assets.Editor.Tests;

/// <summary>
/// The game of the scene editor, without a graphics device: the editor still opens when the session has no game viewport
/// or when its game cannot start.
/// </summary>
public sealed class SceneEditorGameTests
{
    [Fact]
    public async Task WithoutAGameViewportTheSceneEditorOpensWithoutAGameView()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        var editor = new SceneEditorViewModel(fixture.Asset<SceneViewModel>("MainScene"));

        Assert.True(await editor.Initialize());

        Assert.Null(editor.GameHost.GameView);
        editor.Destroy();
        Assert.True(editor.Stopped.IsCompleted);
    }

    [Fact]
    public async Task AGameThatCannotStartLeavesTheSceneEditorOpenWithoutAGameView()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        var viewportService = new FailingViewportService();
        fixture.ServiceProvider.RegisterService(viewportService);
        var editor = new SceneEditorViewModel(fixture.Asset<SceneViewModel>("MainScene"));

        Assert.False(await editor.Initialize());

        Assert.Null(editor.GameHost.GameView);
        var viewport = Assert.Single(viewportService.Viewports);
        // The game thread let the viewport go, before the game: the GPU objects of the viewport belong to the game's device
        Assert.True(viewport.IsDisposed);
        Assert.False(viewport.GameWasDisposedFirst);
        editor.Destroy();

        // The game thread ended with the failure: the session closing after the editor has nothing to wait for
        await editor.Stopped.WaitAsync(TimeSpan.FromSeconds(30));
    }

    /// <summary>
    /// Proves that closing a faulted scene editor asks its game to exit, since the shutdown posted to the script system of
    /// a faulted game never runs.
    /// </summary>
    [Fact]
    public async Task ClosingAFaultedGameAsksItToExit()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        fixture.ServiceProvider.RegisterService(new FailingViewportService());
        var editor = new SceneEditorViewModel(fixture.Asset<SceneViewModel>("MainScene"));
        Assert.False(await editor.Initialize());
        EditorServiceGame game = editor.GameHost.Controller!.EditorGame;
        game.Faulted = true;

        editor.Destroy();

        Assert.True(game.ExitRequested);
        await editor.Stopped.WaitAsync(TimeSpan.FromSeconds(30));
    }

    /// <summary>
    /// Proves that closing a game that still runs also asks it to exit, so a game that faults after the editor checked it
    /// still ends its loop instead of outliving its editor.
    /// </summary>
    [Fact]
    public async Task ClosingAGameThatRunsAlsoAsksItToExit()
    {
        await using var fixture = await AssetsSessionFixture.OpenAsync(initializeEditor: true, ("MainScene", new SceneAsset()));
        Assert.False(fixture.Result.HasErrors, fixture.Log);
        fixture.ServiceProvider.RegisterService(new FailingViewportService());
        var editor = new SceneEditorViewModel(fixture.Asset<SceneViewModel>("MainScene"));
        Assert.False(await editor.Initialize());
        EditorServiceGame game = editor.GameHost.Controller!.EditorGame;
        Assert.False(game.Faulted);

        editor.Destroy();

        Assert.True(game.ExitRequested);
        await editor.Stopped.WaitAsync(TimeSpan.FromSeconds(30));
    }

    private sealed class FailingViewportService : IEditorGameViewportService
    {
        public List<FailingViewport> Viewports { get; } = [];

        public IEditorGameViewport CreateViewport(Logger logger)
        {
            var viewport = new FailingViewport();
            Viewports.Add(viewport);
            return viewport;
        }
    }

    /// <summary>
    /// A viewport that cannot host a game, as one without a graphics device.
    /// </summary>
    private sealed class FailingViewport : IEditorGameViewport
    {
        public object View { get; } = new();

        private EmbeddedGame? game;

        public bool IsDisposed { get; private set; }

        public bool? GameWasDisposedFirst { get; private set; }

        public GameContext Attach(EmbeddedGame game)
        {
            this.game = game;
            throw new InvalidOperationException("No graphics device.");
        }

        public void Initialize(EmbeddedGame game) { }

        public void BeginDraw(EmbeddedGame game) { }

        public void EndDraw(EmbeddedGame game, bool present) { }

        public void AfterEndDraw(EmbeddedGame game, bool present) { }

        public void Dispose()
        {
            IsDisposed = true;
            GameWasDisposedFirst = game?.IsDisposed;
        }
    }
}
