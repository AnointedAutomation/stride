// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets.Editor.ViewModels;
using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Editor.Tests;

public class NewSessionOutputCleanupTests : IDisposable
{
    private readonly string rootPath = Path.Combine(Path.GetTempPath(), "NewSessionOutputCleanupTests-" + Guid.NewGuid().ToString("N"));

    /// <summary>
    /// Proves that the folder a failed creation wrote is deleted when it did not exist before the attempt, and that the
    /// deletion is logged at Info level with the path of the folder.
    /// </summary>
    [Fact]
    public void DeletesFolderCreatedDuringAttempt()
    {
        var folder = Path.Combine(rootPath, "MyLib");
        Directory.CreateDirectory(Path.Combine(folder, "a"));
        File.WriteAllText(Path.Combine(folder, "a", "b.txt"), "written by the template");
        var logger = new LoggerResult();

        var deleted = NewSessionOutputCleanup.DeleteIfCreated(folder, existedBefore: false, logger);

        Assert.True(deleted);
        Assert.False(Directory.Exists(folder));
        var message = Assert.Single(logger.Messages);
        Assert.Equal(LogMessageType.Info, message.Type);
        Assert.Contains(folder, message.Text);
    }

    /// <summary>
    /// Proves that a folder that existed before the attempt, with its content, is never deleted.
    /// </summary>
    [Fact]
    public void KeepsFolderThatExistedBefore()
    {
        var folder = Path.Combine(rootPath, "MyLib");
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "a.txt");
        File.WriteAllText(file, "written before the attempt");
        var logger = new LoggerResult();

        var deleted = NewSessionOutputCleanup.DeleteIfCreated(folder, existedBefore: true, logger);

        Assert.False(deleted);
        Assert.True(File.Exists(file));
        Assert.Empty(logger.Messages);
    }

    /// <summary>
    /// Proves that a folder that does not exist is not an error: nothing is deleted, nothing is logged and no exception escapes.
    /// </summary>
    [Fact]
    public void MissingFolder_DoesNothing()
    {
        var folder = Path.Combine(rootPath, "Missing");
        var logger = new LoggerResult();

        var deleted = NewSessionOutputCleanup.DeleteIfCreated(folder, existedBefore: false, logger);

        Assert.False(deleted);
        Assert.False(Directory.Exists(folder));
        Assert.Empty(logger.Messages);
    }

    public void Dispose()
    {
        if (Directory.Exists(rootPath))
            Directory.Delete(rootPath, recursive: true);
    }
}
