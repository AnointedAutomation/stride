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
    /// Proves that a buffer larger than the device memory throws at creation and names vkAllocateMemory, instead of
    /// coming back with no memory bound.
    /// </summary>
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

                ulong largestDeviceLocalHeap = 0;
                for (var i = 0; i < memoryProperties.memoryHeapCount; i++)
                {
                    var heap = *(&memoryProperties.memoryHeaps[0] + i);
                    if ((heap.flags & VkMemoryHeapFlags.DeviceLocal) != 0 && heap.size > largestDeviceLocalHeap)
                        largestDeviceLocalHeap = heap.size;
                }

                // Twice the largest heap cannot fit; a Buffer counts its size in a 32-bit number of bytes, and a raw
                // Buffer is a multiple of 4 bytes
                var size = Math.Min(largestDeviceLocalHeap * 2, (ulong)(int.MaxValue & ~3));
                var description = new BufferDescription((int)size, BufferFlags.RawBuffer, GraphicsResourceUsage.Default);

                // A 32-bit Buffer size cannot ask for more than the heap of a device with 1 GB or more: the allocation succeeds
                Skip.If(size <= largestDeviceLocalHeap,
                    $"A Buffer holds at most {size} bytes, which the {largestDeviceLocalHeap} bytes of the largest device-local heap can hold");

                var exception = Record.Exception(() => Buffer.New(device, description));
                if (exception is InvalidOperationException creationFailure && creationFailure.Message.Contains("vkCreateBuffer"))
                    Skip.If(true, creationFailure.Message);

                var allocationFailure = Assert.IsType<InvalidOperationException>(exception);
                Assert.Contains("vkAllocateMemory", allocationFailure.Message);
            }
        });
    }
}

#endif
