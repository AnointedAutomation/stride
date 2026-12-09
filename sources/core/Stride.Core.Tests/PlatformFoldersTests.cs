// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;

namespace Stride.Core.Tests;

public class PlatformFoldersTests
{
    /// <summary>
    /// Proves that without a configured root the writable root goes to the per-user local application data folder.
    /// </summary>
    [Fact]
    public void ResolveWritableRoot_DefaultsToPerUserFolder()
    {
        var root = PlatformFolders.ResolveWritableRoot(null, "/opt/game/MyGame.dll", "/home/u/.local/share");

        Assert.Equal(Path.Combine("/home/u/.local/share", "Stride", "MyGame"), root);
    }

    /// <summary>
    /// Proves that a root chosen by the host is used unchanged.
    /// </summary>
    [Fact]
    public void ResolveWritableRoot_UsesConfiguredRoot()
    {
        var root = PlatformFolders.ResolveWritableRoot("/var/lib/mygame", "/opt/game/MyGame.dll", "/home/u/.local/share");

        Assert.Equal("/var/lib/mygame", root);
    }

    /// <summary>
    /// Proves that an unknown executable path or local application data folder fails instead of silently choosing another folder.
    /// </summary>
    [Fact]
    public void ResolveWritableRoot_ThrowsWhenExecutableUnknown()
    {
        Assert.Throws<InvalidOperationException>(() => PlatformFolders.ResolveWritableRoot(null, null, "/home/u/.local/share"));
        Assert.Throws<InvalidOperationException>(() => PlatformFolders.ResolveWritableRoot(null, "/opt/game/MyGame.dll", string.Empty));
    }

    /// <summary>
    /// Proves that the writable folders can be created when the application folder is read-only.
    /// </summary>
    [Fact]
    public void ApplicationFolders_AreOutsideReadOnlyAppFolder()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
            return;

        var appFolder = Path.Combine(Path.GetTempPath(), "stride-ro-app-" + Guid.NewGuid().ToString("N"));
        var userFolder = Path.Combine(Path.GetTempPath(), "stride-rw-user-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(appFolder);
        Directory.CreateDirectory(userFolder);
        File.SetUnixFileMode(appFolder, UnixFileMode.UserRead | UnixFileMode.UserExecute);

        try
        {
            var root = PlatformFolders.ResolveWritableRoot(null, Path.Combine(appFolder, "MyGame.dll"), userFolder);

            Assert.False(root.StartsWith(appFolder + Path.DirectorySeparatorChar, StringComparison.Ordinal));
            Directory.CreateDirectory(Path.Combine(root, "cache"));
            Assert.True(Directory.Exists(Path.Combine(root, "cache")));
        }
        finally
        {
            File.SetUnixFileMode(appFolder, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            Directory.Delete(appFolder, true);
            Directory.Delete(userFolder, true);
        }
    }

    /// <summary>
    /// Proves that the writable root cannot be changed once <see cref="PlatformFolders"/> has been used.
    /// </summary>
    [Fact]
    public void WritableRoot_CannotBeChangedAfterFirstUse()
    {
        _ = PlatformFolders.ApplicationBinaryDirectory;

        Assert.Throws<InvalidOperationException>(() => PlatformFolderOptions.WritableRoot = "/tmp/x");
    }

    /// <summary>
    /// Proves that the three public folder fields keep their names, accessibility and <see cref="string"/> type.
    /// </summary>
    [Theory]
    [InlineData("ApplicationLocalDirectory")]
    [InlineData("ApplicationRoamingDirectory")]
    [InlineData("ApplicationCacheDirectory")]
    public void PublicFieldsKeepTheirTypes(string fieldName)
    {
        var field = typeof(PlatformFolders).GetField(fieldName);

        Assert.NotNull(field);
        Assert.True(field.IsPublic);
        Assert.True(field.IsStatic);
        Assert.True(field.IsInitOnly);
        Assert.Equal(typeof(string), field.FieldType);
    }
}
