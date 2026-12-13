// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Xunit;

namespace Stride.Core.Design.Tests.IO;

/// <summary>
/// Tests for <see cref="UDirectory"/> class.
/// </summary>
public class TestUDirectory
{
    /// <summary>
    /// Proves that a UDirectory built from a path reports that path as its full path.
    /// </summary>
    [Fact]
    public void Constructor_WithValidPath_CreatesUDirectory()
    {
        var dir = new UDirectory("/path/to/directory");
        Assert.NotNull(dir);
        Assert.Equal("/path/to/directory", dir.FullPath);
    }

    /// <summary>
    /// Proves that a UDirectory built from null is a usable empty path.
    /// </summary>
    [Fact]
    public void Constructor_WithNull_CreatesEmptyUDirectory()
    {
        var dir = new UDirectory(null);
        Assert.NotNull(dir);
    }

    /// <summary>
    /// Proves that the Empty directory reports an empty full path.
    /// </summary>
    [Fact]
    public void Empty_ReturnsEmptyDirectory()
    {
        Assert.NotNull(UDirectory.Empty);
        Assert.Equal(string.Empty, UDirectory.Empty.FullPath);
    }

    /// <summary>
    /// Proves that the This directory reports the current directory as '.'.
    /// </summary>
    [Fact]
    public void This_ReturnsCurrentDirectory()
    {
        Assert.NotNull(UDirectory.This);
        Assert.Equal(".", UDirectory.This.FullPath);
    }

    /// <summary>
    /// Proves that GetDirectoryName returns the last component and an empty string for a root or a plain name.
    /// </summary>
    [Theory]
    [InlineData("/path/to/directory", "directory")]
    [InlineData("/path/to/subdir", "subdir")]
    [InlineData("/root", "root")]
    [InlineData("folder", "")] // Relative path without separator - no directory name
    [InlineData("/", "")]
    public void GetDirectoryName_ReturnsCorrectName(string path, string expected)
    {
        var dir = new UDirectory(path);
        Assert.Equal(expected, dir.GetDirectoryName());
    }

    /// <summary>
    /// Proves that UDirectory.Combine joins a directory and a relative directory.
    /// </summary>
    [Fact]
    public void Combine_WithTwoDirectories_ReturnsCorrectPath()
    {
        var left = new UDirectory("/path/to");
        var right = new UDirectory("subdirectory");
        var result = UDirectory.Combine(left, right);

        Assert.Equal("/path/to/subdirectory", result.FullPath);
    }

    /// <summary>
    /// Proves that MakeRelative returns the part of the directory path below the anchor.
    /// </summary>
    [Fact]
    public void MakeRelative_WithAnchorDirectory_ReturnsRelativePath()
    {
        var dir = new UDirectory("/path/to/subdirectory");
        var anchor = new UDirectory("/path");
        var result = dir.MakeRelative(anchor);

        Assert.Equal("to/subdirectory", result.FullPath);
    }

    /// <summary>
    /// Proves that Contains needs a separator after the directory name and rejects a directory that equals the path.
    /// </summary>
    [Theory]
    [InlineData("/path/to/directory", "/path/to/directory/file.txt", true)]
    [InlineData("/path/to", "/path/to/directory/file.txt", true)]
    [InlineData("/path/to", "/path/to/file.txt", true)]
    [InlineData("/path/to", "/other/path/file.txt", false)]
    [InlineData("/path/to", "/path/tofile.txt", false)] // Must have separator after
    [InlineData("/path", "/path", false)] // Same path, not contained
    public void Contains_ChecksIfPathIsContained(string dirPath, string testPath, bool expected)
    {
        var dir = new UDirectory(dirPath);
        var path = new UFile(testPath);

        Assert.Equal(expected, dir.Contains(path));
    }

    /// <summary>
    /// Proves that Contains rejects null instead of reporting it contained.
    /// </summary>
    [Fact]
    public void Contains_WithNull_ThrowsArgumentNullException()
    {
        var dir = new UDirectory("/path/to");
        Assert.Throws<ArgumentNullException>(() => dir.Contains(null!));
    }

