// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Stride.Core.Settings;
using Xunit;

namespace Stride.Core.Design.Tests.IO;

/// <summary>
/// Tests that <see cref="UPath"/> hashes a path with the same rule its equality uses, also for Unicode paths.
/// </summary>
public class TestUPathUnicodeHashing
{
    /// <summary>
    /// Proves that two <see cref="UFile"/> values that compare equal also have equal hash codes, for Greek final
    /// sigma, a supplementary plane case pair and ASCII.
    /// </summary>
    [Theory]
    [InlineData("Assets/σ.png", "Assets/ς.png")]
    [InlineData("Assets/\U00010400.png", "Assets/\U00010428.png")]
    [InlineData("Assets/ABC.png", "Assets/abc.png")]
    public void UFile_EqualPaths_HaveEqualHashCodes(string left, string right)
    {
        var file = new UFile(left);
        var other = new UFile(right);

        Assert.True(file.Equals(other));
        Assert.Equal(file.GetHashCode(), other.GetHashCode());
    }

    /// <summary>
    /// Proves that two <see cref="UDirectory"/> values that compare equal also have equal hash codes, for Greek final
    /// sigma, a supplementary plane case pair and ASCII.
    /// </summary>
    [Theory]
    [InlineData("Assets/σ", "Assets/ς")]
    [InlineData("Assets/\U00010400", "Assets/\U00010428")]
    [InlineData("Assets/ABC", "Assets/abc")]
    public void UDirectory_EqualPaths_HaveEqualHashCodes(string left, string right)
    {
        var directory = new UDirectory(left);
        var other = new UDirectory(right);

        Assert.True(directory.Equals(other));
        Assert.Equal(directory.GetHashCode(), other.GetHashCode());
    }

    /// <summary>
    /// Proves that a dictionary keyed by a <see cref="UFile"/> finds an equal path that differs only by the case of a
    /// Unicode letter.
    /// </summary>
    [Fact]
    public void Dictionary_FindsEqualUnicodeKey()
    {
        var dictionary = new Dictionary<UFile, int> { [new UFile("Assets/σ.png")] = 42 };

        Assert.True(dictionary.ContainsKey(new UFile("Assets/ς.png")));
    }

    /// <summary>
    /// Proves that a set of <see cref="UFile"/> values keep one entry for two paths that differ only by the case of a
    /// Unicode letter.
    /// </summary>
    [Fact]
    public void HashSet_DeduplicatesEqualUnicodePaths()
    {
        var set = new HashSet<UFile> { new UFile("Assets/σ.png"), new UFile("Assets/ς.png") };

        Assert.Single(set);
    }

    /// <summary>
    /// Proves that <see cref="SettingsContainer.GetSettingsKey"/> finds a registered key whose name differs only by the
    /// case of a Unicode letter.
    /// </summary>
    [Fact]
    public void SettingsContainer_GetSettingsKey_FindsEqualUnicodeName()
    {
        var container = new SettingsContainer();
        var key = new SettingsKey<int>("Settings/σ", container, 42);

        Assert.Same(key, container.GetSettingsKey("Settings/ς"));
    }
}
