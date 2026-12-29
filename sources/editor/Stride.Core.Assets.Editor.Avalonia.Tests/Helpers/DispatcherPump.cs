// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Diagnostics;
using Avalonia.Headless;
using Avalonia.Threading;

namespace Stride.Core.Assets.Editor.Avalonia.Tests.Helpers;

/// <summary>
/// Runs the work queued on the dispatcher of Avalonia, for the tests of the views (the Game Studio tests link this file).
/// </summary>
public static class DispatcherPump
{
    /// <summary>
    /// Runs the work the view models queued on the dispatcher (the session updates its state and commands asynchronously), and
    /// a frame of the windows: the docking presents the content of its panels on the frames that follow a change.
    /// </summary>
    public static async Task PumpAsync()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            await PumpAsync(timeout.Token);
        }
        catch (OperationCanceledException ex) when (timeout.IsCancellationRequested)
        {
            throw new TimeoutException("Timed out waiting for the dispatcher.", ex);
        }
    }

    private static async Task PumpAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        cancellationToken.ThrowIfCancellationRequested();
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background, cancellationToken);
    }

    /// <summary>
    /// Pumps the dispatcher until the condition holds, or fails after the timeout: the session's history and properties update
    /// asynchronously after a change.
    /// </summary>
    /// <remarks>
    /// The default timeout is long because a busy CI runner can take several seconds to save and close a session. A test that
    /// passes does not wait for it: the wait ends as soon as the condition holds.
    /// </remarks>
    public static async Task WaitUntilAsync(Func<bool> condition, string what, int timeoutMilliseconds = 30000)
    {
        await WaitUntilAsync(() => Task.FromResult(condition()), what, timeoutMilliseconds);
    }

    /// <summary>
    /// Waits for an asynchronous condition with one deadline for the condition, polling delays and dispatcher work.
    /// </summary>
    public static async Task WaitUntilAsync(Func<Task<bool>> condition, string what, int timeoutMilliseconds = 30000)
    {
        using var timeout = new CancellationTokenSource(timeoutMilliseconds);
        var elapsed = Stopwatch.StartNew();
        try
        {
            while (true)
            {
                var ready = await condition().WaitAsync(timeout.Token);
                if (elapsed.ElapsedMilliseconds >= timeoutMilliseconds)
                    break;
                if (ready)
                    return;

                await Task.Delay(25, timeout.Token);
                await PumpAsync(timeout.Token);
                if (elapsed.ElapsedMilliseconds >= timeoutMilliseconds)
                    break;
            }
        }
        catch (OperationCanceledException ex) when (timeout.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out waiting for {what}.", ex);
        }
        catch (TimeoutException ex)
        {
            throw new TimeoutException($"Timed out waiting for {what}.", ex);
        }

        throw new TimeoutException($"Timed out waiting for {what}.");
    }
}
