// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

#if STRIDE_PLATFORM_DESKTOP

using Stride.Core.IO;
using Xunit;

namespace Stride.Core.Tests;

public class TestWatcher : IDisposable
{
    private static readonly TimeSpan EventTimeout = TimeSpan.FromSeconds(10);

    private readonly string root;
    private readonly DirectoryWatcher watcher;

    public TestWatcher()
    {
        root = Path.Combine(Path.GetTempPath(), "TestWatcher_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        watcher = new DirectoryWatcher();
    }

    public void Dispose()
    {
        watcher.Dispose();
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }
    }

    /// <summary>
    /// Proves that the watcher makes tracked directories collapse into the parent directory when all its children are tracked,
    /// and that it then reports a directory created in that parent and a directory deleted with its children.
    /// </summary>
    [Fact]
    public void TestDirectory()
    {
        string b0 = CreateDirectory("a0", "b0");
        string c0 = CreateDirectory("a0", "b0", "c0");
        string c1 = CreateDirectory("a0", "b0", "c1");
        string c2 = CreateDirectory("a0", "b0", "c2");

        watcher.Track(c0);
        List<string> list = watcher.GetTrackedDirectories();
        Assert.Single(list);
        Assert.Equal(c0, list[0], ignoreCase: true);

        watcher.Track(c1);
        list = watcher.GetTrackedDirectories();
        Assert.Equal(2, list.Count);
        Assert.Contains(c0, list, StringComparer.OrdinalIgnoreCase);
        Assert.Contains(c1, list, StringComparer.OrdinalIgnoreCase);

        // All the children are tracked, so the parent directory takes over
        watcher.Track(c2);
        list = watcher.GetTrackedDirectories();
        Assert.Single(list);
        Assert.Equal(b0, list[0], ignoreCase: true);

        // The parent is already tracked, so a child adds no track
        watcher.Track(c0);
        list = watcher.GetTrackedDirectories();
        Assert.Single(list);
        Assert.Equal(b0, list[0], ignoreCase: true);

        watcher.Track(b0);
        list = watcher.GetTrackedDirectories();
        Assert.Single(list);
        Assert.Equal(b0, list[0], ignoreCase: true);

        string c3 = Path.Combine(b0, "c3");
        using (ManualResetEventSlim created = new ManualResetEventSlim())
        {
            EventHandler<FileEvent> onCreated = (sender, e) =>
            {
                if (e.ChangeType == FileEventChangeType.Created && string.Equals(e.FullPath, c3, StringComparison.OrdinalIgnoreCase))
                {
                    created.Set();
                }
            };

            watcher.Modified += onCreated;
            Directory.CreateDirectory(c3);
            Assert.True(created.Wait(EventTimeout), $"The watcher did not report the creation of '{c3}'.");
            watcher.Modified -= onCreated;
        }

        using (ManualResetEventSlim deleted = new ManualResetEventSlim())
        {
            EventHandler<FileEvent> onDeleted = (sender, e) =>
            {
                if (e.ChangeType == FileEventChangeType.Deleted && string.Equals(e.FullPath, b0, StringComparison.OrdinalIgnoreCase))
                {
                    deleted.Set();
                }
            };

            watcher.Modified += onDeleted;
            Directory.Delete(b0, recursive: true);
            Assert.True(deleted.Wait(EventTimeout), $"The watcher did not report the deletion of '{b0}'.");
            watcher.Modified -= onDeleted;
        }

        // The list of tracked directories is not asserted empty here: the deleted folder was tracked several times, and losing it
        // removes one track only.
    }

    private string CreateDirectory(params string[] parts)
    {
        return Directory.CreateDirectory(Path.Combine(root, Path.Combine(parts))).FullName;
    }
}

#endif
