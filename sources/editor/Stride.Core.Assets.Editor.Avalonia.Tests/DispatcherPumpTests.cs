// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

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
}