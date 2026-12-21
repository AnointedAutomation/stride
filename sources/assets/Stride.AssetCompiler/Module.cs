// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Runtime.CompilerServices;

namespace Stride.AssetCompiler;

internal static class Module
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // Default asset compilation to software rendering (Lavapipe for Vulkan) so builds
        // succeed on machines without a GPU, matching the test hosts and CI.
        ConfigureLavapipe();
    }

    // Isolated so the JIT only loads Stride.Dependencies.Lavapipe when this actually runs.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ConfigureLavapipe()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VK_DRIVER_FILES")))
            Stride.Dependencies.Lavapipe.Lavapipe.TryConfigure();
    }
}