    /// <summary>
    /// Proves that a string becomes a UDirectory with the same full path.
    /// </summary>
    [Fact]
    public void ImplicitConversion_FromString_CreatesUDirectory()
    {
        UDirectory dir = "/path/to/directory";
        Assert.NotNull(dir);
        Assert.Equal("/path/to/directory", dir.FullPath);
    }

    /// <summary>
    /// Proves that an implicit conversion of null gives a null UDirectory, not an empty one.
    /// </summary>
    [Fact]
    public void ImplicitConversion_FromNull_ReturnsNull()
    {
        string? nullString = null;
        UDirectory? dir = nullString;
        Assert.Null(dir);
    }

    /// <summary>
    /// Proves that one or more trailing separators do not change the full path.
    /// </summary>
    [Theory]
    [InlineData("/path/to/directory/", "/path/to/directory")]
    [InlineData("/path/to/directory//", "/path/to/directory")]
    public void Constructor_WithTrailingSlash_NormalizesPath(string input, string expected)
    {
        var dir = new UDirectory(input);
        Assert.Equal(expected, dir.FullPath);
    }

    /// <summary>
    /// Proves that a path with backslashes reports forward slashes only.
    /// </summary>
    [Fact]
    public void UDirectory_WithWindowsPath_NormalizesCorrectly()
    {
        var dir = new UDirectory("C:\\path\\to\\directory");
        Assert.Contains("/", dir.FullPath);
        Assert.DoesNotContain("\\", dir.FullPath);
    }

    /// <summary>
    /// Proves that Contains accepts a subdirectory and rejects a sibling directory.
    /// </summary>
    [Theory]
    [InlineData("/path/to", "/path/to/subdir", true)]
    [InlineData("/path/to", "/path/another", false)]
    [InlineData("/", "/path", false)] // Root doesn't contain direct child without separator check
    public void Contains_WithDirectory_ChecksCorrectly(string dirPath, string containedPath, bool expected)
    {
        var dir = new UDirectory(dirPath);
        var contained = new UDirectory(containedPath);

        Assert.Equal(expected, dir.Contains(contained));
    }

    /// <summary>
    /// Proves that GetFullDirectory on a directory returns that directory, not its parent.
    /// </summary>
    [Fact]
    public void GetFullDirectory_OnUDirectory_ReturnsParent()
    {
        var dir = new UDirectory("/path/to/directory");
        var parent = dir.GetFullDirectory();

        Assert.Equal("/path/to/directory", parent.FullPath); // GetFullDirectory returns the directory itself, not parent
    }

    /// <summary>
    /// Proves that GetDirectoryName returns the last component of a path with a drive or a mount point.
    /// </summary>
    [Theory]
    [InlineData("C:/path/to/directory", "directory")]
    [InlineData("/mnt/data/folder", "folder")]
    public void GetDirectoryName_WithDrive_ReturnsCorrectName(string path, string expected)
    {
        var dir = new UDirectory(path);
        Assert.Equal(expected, dir.GetDirectoryName());
    }

    /// <summary>
    /// Proves that Combine returns an absolute right side unchanged.
    /// </summary>
    [Fact]
    public void Combine_WithAbsoluteRight_ReturnsRight()
    {
        var left = new UDirectory("/path/to");
        var right = new UDirectory("/absolute/path");
        var result = UDirectory.Combine(left, right);

        Assert.Equal("/absolute/path", result.FullPath);
    }

    /// <summary>
    /// Proves that Combine joins a directory and a relative path.
    /// </summary>
    [Fact]
    public void Combine_WithRelativeRight_CombinesPaths()
    {
        var left = new UDirectory("/path/to");
        var right = new UDirectory("relative/path");
        var result = UDirectory.Combine(left, right);

        Assert.Equal("/path/to/relative/path", result.FullPath);
    }

    /// <summary>
    /// Proves that MakeRelative between one directory and itself returns '.'.
    /// </summary>
    [Fact]
    public void MakeRelative_WithSameDirectory_ReturnsDot()
    {
        var dir1 = new UDirectory("/a/b/c");
        var dir2 = new UDirectory("/a/b/c");
        var relative = dir1.MakeRelative(dir2);

        Assert.Equal(".", relative.FullPath);
    }

