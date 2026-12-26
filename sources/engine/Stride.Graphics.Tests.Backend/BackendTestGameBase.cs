// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Runtime.CompilerServices;

using Stride.Graphics;
using Stride.Graphics.Regression;
using Stride.Rendering;

using Xunit;

namespace Stride.Graphics.Tests;

/// <summary>
///   A test game with the device settings of the Stride.Graphics.Tests games, without content.
/// </summary>
public class BackendTestGameBase : GameTestBase
{
    public BackendTestGameBase()
    {
        GraphicsDeviceManager.PreferredBackBufferWidth = 800;
        GraphicsDeviceManager.PreferredBackBufferHeight = 480;
        GraphicsDeviceManager.DeviceCreationFlags = DeviceCreationFlags.Debug;
        GraphicsDeviceManager.PreferredDepthStencilFormat = PixelFormat.D24_UNorm_S8_UInt;
        GraphicsDeviceManager.PreferredGraphicsProfile = [ GraphicsProfile.Level_11_0 ];
    }

    // No GPU: there is nothing to render against, so skip instead of failing.
    protected static new void RunGameTest(GameTestBase game, [CallerMemberName] string callerName = null)
    {
        Skip.If(GraphicsAdapterFactory.Adapters.IsEmpty, "No graphics adapter available on this host.");
        GameTestBase.RunGameTest(game, callerName);
    }

    protected override void PerformTest(Action<GameTestBase> testAction,
                                       GraphicsProfile? profileOverride = null,
                                       bool takeSnapshot = false,
                                       [CallerMemberName] string callerName = null)
    {
        Skip.If(GraphicsAdapterFactory.Adapters.IsEmpty, "No graphics adapter available on this host.");
        base.PerformTest(testAction, profileOverride, takeSnapshot, callerName);
    }

    protected override void PerformDrawTest(Action<GameTestBase, RenderDrawContext> drawTestAction,
                                           GraphicsProfile? profileOverride = null,
                                           string? subTestName = null,
                                           bool takeSnapshot = true,
                                           [CallerMemberName] string callerName = null)
    {
        Skip.If(GraphicsAdapterFactory.Adapters.IsEmpty, "No graphics adapter available on this host.");
        base.PerformDrawTest(drawTestAction, profileOverride, subTestName, takeSnapshot, callerName);
    }
}
