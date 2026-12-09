// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Stride.Graphics;

namespace Stride.Editor.Engine;

/// <summary>
/// The graphics requirement of the game embedded in Game Studio, checked once at startup before any session or game loads.
/// </summary>
public static class EditorGraphicsRequirement
{
    /// <summary>
    /// The lowest <see cref="GraphicsProfile"/> that an adapter must support for the embedded game to create its device.
    /// </summary>
    public const GraphicsProfile MinimumProfile = GraphicsProfile.Level_10_0;

    // Highest first, so the first profile an adapter supports is the highest one it supports
    private static readonly GraphicsProfile[] ProfilesByDescendingValue = Enum.GetValues<GraphicsProfile>().OrderDescending().ToArray();

    /// <summary>
    /// Gets the message that says no adapter meets <see cref="MinimumProfile"/>, or <see langword="null"/> when one does.
    /// </summary>
    /// <param name="adapters">The description of each adapter, and whether it supports a given profile.</param>
    public static string? GetUnsupportedMessage(IReadOnlyList<(string Description, Func<GraphicsProfile, bool> IsProfileSupported)> adapters)
    {
        if (adapters.Any(adapter => adapter.IsProfileSupported(MinimumProfile)))
            return null;

        if (adapters.Count == 0)
        {
            return $"Game Studio needs a graphics adapter and driver with feature level {MinimumProfile} (Direct3D 10 or later) or higher, but no graphics adapter was found.";
        }

        var message = new StringBuilder();
        message.Append($"Game Studio needs a graphics adapter and driver with feature level {MinimumProfile} (Direct3D 10 or later) or higher. None of the graphics adapters of this computer supports it:");
        foreach (var adapter in adapters)
        {
            message.AppendLine();
            message.Append($"- {adapter.Description}: {GetHighestSupportedProfile(adapter.IsProfileSupported)?.ToString() ?? "none"}");
        }
        return message.ToString();
    }

    /// <summary>
    /// Gets the message that says no adapter of this computer meets <see cref="MinimumProfile"/>, or <see langword="null"/> when one does.
    /// </summary>
    public static string? GetUnsupportedMessage()
    {
        var adapters = new List<(string Description, Func<GraphicsProfile, bool> IsProfileSupported)>();
        foreach (var adapter in GraphicsAdapterFactory.Adapters)
        {
            adapters.Add((adapter.Description, adapter.IsProfileSupported));
        }
        return GetUnsupportedMessage(adapters);
    }

    private static GraphicsProfile? GetHighestSupportedProfile(Func<GraphicsProfile, bool> isProfileSupported)
    {
        foreach (var profile in ProfilesByDescendingValue)
        {
            if (isProfileSupported(profile))
                return profile;
        }
        return null;
    }
}