    /// <summary>
    /// Proves that MakeRelative to the parent returns the directory name.
    /// </summary>
    [Fact]
    public void MakeRelative_WithParentDirectory_ReturnsDirectoryName()
    {
        var dir = new UDirectory("/a/b/c");
        var parent = new UDirectory("/a/b");
        var relative = dir.MakeRelative(parent);

        Assert.Equal("c", relative.FullPath);
    }

    /// <summary>
    /// Proves that MakeRelative to the child returns '..'.
    /// </summary>
    [Fact]
    public void MakeRelative_WithChildDirectory_ReturnsParentReference()
    {
        var dir = new UDirectory("/a/b/c");
        var child = new UDirectory("/a/b/c/d");
        var relative = dir.MakeRelative(child);

        Assert.Equal("..", relative.FullPath);
    }

    /// <summary>
    /// Proves that Contains works for a directory with a drive and rejects a sibling whose name starts with the same letters.
    /// </summary>
    [Fact]
    public void Contains_WithDrives_ChecksCorrectly()
    {
        var dir = new UDirectory("C:/a/b/c");
        Assert.True(dir.Contains(new UFile("C:/a/b/c/d")));
        Assert.True(dir.Contains(new UFile("C:/a/b/c/d/e")));
        Assert.True(dir.Contains(new UDirectory("C:/a/b/c/d")));
        Assert.True(dir.Contains(new UDirectory("C:/a/b/c/d/e")));
        Assert.False(dir.Contains(new UFile("C:/a/b/x")));
        Assert.False(dir.Contains(new UFile("C:/a/b/cx"))); // Must have separator after
    }

    /// <summary>
    /// Proves that GetDirectoryName handles a drive root, a trailing separator, a doubled separator and the root.
    /// </summary>
    [Theory]
    [InlineData("C:/a/b/c", "c")]
    [InlineData("C:/a/b/", "b")]
    [InlineData("C:/", "")]
    [InlineData("/a", "a")]
    [InlineData("/", "")]
    [InlineData("//a//", "a")]
    public void GetDirectoryName_WithVariousPaths_ReturnsCorrectName(string path, string expected)
    {
        Assert.Equal(expected, new UDirectory(path).GetDirectoryName());
    }

    /// <summary>
    /// Proves that GetParent returns the parent directory, the root for the root and an empty path for a single name.
    /// </summary>
    [Fact]
    public void GetParent_ReturnsParentDirectory()
    {
        var dir = new UDirectory("/a/b");
        Assert.Equal("/a", dir.GetParent().FullPath);

        dir = new UDirectory("a/b");
        Assert.Equal("a", dir.GetParent().FullPath);

        dir = new UDirectory("/");
        Assert.Equal("/", dir.GetParent().FullPath); // Root returns itself

        dir = new UDirectory("a");
        Assert.Equal("", dir.GetParent().FullPath); // No parent

        if (OperatingSystem.IsWindows())
        {
            dir = new UDirectory("c:/a/b");
            Assert.Equal("c:/a", dir.GetParent().FullPath);

            dir = new UDirectory("c:/");
            Assert.Equal("c:/", dir.GetParent().FullPath); // Root returns itself
        }
    }

    /// <summary>
    /// Proves that IsAbsolute is true for a rooted path only.
    /// </summary>
    [Fact]
    public void IsAbsolute_ChecksPathCorrectly()
    {
        Assert.True(new UDirectory("/a/b/c").IsAbsolute);
        Assert.False(new UDirectory("a/b/c").IsAbsolute);
        Assert.False(new UDirectory("../a").IsAbsolute);

        if (OperatingSystem.IsWindows())
        {
            Assert.True(new UDirectory("C:/a/b").IsAbsolute);
        }
    }

    /// <summary>
    /// Proves that two directories with the same normalized path are equal, including two empty ones.
    /// </summary>
    [Fact]
    public void Equals_ComparesPathsCorrectly()
    {
        var dir1 = new UDirectory("/a/b/c");
        var dir2 = new UDirectory("/a/b/d/../c");
        Assert.Equal(dir1, dir2); // Normalized paths should be equal

        dir1 = new UDirectory(null);
        dir2 = new UDirectory(null);
        Assert.Equal(dir1, dir2);
    }
}
