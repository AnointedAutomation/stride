// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;

namespace Stride.Core.Assets;

/// <summary>
/// What a file event does to the scripts of a project.
/// </summary>
public enum SourceFileChange
{
    /// <summary>The event has no effect on the scripts of the project.</summary>
    None,
    /// <summary>A script was added, deleted or renamed: the list of files of the project changed.</summary>
    Membership,
    /// <summary>The content of a script changed: its document text must be read again.</summary>
    Content,
    /// <summary>The list of files of the project and the content of a script changed.</summary>
    MembershipAndContent,
}

/// <summary>
/// Decides what a file event means for the scripts of a project.
/// </summary>
/// <remarks>
/// An editor can save a script through a temporary file that it renames over the original, so a rename has two paths
/// and either of them can be the script. The folder part of a path from a file event can be lower case, so paths are
/// compared without case.
/// </remarks>
public static class ProjectSourceChanges
{
    private const string ScriptExtension = ".cs";

    /// <summary>
    /// What a file event means for the scripts of the project in this folder.
    /// </summary>
    /// <param name="changeType">The type of the event.</param>
    /// <param name="fullPath">The new path of the event.</param>
    /// <param name="oldFullPath">The old path of a rename, and nothing for the other events.</param>
    /// <param name="projectDirectory">The folder of the project file.</param>
    /// <exception cref="ArgumentNullException">The event is a rename and <paramref name="oldFullPath"/> is null.</exception>
    public static SourceFileChange Classify(FileEventChangeType changeType, string fullPath, string? oldFullPath, string projectDirectory)
    {
        ArgumentNullException.ThrowIfNull(fullPath);
        ArgumentNullException.ThrowIfNull(projectDirectory);

        if (changeType == FileEventChangeType.Renamed)
        {
            if (oldFullPath == null)
                throw new ArgumentNullException(nameof(oldFullPath));

            var oldIsScript = IsScriptOfProject(oldFullPath, projectDirectory);
            var newIsScript = IsScriptOfProject(fullPath, projectDirectory);
            if (newIsScript && oldIsScript)
                return SourceFileChange.Membership;
            if (newIsScript)
                return SourceFileChange.Content;
            return oldIsScript ? SourceFileChange.Membership : SourceFileChange.None;
        }

        if (!IsScriptOfProject(fullPath, projectDirectory))
            return SourceFileChange.None;

        switch (changeType)
        {
            case FileEventChangeType.Changed:
                return SourceFileChange.Content;
            case FileEventChangeType.Created:
            case FileEventChangeType.Deleted:
                return SourceFileChange.Membership;
            default:
                return SourceFileChange.None;
        }
    }

    /// <summary>Whether the path is a script inside the folder of the project.</summary>
    private static bool IsScriptOfProject(string path, string projectDirectory)
    {
        return string.Equals(Path.GetExtension(path), ScriptExtension, StringComparison.OrdinalIgnoreCase)
            && ProjectShaderChanges.IsUnder(path, projectDirectory);
    }
}
