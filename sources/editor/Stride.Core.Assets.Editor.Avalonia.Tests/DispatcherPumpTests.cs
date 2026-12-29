// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using Stride.Core.Assets.Editor.Avalonia.Tests.Helpers;

namespace Stride.Core.Assets.Editor.Avalonia.Tests;

public sealed class DispatcherPumpTests
{
    [Fact]
    public async Task WaitUntilAsyncDoesNotWaitPastTheTimeoutForAConditionThatCompletesLate()
    {
        // The condition completes after the 200 ms timeout: the helper must give up and throw instead of waiting for it.
        var started = DateTime.UtcNow;
        var condition = Task.Delay(TimeSpan.FromSeconds(5)).ContinueWith(_ => false);

        var exception = await Assert.ThrowsAsync<TimeoutException>(
            () => DispatcherPump.WaitUntilAsync(() => condition, "the condition", 200));

        Assert.Contains("Timed out waiting for the condition", exception.Message);
        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(2), $"The helper waited {DateTime.UtcNow - started}.");
    }

    [AvaloniaFact]
    public async Task ExpiredWaitCannotSucceedOnTheNextPoll()
    {
        var calls = 0;
        await Assert.ThrowsAsync<TimeoutException>(
            () => DispatcherPump.WaitUntilAsync(() => ++calls == 2, "a late update", 10));

        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task ATimeoutFromTheConditionKeepsItsCause()
    {
        var failure = new TimeoutException("Clipboard read failed");
        var exception = await Assert.ThrowsAsync<TimeoutException>(
            () => DispatcherPump.WaitUntilAsync(() => Task.FromException<bool>(failure), "the clipboard"));

        Assert.Same(failure, exception.InnerException);
    }

    [AvaloniaFact]
    public async Task ClipboardReadCanResumeOnTheDispatcher()
    {
        var window = new Window();
        window.Show();
        try
        {
            var clipboard = window.Clipboard!;
            await clipboard.SetTextAsync("copied").WaitAsync(TimeSpan.FromSeconds(5));
            await DispatcherPump.WaitUntilAsync(async () =>
            {
                // Even a synchronous headless clipboard must first yield to the dispatcher.
                await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
                return await clipboard.TryGetTextAsync() == "copied";
            }, "the clipboard");
        }
        finally
        {
            window.Close();
        }
    }
}
