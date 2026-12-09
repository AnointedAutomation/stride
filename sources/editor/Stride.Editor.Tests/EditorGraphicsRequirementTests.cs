// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Generic;
using Stride.Editor.Engine;
using Stride.Graphics;

namespace Stride.Editor.Tests;

public sealed class EditorGraphicsRequirementTests
{
    /// <summary>
    /// An adapter that supports only up to the given profile, as a real adapter does below it.
    /// </summary>
    private static (string Description, Func<GraphicsProfile, bool> IsProfileSupported) FakeAdapter(string description, GraphicsProfile highestProfile)
    {
        return (description, profile => profile <= highestProfile);
    }

    /// <summary>
    /// Proves that an adapter below the minimum gets a message naming the minimum profile, the adapter and the highest profile it supports.
    /// </summary>
    [Fact]
    public void ReturnsMessage_When_NoAdapterSupportsLevel10()
    {
        var message = EditorGraphicsRequirement.GetUnsupportedMessage([FakeAdapter("Fake DX9", GraphicsProfile.Level_9_3)]);

        Assert.NotNull(message);
        Assert.Contains("Level_10_0", message);
        Assert.Contains("Fake DX9", message);
        Assert.Contains("Level_9_3", message);
    }

    /// <summary>
    /// Proves that one adapter meeting the minimum is enough for no message, whatever the other adapters support.
    /// </summary>
    [Fact]
    public void ReturnsNull_When_OneAdapterSupportsLevel10()
    {
        var message = EditorGraphicsRequirement.GetUnsupportedMessage([
            FakeAdapter("Fake DX9", GraphicsProfile.Level_9_3),
            FakeAdapter("Fake DX11", GraphicsProfile.Level_11_0),
        ]);

        Assert.Null(message);
    }

    /// <summary>
    /// Proves that a computer with no adapter at all gets a message instead of being treated as capable.
    /// </summary>
    [Fact]
    public void ReturnsMessage_When_NoAdapters()
    {
        var message = EditorGraphicsRequirement.GetUnsupportedMessage([]);

        Assert.NotNull(message);
    }

    /// <summary>
    /// Proves that the message lists every adapter, so the user sees each one that was checked.
    /// </summary>
    [Fact]
    public void ReturnsMessage_ListsEveryAdapter()
    {
        var adapters = new List<(string Description, Func<GraphicsProfile, bool> IsProfileSupported)>
        {
            FakeAdapter("Fake DX9 First", GraphicsProfile.Level_9_3),
            FakeAdapter("Fake DX9 Second", GraphicsProfile.Level_9_3),
        };

        var message = EditorGraphicsRequirement.GetUnsupportedMessage(adapters);

        Assert.NotNull(message);
        Assert.Contains("Fake DX9 First", message);
        Assert.Contains("Fake DX9 Second", message);
    }

    /// <summary>
    /// Proves that the requirement stays at feature level 10_0, which the embedded game cannot run below.
    /// </summary>
    [Fact]
    public void MinimumProfile_Is_Level_10_0()
    {
        Assert.Equal(GraphicsProfile.Level_10_0, EditorGraphicsRequirement.MinimumProfile);
    }
}
