// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Games;

namespace Stride.Engine.Tests;

/// <summary>
/// Tests the WPF game context of <see cref="GameContextFactory"/>: it is not supported, and says so instead of
/// returning <c>null</c>.
/// </summary>
public class GameContextFactoryWpfTest
{
    /// <summary>
    /// Proves that asking the factory for a WPF game context fails with a <see cref="NotSupportedException"/> rather
    /// than returning <c>null</c>, which the caller would only notice far from the cause.
    /// </summary>
    [Fact]
    public void NewGameContextWpf_ThrowsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => GameContextFactory.NewGameContextWpf());
    }

    /// <summary>
    /// Proves that <see cref="AppContextType.DesktopWPF"/> reports the missing WPF hosting rather than the generic
    /// "incompatible platform" error, which wrongly suggests that another platform would work.
    /// </summary>
    [Fact]
    public void NewGameContext_DesktopWpf_ThrowsNotSupported()
    {
        Assert.Throws<NotSupportedException>(() => GameContextFactory.NewGameContext(AppContextType.DesktopWPF));
    }

    /// <summary>
    /// Proves that the other contexts of the factory are untouched: a headless context is still created.
    /// </summary>
    [Fact]
    public void NewGameContext_Headless_StillWorks()
    {
        var context = GameContextFactory.NewGameContext(AppContextType.Headless, 64, 64);

        Assert.IsType<GameContextHeadless>(context);
    }
}
