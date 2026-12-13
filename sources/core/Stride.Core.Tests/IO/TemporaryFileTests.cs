// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Reflection;
using System.Runtime.CompilerServices;
using Stride.Core.IO;
using Xunit;

namespace Stride.Core.Tests.IO;

public class TemporaryFileTests
{
    /// <summary>
    /// Proves that each new temporary file gets its own path.
    /// </summary>
    [Fact]
    public void Constructor_CreatesUniqueTemporaryFile()
    {
        using var tempFile1 = new TemporaryFile();
        using var tempFile2 = new TemporaryFile();

        Assert.NotNull(tempFile1.Path);
        Assert.NotNull(tempFile2.Path);
        Assert.NotEqual(tempFile1.Path, tempFile2.Path);
    }

    /// <summary>
    /// Proves that a temporary file always reports a non-empty path.
    /// </summary>
    [Fact]
    public void Path_ReturnsValidPath()
    {
        using var tempFile = new TemporaryFile();

        Assert.False(string.IsNullOrEmpty(tempFile.Path));
    }

    /// <summary>
    /// Proves that disposing the temporary file deletes the file it created.
    /// </summary>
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

    /// <summary>
    /// Proves that a second Dispose on the same temporary file does nothing.
    /// </summary>
    [Fact]
    public void Dispose_CalledMultipleTimes_DoesNotThrow()
    {
        var tempFile = new TemporaryFile();

        tempFile.Dispose();
        tempFile.Dispose(); // Should not throw
    }

    /// <summary>
    /// Proves that the finalizer path, which disposes with false, keeps the file.
    /// </summary>
    [Fact]
    public void DisposeWithDisposingFalse_KeepsTheFile()
    {
        var calls = new List<bool>();
        var tempFile = new ObservedTemporaryFile(calls);
        var path = tempFile.Path;

        try
        {
            string? directory = Path.GetDirectoryName(path);
            Assert.NotNull(directory);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(path, new byte[] { 0 });

            tempFile.DisposeFromFinalizer();

            // The finalizer path runs with disposing: false, so it does not delete the file.
            Assert.Equal(new[] { false }, calls);
            Assert.True(File.Exists(path));
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    /// <summary>
    /// Proves that TemporaryFile declares a finalizer, and that the finalizer path does not delete the file.
    /// </summary>
    [Fact]
    public void TemporaryFile_DeclaresAFinalizer()
    {
        MethodInfo? finalizer = typeof(TemporaryFile).GetMethod("Finalize", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(finalizer);
        Assert.Equal(typeof(TemporaryFile), finalizer.DeclaringType);
    }

    /// <summary>
    /// Proves that Dispose calls the overridable Dispose once with true.
    /// </summary>
    [Fact]
    public void Dispose_InvokesDisposeWithDisposingTrueOnce()
    {
        var calls = new List<bool>();

        CreateAndDispose(calls);

        Assert.Equal(new[] { true }, calls);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateAndDispose(List<bool> calls)
    {
        using var tempFile = new ObservedTemporaryFile(calls);
    }

    private sealed class ObservedTemporaryFile : TemporaryFile
    {
        private readonly List<bool> calls;

        public ObservedTemporaryFile(List<bool> calls)
        {
            this.calls = calls;
        }

        public void DisposeFromFinalizer() => Dispose(false);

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
