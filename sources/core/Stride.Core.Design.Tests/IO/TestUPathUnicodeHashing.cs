// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.IO;
using Stride.Core.Settings;
using Xunit;

namespace Stride.Core.Design.Tests.IO;

/// <summary>
/// Tests that <see cref="UPath"/> hashes the equivalence it compares: an ordinal-ignore-case one.
/// </summary>
public class TestUPathUnicodeHashing
{
    [Theory]
    [InlineData("Assets/σ.png", "Assets/ς.png")]
    [InlineData("Assets/\U00010400.png", "Assets/\U00010428.png")]
    [InlineData("Assets/ABC.png", "Assets/abc.png")]
    public void UFile_EqualPaths_HaveEqualHashCodes(string left, string right)
    {
        var a = new UFile(left);
        var b = new UFile(right);

        Assert.True(a.Equals(b));
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Theory]
    [InlineData("Assets/σ", "Assets/ς")]
    [InlineData("Assets/\U00010400", "Assets/\U00010428")]
    [InlineData("Assets/ABC", "Assets/abc")]
    public void UDirectory_EqualPaths_HaveEqualHashCodes(string left, string right)
    {
        var a = new UDirectory(left);
        var b = new UDirectory(right);

        Assert.True(a.Equals(b));
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Dictionary_FindsEqualUnicodeKey()
    {
        var dictionary = new Dictionary<UFile, int> { [new UFile("Assets/σ.png")] = 42 };

        Assert.True(dictionary.ContainsKey(new UFile("Assets/ς.png")));
    }

    [Fact]
    public void HashSet_DeduplicatesEqualUnicodePaths()
    {
        var paths = new HashSet<UFile> { new UFile("Assets/σ.png"), new UFile("Assets/ς.png") };

        Assert.Single(paths);
    }

    [Fact]
    public void SettingsContainer_GetSettingsKey_FindsEqualUnicodeName()
    {
        var container = new SettingsContainer();
        var key = new SettingsKey<int>("Settings/σ", container, 42);

        Assert.Same(key, container.GetSettingsKey("Settings/ς"));
    }
}
