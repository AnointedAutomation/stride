// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

namespace Stride.Core;

/// <summary>
/// Options for the folders that <see cref="PlatformFolders"/> creates.
/// </summary>
public static class PlatformFolderOptions
{
    private static string? writableRoot;
    private static bool isFrozen;

    /// <summary>
    /// The folder where <see cref="PlatformFolders"/> creates its local, roaming and cache folders.
    /// </summary>
    /// <remarks>Defaults to a per-user folder. Set it before <see cref="PlatformFolders"/> is used; setting it later throws an <see cref="InvalidOperationException"/>.</remarks>
    public static string? WritableRoot
    {
        get => writableRoot;

        set
        {
            if (isFrozen)
                throw new InvalidOperationException("WritableRoot cannot be changed after PlatformFolders has been used.");
            if (string.IsNullOrEmpty(value) || !Path.IsPathRooted(value))
                throw new ArgumentException("The writable root must be a rooted path.", nameof(value));

            writableRoot = value;
        }
    }

    internal static string? Freeze()
    {
        isFrozen = true;
        return writableRoot;
    }
}
