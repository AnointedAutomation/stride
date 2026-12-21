// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_GRAPHICS_API_VULKAN
using Xunit;
using Stride.Graphics;

namespace Stride.Graphics.Tests;

/// <summary>
/// Adapter enumeration on a machine without a usable Vulkan ICD or GPU must report no adapters
/// and a null default adapter instead of throwing.
/// </summary>
public class TestVulkanAdapterEnumeration
{
    [Fact]
    public void NoVulkanReportsNoAdaptersWithoutThrowing()
    {
        var adapters = GraphicsAdapterFactory.Adapters;
        if (adapters.IsEmpty)
        {
            Assert.Null(GraphicsAdapterFactory.DefaultAdapter);
        }
    }
}
#endif
