// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Editor.ViewModels;

/// <summary>
/// Removes the folder that a failed new project wrote, when the attempt created it.
/// </summary>
internal static class NewSessionOutputCleanup
{
    /// <summary>
    /// Deletes <paramref name="directory"/> when it did not exist before the attempt.
    /// </summary>
    /// <param name="directory">The folder the new project was being written to.</param>
    /// <param name="existedBefore">Whether the folder existed before the attempt; such a folder is never deleted.</param>
    /// <param name="logger">The log of the failed creation.</param>
    /// <returns><c>true</c> when the folder was deleted; otherwise <c>false</c>.</returns>
    public static bool DeleteIfCreated(string directory, bool existedBefore, ILogger logger)
    {
        if (existedBefore || !Directory.Exists(directory))
            return false;

        try
        {
            Directory.Delete(directory, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The creation already failed, and its errors are on screen: the folder has to be removed by hand
            logger.Error($"The folder {directory} of the project that could not be created must be removed by hand.", e);
            return false;
        }

        logger.Info($"Removed the folder {directory} of the project that could not be created.");
        return true;
    }
}
