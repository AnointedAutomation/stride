// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_GRAPHICS_API_VULKAN

using System;
using Vortice.Vulkan;
using Xunit;

namespace Stride.Graphics.Tests;

/// <summary>
///   Picks the memory type of a Vulkan allocation, or fails when the device offers none with the required flags.
/// </summary>
public class TestVulkanMemoryTypeSelection
{
    /// <summary>
    /// Proves that the first type the resource allows whose flags match is taken, not type 0.
    /// </summary>
    [Fact]
    public void FindMemoryTypeIndex_ReturnsFirstAllowedMatch()
    {
        var properties = CreateMemoryProperties(VkMemoryPropertyFlags.HostVisible, VkMemoryPropertyFlags.DeviceLocal, VkMemoryPropertyFlags.DeviceLocal);

        Assert.Equal(1u, GraphicsDevice.FindMemoryTypeIndex(properties, 0b110, VkMemoryPropertyFlags.DeviceLocal));
    }

    /// <summary>
    /// Proves that a type whose bit is not set in the resource's type bits is skipped even when its flags match.
    /// </summary>
    [Fact]
    public void FindMemoryTypeIndex_SkipsTypesNotInBits()
    {
        var properties = CreateMemoryProperties(VkMemoryPropertyFlags.DeviceLocal, VkMemoryPropertyFlags.DeviceLocal);

        Assert.Equal(1u, GraphicsDevice.FindMemoryTypeIndex(properties, 0b10, VkMemoryPropertyFlags.DeviceLocal));
    }

    /// <summary>
    /// Proves that a type is taken only when its flags contain every required flag.
    /// </summary>
    [Fact]
    public void FindMemoryTypeIndex_RequiresAllFlags()
    {
        var properties = CreateMemoryProperties(VkMemoryPropertyFlags.HostVisible, VkMemoryPropertyFlags.HostVisible | VkMemoryPropertyFlags.HostCoherent);

        Assert.Equal(1u, GraphicsDevice.FindMemoryTypeIndex(properties, 0b11, VkMemoryPropertyFlags.HostVisible | VkMemoryPropertyFlags.HostCoherent));
    }

    /// <summary>
    /// Proves that allocation fails instead of using type 0 when no type has the required flags.
    /// </summary>
    [Fact]
    public void FindMemoryTypeIndex_NoMatch_Throws()
    {
        var properties = CreateMemoryProperties(VkMemoryPropertyFlags.HostVisible);

        Assert.Throws<InvalidOperationException>(() => GraphicsDevice.FindMemoryTypeIndex(properties, 0b1, VkMemoryPropertyFlags.DeviceLocal));
    }

    private static unsafe VkPhysicalDeviceMemoryProperties CreateMemoryProperties(params VkMemoryPropertyFlags[] memoryTypeFlags)
    {
        var properties = new VkPhysicalDeviceMemoryProperties { memoryTypeCount = (uint)memoryTypeFlags.Length };
        for (var i = 0; i < memoryTypeFlags.Length; i++)
            properties.memoryTypes[i] = new VkMemoryType { propertyFlags = memoryTypeFlags[i] };

        return properties;
    }
}

/// <summary>
///   A Vulkan resource whose memory cannot be allocated fails when it is created, before any copy is recorded into it.
/// </summary>
public class TestVulkanAllocationFailure : BackendTestGameBase
{
    /// <summary>
    /// Proves that a buffer larger than the device memory throws at creation, naming the Vulkan call that could not give
    /// it memory, instead of coming back with no memory bound.
    /// </summary>
    /// <remarks>
    /// A Buffer holds at most <see cref="int.MaxValue"/> bytes, so a device whose largest device-local heap is at least
    /// that leaves no buffer to ask for: the test skips there instead of asserting on a successful allocation.
    /// </remarks>
    [SkippableFact]
    public void OversizedBufferThrowsAtCreation()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;
            Skip.IfNot(GraphicsDevice.Platform == GraphicsPlatform.Vulkan, "vkAllocateMemory is Vulkan-only.");

