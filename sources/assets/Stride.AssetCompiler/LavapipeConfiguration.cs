// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#nullable enable

using System;
using Stride.Core.Diagnostics;

namespace Stride.AssetCompiler;

internal static class LavapipeConfiguration
{
    internal const string SoftwareRenderingVariable = "STRIDE_GRAPHICS_SOFTWARE_RENDERING";
    internal const string VulkanDriverFilesVariable = "VK_DRIVER_FILES";

    /// <summary>
    /// Software Vulkan is opt-in: STRIDE_GRAPHICS_SOFTWARE_RENDERING=1 is set by the test hosts and inherited by the
    /// asset compiler they spawn. An existing VK_DRIVER_FILES always wins.
    /// </summary>
    internal static bool ShouldConfigure(string? softwareRendering, string? vkDriverFiles)
        => softwareRendering == "1" && string.IsNullOrEmpty(vkDriverFiles);

    internal static bool Configure(Func<bool> tryConfigure)
    {
        if (tryConfigure())
            return true;

        GlobalLogger.GetLogger(nameof(LavapipeConfiguration)).Warning(
            "Software Vulkan (Lavapipe) is unavailable: the Lavapipe ICD manifest was not found in the asset compiler output or the NuGet package cache");
        return false;
    }
}
