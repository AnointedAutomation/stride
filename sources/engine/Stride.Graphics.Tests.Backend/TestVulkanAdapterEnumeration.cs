// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_GRAPHICS_API_VULKAN
using System;
using System.Collections.Generic;
using Vortice.Vulkan;
using Stride.Core.Diagnostics;
using Stride.Graphics;
using Xunit;

namespace Stride.Graphics.Tests;

/// <summary>
/// Adapter enumeration on a machine without a usable Vulkan ICD or GPU must report no adapters
/// and a null default adapter instead of throwing, and unexpected errors must propagate.
/// </summary>
public class TestVulkanAdapterEnumeration
{
    [Fact]
    public void NoVulkanReportsNoAdaptersWithoutThrowing()
    {
        var logged = new List<ILogMessage>();
        Action<ILogMessage> onLogged = message => logged.Add(message);
        GlobalLogger.GlobalMessageLogged += onLogged;
        try
        {
            GraphicsAdapterFactory.Dispose();
            GraphicsAdapterFactory.Initialize(() => throw new VkException(VkResult.ErrorIncompatibleDriver, "test"));

            Assert.Empty(GraphicsAdapterFactory.Adapters.ToArray());
            Assert.Null(GraphicsAdapterFactory.DefaultAdapter);
            Assert.Contains(logged, message => message.Type == LogMessageType.Warning && message.Module == nameof(GraphicsAdapterFactory));
        }
        finally
        {
            GlobalLogger.GlobalMessageLogged -= onLogged;
            GraphicsAdapterFactory.Dispose();
        }
    }

    [Fact]
    public void GetInstanceWithValidationThrowsWhenEnumerationFailed()
    {
        try
        {
            GraphicsAdapterFactory.Dispose();
            GraphicsAdapterFactory.Initialize(() => throw new VkException(VkResult.ErrorIncompatibleDriver, "test"));

            Assert.Null(GraphicsAdapterFactory.GetInstance(enableValidation: false));
            Assert.Throws<InvalidOperationException>(() => GraphicsAdapterFactory.GetInstance(enableValidation: true));
        }
        finally
        {
            GraphicsAdapterFactory.Dispose();
        }
    }

    [Fact]
    public void UnexpectedErrorIsLoggedAndRethrown()
    {
        var logged = new List<ILogMessage>();
        Action<ILogMessage> onLogged = message => logged.Add(message);
        GlobalLogger.GlobalMessageLogged += onLogged;
        try
        {
            GraphicsAdapterFactory.Dispose();

            Assert.Throws<InvalidOperationException>(() => GraphicsAdapterFactory.Initialize(() => throw new InvalidOperationException("boom")));
            Assert.Contains(logged, message => message.Type == LogMessageType.Error && message.Module == nameof(GraphicsAdapterFactory));
        }
        finally
        {
            GlobalLogger.GlobalMessageLogged -= onLogged;
            GraphicsAdapterFactory.Dispose();
        }
    }
}
#endif