            unsafe
            {
                device.NativeInstanceApi.vkGetPhysicalDeviceMemoryProperties(device.NativePhysicalDevice, out var memoryProperties);

                var largestDeviceLocalHeap = LargestDeviceLocalHeap(in memoryProperties);
                Skip.If(largestDeviceLocalHeap == 0, "The device has no device-local heap.");

                // Twice the largest heap, as far as a Buffer's 32-bit size allows: no allocation can hold it
                var size = (int)Math.Min(2 * largestDeviceLocalHeap, int.MaxValue);
                Skip.If((ulong)size <= largestDeviceLocalHeap,
                    $"A Buffer holds at most {int.MaxValue} bytes, which the {largestDeviceLocalHeap} bytes of the largest device-local heap can hold");

                var exception = Record.Exception(() => Buffer.New(device, new BufferDescription(size, BufferFlags.VertexBuffer, GraphicsResourceUsage.Default)));
                // The allocation path needs a device that creates the buffer; some reject the size itself
                if (exception is InvalidOperationException creationFailure && creationFailure.Message.Contains("vkCreateBuffer"))
                    Skip.If(true, creationFailure.Message);

                var allocationFailure = Assert.IsType<InvalidOperationException>(exception);
                Assert.Contains("vkAllocateMemory", allocationFailure.Message);
            }
        });
    }

    /// <summary>
    /// Proves that a texture larger than the device memory throws at creation, naming the Vulkan call that could not give
    /// it memory, instead of coming back with no memory bound.
    /// </summary>
    /// <remarks>
    /// Unlike a Buffer, a texture is not capped at 32 bits: one layer of the largest 2D texture already exceeds a small
    /// heap, so this asks for enough layers to exceed the largest one and runs on devices where the buffer test skips.
    /// </remarks>
    [SkippableFact]
    public void OversizedTextureThrowsAtCreation()
    {
        PerformTest(game =>
        {
            var device = game.GraphicsDevice;
            Skip.IfNot(GraphicsDevice.Platform == GraphicsPlatform.Vulkan, "vkAllocateMemory is Vulkan-only.");

            unsafe
            {
                device.NativeInstanceApi.vkGetPhysicalDeviceMemoryProperties(device.NativePhysicalDevice, out var memoryProperties);
                device.NativeInstanceApi.vkGetPhysicalDeviceProperties(device.NativePhysicalDevice, out var properties);

                var largestDeviceLocalHeap = LargestDeviceLocalHeap(in memoryProperties);
                Skip.If(largestDeviceLocalHeap == 0, "The device has no device-local heap.");

                const ulong bytesPerTexel = 4 * sizeof(float); // R32G32B32A32_Float
                var maxDimension = properties.limits.maxImageDimension2D;
                var layerSize = (ulong)maxDimension * maxDimension * bytesPerTexel;

                // More than twice the largest heap, as far as the array layer limit allows: no device can hold it
                var arraySize = Math.Min(2 * largestDeviceLocalHeap / layerSize + 1, properties.limits.maxImageArrayLayers);
                Skip.If(arraySize * layerSize <= largestDeviceLocalHeap,
                    $"The device allows {arraySize} array layers of {layerSize} bytes, which the {largestDeviceLocalHeap} bytes of its largest device-local heap can hold");

                var description = new TextureDescription
                {
                    Dimension = TextureDimension.Texture2D,
                    Width = (int)maxDimension,
                    Height = (int)maxDimension,
                    ArraySize = (int)arraySize,
                    MipLevelCount = 1,
                    Format = PixelFormat.R32G32B32A32_Float,
                    Flags = TextureFlags.ShaderResource,
                    MultisampleCount = MultisampleCount.None,
                    Usage = GraphicsResourceUsage.Default,
                };

                var exception = Record.Exception(() => Texture.New(device, description));
                // The allocation path needs a device that creates the image; some reject the image itself
                if (exception is InvalidOperationException creationFailure && creationFailure.Message.Contains("vkCreateImage"))
                    Skip.If(true, creationFailure.Message);

                var allocationFailure = Assert.IsType<InvalidOperationException>(exception);
                Assert.True(allocationFailure.Message.Contains("vkAllocateMemory") || allocationFailure.Message.Contains("vkBindImageMemory"),
                    allocationFailure.Message);
            }
        });
    }

    private static unsafe ulong LargestDeviceLocalHeap(in VkPhysicalDeviceMemoryProperties memoryProperties)
    {
        // The fixed buffer of an `in` parameter cannot be addressed, a local copy can
        var properties = memoryProperties;

        ulong largest = 0;
        for (var i = 0; i < properties.memoryHeapCount; i++)
        {
            var heap = *(&properties.memoryHeaps[0] + i);
            if ((heap.flags & VkMemoryHeapFlags.DeviceLocal) != 0 && heap.size > largest)
                largest = heap.size;
        }

        return largest;
    }
}

#endif
