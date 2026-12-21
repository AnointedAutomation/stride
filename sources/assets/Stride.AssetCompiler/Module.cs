// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_PLATFORM_DESKTOP
using System;
using System.Runtime.CompilerServices;

namespace Stride.AssetCompiler;

internal static class Module
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        if (LavapipeConfiguration.ShouldConfigure(
                Environment.GetEnvironmentVariable(LavapipeConfiguration.SoftwareRenderingVariable),
                Environment.GetEnvironmentVariable(LavapipeConfiguration.VulkanDriverFilesVariable)))
        {
            ConfigureLavapipe();
        }
    }

    // Isolated so the JIT only loads Stride.Dependencies.Lavapipe when this method actually runs.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ConfigureLavapipe()
    {
        LavapipeConfiguration.Configure(Stride.Dependencies.Lavapipe.Lavapipe.TryConfigure);
    }
}
#endif
