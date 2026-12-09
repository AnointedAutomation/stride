// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
#if STRIDE_GRAPHICS_API_VULKAN
using Vortice.Vulkan;
using Xunit;

namespace Stride.Graphics.Tests;

public class TestVulkanSwapchainViewFormats : GraphicTestGameBase
{
    public TestVulkanSwapchainViewFormats()
    {
        // The back buffer of the linear color space is sRGB, and a UNORM view of it is what needs the mutable format
        GraphicsDeviceManager.PreferredColorSpace = ColorSpace.Linear;
    }

    /// <summary>
    /// Proves that an 8-bit swapchain image can be viewed as its sRGB or its UNORM format, the image format first.
    /// </summary>
    [Theory]
    [InlineData(VkFormat.B8G8R8A8Srgb, VkFormat.B8G8R8A8Unorm)]
    [InlineData(VkFormat.B8G8R8A8Unorm, VkFormat.B8G8R8A8Srgb)]
    [InlineData(VkFormat.R8G8B8A8Srgb, VkFormat.R8G8B8A8Unorm)]
    [InlineData(VkFormat.R8G8B8A8Unorm, VkFormat.R8G8B8A8Srgb)]
    public void GetSwapchainViewFormats_ReturnsTwin(VkFormat format, VkFormat twin)
    {
        var viewFormats = SwapChainGraphicsPresenter.GetSwapchainViewFormats(format);

        Assert.Equal(new[] { format, twin }, viewFormats);
    }

    /// <summary>
    /// Proves that a swapchain image of any other format gets no format list, so its swapchain is created as before.
    /// </summary>
    [Theory]
    [InlineData(VkFormat.R16G16B16A16Sfloat)]
    [InlineData(VkFormat.A2B10G10R10UnormPack32)]
    public void GetSwapchainViewFormats_OtherFormats_Empty(VkFormat format)
    {
        var viewFormats = SwapChainGraphicsPresenter.GetSwapchainViewFormats(format);

        Assert.Empty(viewFormats);
    }

    /// <summary>
    /// Proves that a UNORM view of the sRGB back buffer raises no validation error, which needs the swapchain image
    /// to be created mutable with both formats listed.
    /// </summary>
    [SkippableFact]
    public void BackBuffer_UnormViewOfSrgb_NoValidationError()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;

            Skip.If(GraphicsDevice.Platform != GraphicsPlatform.Vulkan, "Only Vulkan needs a mutable swapchain image for a UNORM view of its sRGB back buffer.");
            Skip.If((device.Presenter as SwapChainGraphicsPresenter) == null, "The test runs without a window, so there is no swapchain image to view.");
            Skip.IfNot(device.HasSwapchainMutableFormatSupport, $"{device.Adapter.Description} has no VK_KHR_swapchain_mutable_format, so the swapchain keeps its single format.");

            var backBuffer = device.Presenter.BackBuffer;
            Skip.If(backBuffer.Format != PixelFormat.B8G8R8A8_UNorm_SRgb && backBuffer.Format != PixelFormat.R8G8B8A8_UNorm_SRgb,
                $"The back buffer is {backBuffer.Format}, not an sRGB format with a UNORM twin.");

            // The validation layer reports VUID-VkImageViewCreateInfo-image-12397 here when the image is not mutable;
            // the game test fails on any error logged through the debug messenger
            using var unormView = backBuffer.ToTextureView(new TextureViewDescription { Format = backBuffer.Format.ToNonSRgb() });

            Assert.Equal(backBuffer.Format.ToNonSRgb(), unormView.ViewFormat);
        });
    }
}
#endif
