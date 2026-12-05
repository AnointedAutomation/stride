// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.CompilerServices;
using Stride.Core.IO;
using Xunit;

namespace Stride.Core.Tests.IO;

public class TemporaryFileTests
{
    [Fact]
    public void Constructor_CreatesUniqueTemporaryFile()
    {
        using var tempFile1 = new TemporaryFile();
        using var tempFile2 = new TemporaryFile();

        Assert.NotNull(tempFile1.Path);
        Assert.NotNull(tempFile2.Path);
        Assert.NotEqual(tempFile1.Path, tempFile2.Path);
    }

    [Fact]
    public void Path_ReturnsValidPath()
    {
        using var tempFile = new TemporaryFile();

        Assert.False(string.IsNullOrEmpty(tempFile.Path));
    }

    [Fact]
    public void Dispose_DeletesTemporaryFile()
    {
        string? path;

        using (var tempFile = new TemporaryFile())
        {
            path = tempFile.Path;
            // Write something to ensure file exists
            using (var stream = VirtualFileSystem.OpenStream(path, VirtualFileMode.Create, VirtualFileAccess.Write))
            {
                var data = System.Text.Encoding.UTF8.GetBytes("test");
                stream.Write(data, 0, data.Length);
            }
            Assert.True(VirtualFileSystem.FileExists(path));
        }

        // File should be deleted after dispose
        Assert.False(VirtualFileSystem.FileExists(path));
    }

    [Fact]
    public void Dispose_CalledMultipleTimes_DoesNotThrow()
    {
        var tempFile = new TemporaryFile();

        tempFile.Dispose();
        tempFile.Dispose(); // Should not throw
    }

    [Fact]
    public void Finalizer_InvokesDisposeWithDisposingFalse()
    {
        var calls = new List<bool>();
        var paths = new List<string>();

        try
        {
            CreateAndAbandon(calls, paths);

            for (var i = 0; i < 10 && !WasCalled(calls); i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            // The finalizer path runs with disposing: false, so it does not delete the file.
            Assert.Equal(new[] { false }, calls);
        }
        finally
        {
            foreach (var path in paths)
            {
                VirtualFileSystem.FileDelete(path);
            }
        }
    }

    [Fact]
    public void Dispose_InvokesDisposeWithDisposingTrueAndSuppressesFinalizer()
    {
        var calls = new List<bool>();

        CreateAndDispose(calls);

        // A disposed instance must not reach its finalizer, so the only call is the explicit one.
        GC.Collect();
        GC.WaitForPendingFinalizers();

        Assert.Equal(new[] { true }, calls);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateAndDispose(List<bool> calls)
    {
        using var tempFile = new ObservedTemporaryFile(calls);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateAndAbandon(List<bool> calls, List<string> paths)
    {
        var tempFile = new ObservedTemporaryFile(calls);
        paths.Add(tempFile.Path);
    }

    private static bool WasCalled(List<bool> calls)
    {
        lock (calls)
        {
            return calls.Count > 0;
        }
    }

    private sealed class ObservedTemporaryFile : TemporaryFile
    {
        private readonly List<bool> calls;

        public ObservedTemporaryFile(List<bool> calls)
        {
            this.calls = calls;
        }

        protected override void Dispose(bool disposing)
        {
            lock (calls)
            {
                calls.Add(disposing);
            }

            base.Dispose(disposing);
        }
    }
}
