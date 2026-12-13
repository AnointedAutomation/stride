// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;
using Stride.Core.IO;
// ReSharper disable ObjectCreationAsStatement

namespace Stride.Core.Design.Tests;

public class TestUPath
{
    /// <summary>
    /// Proves that a UFile accepts every valid file path form and rejects a path that names a directory.
    /// </summary>
    [Fact]
    public void TestUFileConstructor()
    {
        _ = new UFile(null);
        _ = new UFile("");
        { const string s = "a"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = ".txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a/b"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a/b.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a/.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a/b/c/d.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "a/b/c/.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a/b"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a/b.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a/b/c/d.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        { const string s = "/a/b/c/.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
        Assert.Throws<ArgumentException>(() => new UFile("/a/"));
        Assert.Throws<ArgumentException>(() => new UFile("/"));

        if (OperatingSystem.IsWindows())
        {
            { const string s = "E:/a.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
            { const string s = "E:/a/b"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
            { const string s = "E:/a/b.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
            { const string s = "E:/a/b/c/d.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
            { const string s = "E:/a/b/c/.txt"; _ = new UFile(s); _ = new UFile(s.Replace('/', '\\')); }
            // ':' is a drive separator and '"' and '*' are invalid file name characters on Windows only.
            Assert.Throws<ArgumentException>(() => new UFile("a\""));
            Assert.Throws<ArgumentException>(() => new UFile("*.txt"));
            Assert.Throws<ArgumentException>(() => new UFile("E:/"));
            Assert.Throws<ArgumentException>(() => new UFile("E:"));
            Assert.Throws<ArgumentException>(() => new UFile("E:e"));
        }
    }

    /// <summary>
    /// Proves that a UDirectory accepts every valid directory path form, trailing separator included.
    /// </summary>
    [Fact]
    public void TestUDirectoryConstructor()
    {
        _ = new UDirectory(null);
        _ = new UDirectory("");
        { const string s = "a"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a.txt/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = ".txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/b"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/b/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/b.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/b/c/d.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "a/b/c/.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a/b"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a/b.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a/b/c/d.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a/b/c/.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
        { const string s = "/a/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }

        if (OperatingSystem.IsWindows())
        {
            { const string s = "E:/a.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/a.txt/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/a/b"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/a/b.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/a/b/c/d.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/a/b/c/.txt"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:/"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            { const string s = "E:"; _ = new UDirectory(s); _ = new UDirectory(s.Replace('/', '\\')); }
            // ':' is a drive separator and '"' and '*' are invalid file name characters on Windows only.
            Assert.Throws<ArgumentException>(() => new UDirectory("*.txt"));
            Assert.Throws<ArgumentException>(() => new UDirectory("E:e"));
        }
    }

    /// <summary>
    /// Proves that FullPath keeps the normalized path, relative or rooted.
    /// </summary>
    [Fact]
    public void TestUPathFullPath()
    {
        Assert.Equal("a", new UDirectory("a").FullPath);
        Assert.Equal("/a", new UDirectory("/a").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b").FullPath);
        Assert.Equal("/b/c", new UDirectory("/b/c").FullPath);
        Assert.Equal("ab/c", new UDirectory("ab/c").FullPath);
        Assert.Equal("/ab/c", new UDirectory("/ab/c").FullPath);

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal("c:/", new UDirectory("c:/").FullPath);
            Assert.Equal("c:/a", new UDirectory("c:/a").FullPath);
        }

        // TODO (include tests with parent and self paths .. and .)
    }

    /// <summary>
    /// Proves that HasDrive is true only for a path with a volume, which only Windows accepts.
    /// </summary>
    [Fact]
    public void TestUPathHasDrive()
    {
        // A drive needs a volume separator, which only the Windows file system has.
        var windows = OperatingSystem.IsWindows();
        Assert.Equal(windows, new UFile("E:/a.txt").HasDrive);
        Assert.Equal(windows, new UDirectory("E:/a/b").HasDrive);
        Assert.False(new UFile("a.txt").HasDrive);
        Assert.False(new UFile("a/b.txt").HasDrive);
        Assert.False(new UDirectory("/a/b").HasDrive);
        Assert.False(new UDirectory("/").HasDrive);
    }

    /// <summary>
    /// Proves that HasDirectory is true for a rooted path or a path with a separator, and false for a plain name.
    /// </summary>
    [Fact]
    public void TestUPathHasDirectory()
    {
        Assert.True(new UFile("/a/b.txt").HasDirectory);
        Assert.True(new UFile("/a/b/c.txt").HasDirectory);
        Assert.True(new UFile("/a/b/c").HasDirectory);
        Assert.True(new UFile("/a.txt").HasDirectory);
        Assert.True(new UFile("E:/a.txt").HasDirectory);
        Assert.True(new UFile("E:/a/b.txt").HasDirectory);
        Assert.True(new UFile("E:/a/b/c.txt").HasDirectory);
        Assert.True(new UFile("E:/a/b/c").HasDirectory);
        Assert.True(new UDirectory("/a/b/c").HasDirectory);
        Assert.True(new UDirectory("E:/a/b/c").HasDirectory);
        Assert.True(new UDirectory("/a").HasDirectory);
        Assert.True(new UDirectory("E:/a").HasDirectory);
        Assert.True(new UDirectory("/").HasDirectory);
        Assert.True(new UDirectory("E:/").HasDirectory);
        Assert.True(new UDirectory("E:").HasDirectory);
        Assert.False(new UFile("a.txt").HasDirectory);
        Assert.False(new UFile("a").HasDirectory);
    }

    /// <summary>
    /// Proves that IsAbsolute and IsRelative report opposite values, absolute for a rooted path.
    /// </summary>
    [Fact]
    public void TestUPathIsRelativeAndIsAbsolute()
    {
        var assert = new Action<UPath, bool>((x, isAbsolute) =>
        {
            Assert.Equal(isAbsolute, x.IsAbsolute);
            Assert.Equal(!isAbsolute, x.IsRelative);
        });
        assert(new UFile("/a/b/c.txt"), true);
        assert(new UDirectory("/c.txt"), true);
        assert(new UDirectory("/"), true);
        assert(new UFile("a/b/c.txt"), false);
        assert(new UFile("../c.txt"), false);

        if (OperatingSystem.IsWindows())
        {
            assert(new UFile("E:/a/b/c.txt"), true);
        }
    }

    /// <summary>
    /// Proves that only a UFile reports IsFile, whatever the last component looks like.
    /// </summary>
    [Fact]
    public void TestUPathIsFile()
    {
        Assert.True(new UFile("a.txt").IsFile);
        Assert.True(new UFile("/a/b/c.txt").IsFile);
        // A UFile names a file even when the last component has no dot.
        Assert.True(new UFile("a/b").IsFile);
        Assert.True(new UFile("c").IsFile);

        Assert.False(new UDirectory("a").IsFile);
        Assert.False(new UDirectory("a/b").IsFile);
        // A directory keeps a dotted last component as a directory name.
        Assert.False(new UDirectory("a.txt").IsFile);
        Assert.False(new UDirectory("/a/b.txt").IsFile);
        Assert.False(new UDirectory(null).IsFile);
    }

    /// <summary>
    /// Proves that PathType reports Absolute for a rooted path and Relative for the rest.
    /// </summary>
    [Fact]
    public void TestUPathPathType()
    {
        Assert.Equal(UPathType.Absolute, new UFile("/a/b.txt").PathType);
        Assert.Equal(UPathType.Absolute, new UDirectory("/").PathType);
        Assert.Equal(UPathType.Relative, new UFile("a/b.txt").PathType);
        Assert.Equal(UPathType.Relative, new UFile("../a.txt").PathType);
        Assert.Equal(UPathType.Relative, new UDirectory("a").PathType);
        Assert.Equal(UPathType.Relative, new UDirectory(null).PathType);

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal(UPathType.Absolute, new UFile("E:/a/b.txt").PathType);
            Assert.Equal(UPathType.Absolute, new UDirectory("E:").PathType);
        }
    }

    /// <summary>
    /// Proves that IsNullOrEmpty accepts null, empty and blank paths only.
    /// </summary>
    [Fact]
    public void TestUPathIsNullOrEmpty()
    {
        Assert.True(UPath.IsNullOrEmpty(new UFile(null)));
        Assert.True(UPath.IsNullOrEmpty(new UFile("")));
        Assert.True(UPath.IsNullOrEmpty(new UFile(" ")));
        Assert.True(UPath.IsNullOrEmpty(new UDirectory(null)));
        Assert.True(UPath.IsNullOrEmpty(new UDirectory("")));
        Assert.True(UPath.IsNullOrEmpty(new UDirectory(" ")));
        Assert.True(UPath.IsNullOrEmpty(null));
        Assert.False(UPath.IsNullOrEmpty(new UFile("a")));
        Assert.False(UPath.IsNullOrEmpty(new UDirectory("a")));
        Assert.False(UPath.IsNullOrEmpty(new UDirectory("C:/")));
        Assert.False(UPath.IsNullOrEmpty(new UDirectory("/")));
    }

    /// <summary>
    /// Proves that GetDrive returns the volume on Windows and null for a path without one.
    /// </summary>
    [Fact]
    public void TestUPathGetDrive()
    {
        Assert.Null(new UFile("a/b.txt").GetDrive());
        Assert.Null(new UFile("/a/b.txt").GetDrive());
        Assert.Null(new UDirectory("/").GetDrive());
        Assert.Null(new UDirectory(null).GetDrive());

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal("E:", new UFile("E:/a/b.txt").GetDrive());
            Assert.Equal("E:", new UDirectory("E:/a").GetDrive());
        }
    }

    /// <summary>
    /// Proves that the obsolete GetDirectory returns the directory part without the drive.
    /// </summary>
    [Fact]
    [Obsolete("Test GetFullDirectory instead")]
    public void TestUPathGetDirectory()
    {
        Assert.Equal("/", new UDirectory("/").GetDirectory());
        Assert.Equal("a", new UDirectory("a").GetDirectory());
        Assert.Equal("/a", new UDirectory("/a").GetDirectory());
        Assert.Equal("a/b", new UDirectory("a/b").GetDirectory());
        Assert.Equal("/b/c", new UDirectory("/b/c").GetDirectory());
        Assert.Equal("ab/c", new UDirectory("ab/c").GetDirectory());
        Assert.Equal("/ab/c", new UDirectory("/ab/c").GetDirectory());
        Assert.Equal("/a/b/c", new UDirectory("/a/b/c").GetDirectory());
        Assert.Equal("/", new UFile("/a.txt").GetDirectory());
        // TODO

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal("/", new UDirectory("c:").GetDirectory());
            Assert.Equal("/", new UDirectory("c:/").GetDirectory());
            Assert.Equal("/a", new UDirectory("c:/a").GetDirectory());
            Assert.Equal("/a/b", new UDirectory("c:/a/b").GetDirectory());
            Assert.Equal("/", new UFile("c:/a.txt").GetDirectory());
        }
    }

    /// <summary>
    /// Proves that GetParent returns the directory one level up, and the root itself at the root.
    /// </summary>
    [Fact]
    public void TestUPathGetParent()
    {
        // First directories
        var dir = new UDirectory("/");
        Assert.Equal("/", dir.GetParent().FullPath);

        dir = new UDirectory("/a");
        Assert.Equal("/", dir.GetParent().FullPath);

        dir = new UDirectory("/a/b");
        Assert.Equal("/a", dir.GetParent().FullPath);

        dir = new UDirectory("a");
        Assert.Equal("", dir.GetParent().FullPath);

        dir = new UDirectory("a/b");
        Assert.Equal("a", dir.GetParent().FullPath);

        // Now with files.
        var file = new UFile("/a.txt");
        Assert.Equal("/", file.GetParent().FullPath);

        file = new UFile("/a/b.txt");
        Assert.Equal("/a", file.GetParent().FullPath);

        file = new UFile("a.txt");
        Assert.Equal("", file.GetParent().FullPath);

        file = new UFile("a/b.txt");
        Assert.Equal("a", file.GetParent().FullPath);

        if (OperatingSystem.IsWindows())
        {
            dir = new UDirectory("c:/");
            Assert.Equal("c:/", dir.GetParent().FullPath);

            dir = new UDirectory("c:/a");
            Assert.Equal("c:/", dir.GetParent().FullPath);

            dir = new UDirectory("c:/a/b");
            Assert.Equal("c:/a", dir.GetParent().FullPath);

            var driveFile = new UFile("c:/a.txt");
            Assert.Equal("c:/", driveFile.GetParent().FullPath);

            driveFile = new UFile("c:/a/b.txt");
            Assert.Equal("c:/a", driveFile.GetParent().FullPath);
        }
    }

    /// <summary>
    /// Proves that GetFullDirectory returns the containing directory of a file and the directory itself for a directory.
    /// </summary>
    [Fact]
    public void TestUPathGetFullDirectory()
    {
        Assert.Equal(new UDirectory("/a"), new UFile("/a/b.txt").GetFullDirectory());
        Assert.Equal(new UDirectory("/a/b"), new UFile("/a/b/c.txt").GetFullDirectory());
        Assert.Equal(new UDirectory("/a/b"), new UFile("/a/b/c").GetFullDirectory());
        Assert.Equal(new UDirectory("/"), new UFile("/a.txt").GetFullDirectory());
        Assert.Equal(new UDirectory("/a/b/c"), new UDirectory("/a/b/c").GetFullDirectory());
        Assert.Equal(new UDirectory("/a"), new UDirectory("/a").GetFullDirectory());
        Assert.Equal(new UDirectory("/"), new UDirectory("/").GetFullDirectory());
        Assert.Equal(new UDirectory(null), new UFile("a.txt").GetFullDirectory());
        Assert.Equal(new UDirectory(null), new UFile("").GetFullDirectory());

        Assert.Equal("a", new UDirectory("a").GetFullDirectory().FullPath);
        Assert.Equal("/a", new UDirectory("/a").GetFullDirectory().FullPath);
        Assert.Equal("a/b", new UDirectory("a/b").GetFullDirectory().FullPath);
        Assert.Equal("/b/c", new UDirectory("/b/c").GetFullDirectory().FullPath);
        Assert.Equal("ab/c", new UDirectory("ab/c").GetFullDirectory().FullPath);
        Assert.Equal("/ab/c", new UDirectory("/ab/c").GetFullDirectory().FullPath);

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal(new UDirectory("E:/"), new UFile("E:/a.txt").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/a"), new UFile("E:/a/b.txt").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/a/b"), new UFile("E:/a/b/c.txt").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/a/b"), new UFile("E:/a/b/c").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/a/b/c"), new UDirectory("E:/a/b/c").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/a"), new UDirectory("E:/a").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/"), new UDirectory("E:/").GetFullDirectory());
            Assert.Equal(new UDirectory("E:/"), new UDirectory("E:").GetFullDirectory());
            Assert.Equal(new UDirectory("E:"), new UDirectory("E:/").GetFullDirectory());
            Assert.Equal(new UDirectory("E:"), new UDirectory("E:").GetFullDirectory());

            Assert.Equal("E:/", new UDirectory("E:/").GetFullDirectory().FullPath);
            Assert.Equal("E:/", new UDirectory("E:").GetFullDirectory().FullPath);
            Assert.Equal("E:/a", new UDirectory("E:/a").GetFullDirectory().FullPath);
        }
    }

    /// <summary>
    /// Proves that GetComponents splits a path into its drive, its directories and its last component.
    /// </summary>
    [Fact]
    public void TestUPathGetComponents()
    {
        _ = new UDirectory("a/b");
        Assert.Empty(new UDirectory("").GetComponents());
        Assert.Empty(new UDirectory("/").GetComponents());
        Assert.Equal(new UDirectory("a").GetComponents(), ["a"]);
        Assert.Equal(new UDirectory("/a").GetComponents(), ["a"]);
        Assert.Equal(new UDirectory("a/b").GetComponents(), ["a", "b"]);
        Assert.Equal(new UDirectory("/a/b").GetComponents(), ["a", "b"]);
        Assert.Equal(new UDirectory("a/b/c").GetComponents(), ["a", "b", "c"]);
        Assert.Equal(new UDirectory("/a/b/c").GetComponents(), ["a", "b", "c"]);
        Assert.Equal(new UDirectory("c:").GetComponents(), ["c:"]);
        Assert.Equal(new UDirectory("c:/a").GetComponents(), ["c:", "a"]);
        Assert.Equal(new UDirectory("c:/a/b").GetComponents(), ["c:", "a", "b"]);
        Assert.Equal(new UDirectory("c:/a/b.ext").GetComponents(), ["c:", "a", "b.ext"]);

        Assert.Equal(new UFile("a").GetComponents(), ["a"]);
        Assert.Equal(new UFile("/a").GetComponents(), ["a"]);
        Assert.Equal(new UFile("a/b").GetComponents(), ["a", "b"]);
        Assert.Equal(new UFile("/a/b").GetComponents(), ["a", "b"]);
        Assert.Equal(new UFile("a/b/c").GetComponents(), ["a", "b", "c"]);
        Assert.Equal(new UFile("/a/b/c").GetComponents(), ["a", "b", "c"]);
        Assert.Equal(new UFile("c:/a").GetComponents(), ["c:", "a"]);
        Assert.Equal(new UFile("c:/a/b").GetComponents(), ["c:", "a", "b"]);
        Assert.Equal(new UFile("c:/a/b.ext").GetComponents(), ["c:", "a", "b.ext"]);
    }

    /// <summary>
    /// Proves that equality compares the normalized full path without case, across UFile and UDirectory.
    /// </summary>
    [Fact]
    public void TestUPathEquals()
    {
        Assert.True(new UFile("a/b.txt").Equals(new UFile("a/b.txt")));
        Assert.True(new UFile("A/B.TXT").Equals(new UFile("a/b.txt")));
        Assert.False(new UFile("a/b.txt").Equals(new UFile("a/c.txt")));
        Assert.False(new UFile("a/b.txt").Equals((UPath?)null));
        // Equality is on the full path only, so a file and a directory with the same path are equal.
        Assert.True(new UFile("a/b").Equals(new UDirectory("a/b")));

        Assert.True(new UFile("a/b.txt") == new UFile("A/B.TXT"));
        Assert.False(new UFile("a/b.txt") != new UFile("A/B.TXT"));
        Assert.True(new UFile("a/b.txt") == new UDirectory("a/b.txt"));
        Assert.True(new UFile("a/b.txt") != new UFile("a/c.txt"));

        Assert.True(new UFile("a/b.txt").Equals((object)new UFile("A/B.TXT")));
        Assert.False(new UFile("a/b.txt").Equals("a/b.txt"));
        Assert.False(new UFile("a/b.txt").Equals(null));
    }

    /// <summary>
    /// Proves that equal paths have equal hash codes and different paths have different ones.
    /// </summary>
    [Fact]
    public void TestUPathGetHashCode()
    {
        // Equal paths must have the same hash code: the hash is case insensitive like Equals.
        var path = new UFile("/a/b/c.txt");
        Assert.Equal(path.GetHashCode(), new UFile("/A/B/C.TXT").GetHashCode());
        Assert.Equal(path.GetHashCode(), new UDirectory("/a/b/c.txt").GetHashCode());

        // A hash that ignored the path would pass the equality checks above.
        Assert.NotEqual(new UFile("/a/b").GetHashCode(), new UFile("/a/c").GetHashCode());
    }

    /// <summary>
    /// Proves that CompareTo orders paths without case by their full path.
    /// </summary>
    [Fact]
    public void TestUPathCompare()
    {
        Assert.True(new UFile("a").CompareTo(new UFile("b")) < 0);
        Assert.True(new UFile("b").CompareTo(new UFile("a")) > 0);
        Assert.Equal(0, new UFile("a/b").CompareTo(new UFile("a/b")));
        // The comparison is case insensitive, as equality is.
        Assert.Equal(0, new UFile("A/B").CompareTo(new UFile("a/b")));
        Assert.True(new UFile("A").CompareTo(new UFile("b")) < 0);
        Assert.True(new UFile("/a").CompareTo(new UFile("/b")) < 0);
        Assert.True(new UDirectory("/b").CompareTo(new UDirectory("/a")) > 0);
    }

    /// <summary>
    /// Proves that ToString and the implicit string conversion both return the full path.
    /// </summary>
    [Fact]
    public void TestUPathToString()
    {
        Assert.Equal("a/b.txt", new UFile("a/b.txt").ToString());
        Assert.Equal("/a/b", new UDirectory("/a/b").ToString());
        Assert.Equal(string.Empty, new UDirectory(null).ToString());

        string fromFile = new UFile("/a/b.txt");
        Assert.Equal("/a/b.txt", fromFile);
        string? fromNull = (UFile?)null;
        Assert.Null(fromNull);
    }

    /// <summary>
    /// Proves that ToOSPath replaces the uniform separator with the separator of the running OS.
    /// </summary>
    [Fact]
    public void TestUPathToOSPath()
    {
        // The uniform path separator becomes the separator of the running OS.
        Assert.Equal("/a/b.txt".Replace('/', Path.DirectorySeparatorChar), new UFile("/a/b.txt").ToOSPath());
        Assert.Equal("a/b/c".Replace('/', Path.DirectorySeparatorChar), new UDirectory("a/b/c").ToOSPath());
        Assert.Equal(string.Empty, new UDirectory(null).ToOSPath());
    }

    /// <summary>
    /// Proves that Combine joins a directory and a relative path and resolves the '.' and '..' segments.
    /// </summary>
    [Fact]
    public void TestUPathCombine()
    {
        // TODO: not enough test!
        Assert.Equal(new UFile("e.txt"), UPath.Combine(".", new UFile("e.txt")));
        Assert.Equal(new UFile("/a/b/d/e.txt"), UPath.Combine("/a/b/c", new UFile("../d/e.txt")));
        Assert.Equal(new UFile("/d/e.txt"), UPath.Combine("/a/b/c", new UFile("../../../d/e.txt")));
        Assert.Equal(new UFile("/d/e.txt"), UPath.Combine("/a/b/c", new UFile("../../../../../../d/e.txt")));

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal(new UFile("C:/a/d/e.txt"), UPath.Combine("C:/a/b/c", new UFile("../../d/e.txt")));
            Assert.Equal(new UFile("C:/d/e.txt"), UPath.Combine("C:/a/b/c", new UFile("../../../d/e.txt")));
            Assert.Equal(new UFile("C:/d/e.txt"), UPath.Combine("C:/a/b/c", new UFile("../../../../../../d/e.txt")));
            Assert.Equal(new UFile("C:/a.txt"), UPath.Combine("C:/", new UFile("a.txt")));
            Assert.Equal(new UFile("C:/a/b.txt"), UPath.Combine("C:/a", new UFile("b.txt")));
            Assert.Equal(new UFile("C:/a.txt"), UPath.Combine("C:/", new UFile("./a.txt")));
            Assert.Equal(new UFile("C:/a/b.txt"), UPath.Combine("C:/a", new UFile("./b.txt")));
            Assert.Equal(new UFile("C:/a.txt"), UPath.Combine("C:/", new UFile("././a.txt")));
            Assert.Equal(new UFile("C:/a/b.txt"), UPath.Combine("C:/a", new UFile("././b.txt")));
        }
    }

    /// <summary>
    /// Proves that MakeRelative returns the path from an absolute anchor and rejects a relative anchor.
    /// </summary>
    [Fact]
    public void TestUPathMakeRelative()
    {
        // A relative path is already relative to everything.
        var relative = new UFile("a/b.txt");
        Assert.Same(relative, relative.MakeRelative(new UDirectory("/anchor")));

        Assert.Equal(new UDirectory("."), new UDirectory("/a/b").MakeRelative(new UDirectory("/a/b")));
        Assert.Equal(new UDirectory("c"), new UDirectory("/a/b/c").MakeRelative(new UDirectory("/a/b")));
        Assert.Equal(new UDirectory("../c"), new UDirectory("/a/c").MakeRelative(new UDirectory("/a/b")));
        Assert.Equal(new UDirectory("../../d"), new UDirectory("/d").MakeRelative(new UDirectory("/a/b")));
        Assert.Equal(new UFile("b.txt"), new UFile("/a/b.txt").MakeRelative(new UDirectory("/a")));
        Assert.Equal(new UFile("c/b.txt"), new UFile("/a/c/b.txt").MakeRelative(new UDirectory("/a")));

        // The anchor must be an absolute directory.
        Assert.Throws<ArgumentException>(() => new UFile("/a/b.txt").MakeRelative(new UDirectory("relative")));

        if (OperatingSystem.IsWindows())
        {
            // A path with a drive cannot be made relative to one without it, and the other way round.
            Assert.Throws<InvalidOperationException>(() => new UFile("E:/a.txt").MakeRelative(new UDirectory("/a")));
            Assert.Throws<InvalidOperationException>(() => new UFile("/a.txt").MakeRelative(new UDirectory("E:/a")));
        }
    }

    /// <summary>
    /// Proves that HasDirectoryChars finds either separator and reports false for a name without one.
    /// </summary>
    [Fact]
    public void TestUPathHasDirectoryChars()
    {
        Assert.True(UPath.HasDirectoryChars("a/b"));
        Assert.True(UPath.HasDirectoryChars("a/b.txt"));
        Assert.True(UPath.HasDirectoryChars(@"a\b"));
        Assert.True(UPath.HasDirectoryChars("/"));
        Assert.True(UPath.HasDirectoryChars("/a"));

        Assert.False(UPath.HasDirectoryChars("a"));
        Assert.False(UPath.HasDirectoryChars("a.txt"));
        Assert.False(UPath.HasDirectoryChars(string.Empty));
        Assert.False(UPath.HasDirectoryChars(null!));
    }

    /// <summary>
    /// Proves that IsValid accepts a path without a NUL character under the separator limit, and rejects the rest.
    /// </summary>
    [Fact]
    public void TestUPathIsValid()
    {
        Assert.True(UPath.IsValid("a"));
        Assert.True(UPath.IsValid("a/b.txt"));
        Assert.True(UPath.IsValid("/a/b"));
        Assert.True(UPath.IsValid("a//b"));
        Assert.True(UPath.IsValid(""));

        // A NUL character is invalid whatever the platform.
        Assert.False(UPath.IsValid("a\0b"));
        // The separator count is bounded, so that a hostile path cannot make Normalize allocate forever.
        Assert.False(UPath.IsValid(new string('/', 1025)));
        Assert.True(UPath.IsValid(new string('/', 1024)));

        if (OperatingSystem.IsWindows())
        {
            Assert.False(UPath.IsValid("a*b"));
            Assert.False(UPath.IsValid("a\"b"));
            Assert.False(UPath.IsValid("E:e"));
            Assert.False(UPath.IsValid("a/b:c"));
        }
    }

    /// <summary>
    /// Proves that normalization resolves '.', '..', repeated separators and backslashes.
    /// </summary>
    [Fact]
    public void TestUPathNormalize()
    {
        // TODO - maybe we should turn this method private? Or keep a single overload public?
        Assert.Equal("test.txt", new UDirectory("test.txt").FullPath);
        Assert.Equal("a", new UDirectory("a").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b").FullPath);

        // Test '..'
        Assert.Equal("../a", new UDirectory("../a").FullPath);
        Assert.Equal("../a/b/c", new UDirectory("../a/b/c").FullPath);
        Assert.Equal("../../a", new UDirectory("../../a").FullPath);
        Assert.Equal("b/c", new UDirectory("a/../b/c").FullPath);
        Assert.Equal("../b/c", new UDirectory("a/../../b/c").FullPath);
        Assert.Equal("a/c", new UDirectory("a/b/../c").FullPath);
        Assert.Equal("../c", new UDirectory("a/../../c").FullPath);
        Assert.Equal("..", new UDirectory("a/../../c/..").FullPath);
        Assert.Equal("../..", new UDirectory("a/../../c/../..").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b/c/..").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b/c/../").FullPath);

        // Test '.'
        Assert.Equal(".", new UDirectory(".").FullPath);
        Assert.Equal(".", new UDirectory("././.").FullPath);
        Assert.Equal("a/b", new UDirectory("a/././b").FullPath);
        Assert.Equal("a/b", new UDirectory("././a/b").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b/./.").FullPath);
        Assert.Equal("a/b", new UDirectory("a/b/././").FullPath);

        // Test duplicate '/'
        Assert.Equal("a/b/c", new UDirectory("a///b/c").FullPath);
        Assert.Equal("a/b/c", new UDirectory("a///b/c/").FullPath);
        Assert.Equal("a/b/c", new UDirectory("a/b/c/////").FullPath);
        Assert.Equal("/a/b/c", new UDirectory("////a/b/c/").FullPath);
        Assert.Equal("/", new UDirectory("/////").FullPath);

        // Test '\'
        Assert.Equal("a/b/c", new UDirectory(@"a\b\c").FullPath);

        // Test rooted path
        Assert.Equal("/a/b", new UDirectory("/a/b").FullPath);

        Assert.Equal("/", new UDirectory("/..").FullPath);
        Assert.Equal("..", new UDirectory("..").FullPath);
        Assert.Equal("..", new UDirectory("..").FullPath);
        Assert.Equal("/a", new UDirectory("/a/").FullPath);
        Assert.Equal("../../c.txt", new UFile("a/../../../c.txt").FullPath);

        if (OperatingSystem.IsWindows())
        {
            // Test drive
            Assert.Equal("C:/a/b/c", new UDirectory("C:/a/b/c").FullPath);
            Assert.Equal("C:/", new UDirectory("C:/..").FullPath);
            Assert.Equal("C:/", new UDirectory("C:/../").FullPath);
            Assert.Equal("C:/", new UDirectory("C:/../..").FullPath);
            Assert.Equal("C:/", new UDirectory("C:/../../").FullPath);
            Assert.Equal("E:/", new UDirectory("E:/..").FullPath);
        }
    }

    /// <summary>
    /// Proves that GetDirectoryAndFileName returns the path without the drive.
    /// </summary>
    [Fact]
    public void TestUFileGetDirectoryAndFileName()
    {
        Assert.Equal("/a/b/c.txt", new UFile("/a/b/c.txt").GetDirectoryAndFileName());
        Assert.Equal("a/b/c.txt", new UFile("a/b/c.txt").GetDirectoryAndFileName());
        Assert.Equal("/a/b/c", new UFile("/a/b/c").GetDirectoryAndFileName());
        Assert.Equal("a/b/c", new UFile("a/b/c").GetDirectoryAndFileName());

        if (OperatingSystem.IsWindows())
        {
            // GetDirectoryAndFileName excludes the drive by contract (see GetDirectoryAndFileNameWithoutExtension docs), so the drive is dropped even on Windows.
            Assert.Equal("/a/b.txt", new UFile("E:/a/b.txt").GetDirectoryAndFileName());
        }
    }

    /// <summary>
    /// Proves that GetFileName returns the last component, or null for an empty path.
    /// </summary>
    [Fact]
    public void TestUFileGetFileName()
    {
        Assert.Equal("c.txt", new UFile("/a/b/c.txt").GetFileName());
        Assert.Equal("c", new UFile("/a/b/c").GetFileName());
        Assert.Equal("c.txt", new UFile("c.txt").GetFileName());
        Assert.Equal("c", new UFile("c").GetFileName());
        // A leading dot is an extension: the name is empty and GetFileName returns the whole component.
        Assert.Equal(".txt", new UFile(".txt").GetFileName());

        Assert.Null(new UFile(null).GetFileName());
        Assert.Null(new UFile("").GetFileName());
    }

    /// <summary>
    /// Proves that GetFileExtension returns the last dotted extension only.
    /// </summary>
    [Fact]
    public void TestUFileGetFileExtension()
    {
        Assert.Equal(".txt", new UFile("/a/b/c.txt").GetFileExtension());
        Assert.Equal(".txt", new UFile("c.txt").GetFileExtension());
        // Only the last component of a dotted name is the extension.
        Assert.Equal(".gz", new UFile("a/b/c.tar.gz").GetFileExtension());
        Assert.Equal(".txt", new UFile(".txt").GetFileExtension());

        Assert.Null(new UFile("/a/b/c").GetFileExtension());
        Assert.Null(new UFile(null).GetFileExtension());
    }

    /// <summary>
    /// Proves that GetFileNameWithoutExtension removes the last extension only.
    /// </summary>
    [Fact]
    public void TestUFileGetFileNameWithExtension()
    {
        // GetFileName keeps the extension, GetFileNameWithoutExtension removes it.
        Assert.Equal("c.txt", new UFile("/a/b/c.txt").GetFileName());
        Assert.Equal("c", new UFile("/a/b/c.txt").GetFileNameWithoutExtension());
        Assert.Equal("c.tar", new UFile("/a/b/c.tar.gz").GetFileNameWithoutExtension());

        Assert.Equal("c", new UFile("/a/b/c").GetFileNameWithoutExtension());
        Assert.Null(new UFile(null).GetFileNameWithoutExtension());
        Assert.Null(new UFile("").GetFileNameWithoutExtension());
    }

    /// <summary>
    /// Proves that GetFullPathWithoutExtension removes the extension from the whole path.
    /// </summary>
    [Fact]
    public void TestUFileGetFullPathWithoutExtension()
    {
        Assert.Equal("/a/b/c", new UFile("/a/b/c.txt").GetFullPathWithoutExtension());
        Assert.Equal("c", new UFile("c.txt").GetFullPathWithoutExtension());
        Assert.Equal("a/b/c", new UFile("a/b/c.txt").GetFullPathWithoutExtension());
        Assert.Equal("/a/b/c.tar", new UFile("/a/b/c.tar.gz").GetFullPathWithoutExtension());

        // A path without an extension is returned unchanged.
        Assert.Equal("/a/b/c", new UFile("/a/b/c").GetFullPathWithoutExtension());

        if (OperatingSystem.IsWindows())
        {
            Assert.Equal("E:/a/b", new UFile("E:/a/b.txt").GetFullPathWithoutExtension());
        }
    }

    /// <summary>
    /// Proves that UFile.IsValid rejects a path that ends with a separator or holds an invalid character.
    /// </summary>
    [Fact]
    public void TestUFileIsValid()
    {
        Assert.True(UFile.IsValid("a.txt"));
        Assert.True(UFile.IsValid("/a/b.txt"));
        Assert.True(UFile.IsValid("a/b"));

        // A file path cannot end with a directory separator.
        Assert.False(UFile.IsValid("a/"));
        Assert.False(UFile.IsValid("a\\"));
        Assert.False(UFile.IsValid("/a/"));
        Assert.False(UFile.IsValid("/"));

        // A file path inherits the validity of a UPath.
        Assert.False(UFile.IsValid("a\0b"));

        Assert.Throws<ArgumentNullException>(() => UFile.IsValid(null!));

        if (OperatingSystem.IsWindows())
        {
            Assert.False(UFile.IsValid("*.txt"));
            Assert.False(UFile.IsValid("a\"b.txt"));
        }
    }

    /// <summary>
    /// Proves that Contains accepts a path below the directory only, without case.
    /// </summary>
    [Fact]
    public void TestUDirectoryContains()
    {
        var directory = new UDirectory("/a/b");
        Assert.True(directory.Contains(new UFile("/a/b/c.txt")));
        Assert.True(directory.Contains(new UDirectory("/a/b/c")));
        Assert.True(directory.Contains(new UFile("/a/b/c/d.txt")));
        // The comparison is case insensitive, as equality is.
        Assert.True(directory.Contains(new UFile("/A/B/C.TXT")));

        // A sibling whose name merely starts with the same characters is not contained.
        Assert.False(directory.Contains(new UFile("/a/bc/d.txt")));
        Assert.False(directory.Contains(new UFile("/a")));
        // A directory does not contain itself.
        Assert.False(directory.Contains(new UFile("/a/b")));
        Assert.False(directory.Contains(new UFile("a/b/c.txt")));

        Assert.Throws<ArgumentNullException>(() => directory.Contains(null!));
    }

    /// <summary>
    /// Proves that GetDirectoryName returns the last directory name, or an empty string at the root.
    /// </summary>
    [Fact]
    public void TestUDirectoryGetDirectoryName()
    {
        Assert.Equal("b", new UDirectory("/a/b").GetDirectoryName());
        Assert.Equal("dir", new UDirectory("a/dir/").GetDirectoryName());
        Assert.Equal("a", new UDirectory("/a").GetDirectoryName());
        Assert.Equal("a", new UDirectory("C:/a").GetDirectoryName());
        Assert.Equal(string.Empty, new UDirectory("/").GetDirectoryName());
        Assert.Equal(string.Empty, new UDirectory("").GetDirectoryName());
    }
}
