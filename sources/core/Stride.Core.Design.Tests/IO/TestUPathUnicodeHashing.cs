// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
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
    /// <summary>
    /// Proves that two files whose paths differ only in a case-folded character compare equal and hash equally.
    /// </summary>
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

    /// <summary>
    /// Proves that two directories whose paths differ only in a case-folded character compare equal and hash equally.
    /// </summary>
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

    /// <summary>
    /// Proves that a dictionary keyed by a path finds an equal path spelled with a different case-folded character.
    /// </summary>
    [Fact]
    public void Dictionary_FindsEqualUnicodeKey()
    {
        var dictionary = new Dictionary<UFile, int> { [new UFile("Assets/σ.png")] = 42 };

        Assert.True(dictionary.ContainsKey(new UFile("Assets/ς.png")));
    }

    /// <summary>
    /// Proves that a set of equal Unicode paths keeps only one entry.
    /// </summary>
    [Fact]
    public void HashSet_DeduplicatesEqualUnicodePaths()
    {
        var paths = new HashSet<UFile> { new UFile("Assets/σ.png"), new UFile("Assets/ς.png") };

        Assert.Single(paths);
    }

    /// <summary>
    /// Proves that a settings lookup by a differently spelled but equal name returns the existing key.
    /// </summary>
    [Fact]
    public void SettingsContainer_GetSettingsKey_FindsEqualUnicodeName()
    {
        var container = new SettingsContainer();
        var key = new SettingsKey<int>("Settings/σ", container, 42);

        Assert.Same(key, container.GetSettingsKey("Settings/ς"));
    }

    /// <summary>
    /// The contract of <see cref="object.GetHashCode"/>: equal objects have equal hash codes. Checks it for every
    /// pair of UTF-16 characters that <see cref="UPath"/> considers equal, rather than for chosen examples.
    /// </summary>
    [Fact]
    public void EveryEqualCharacterPair_HasEqualHashCodes()
    {
        // Ordinal-ignore-case compares uppercase forms, so equal characters are always in the same group.
        var groups = Enumerable.Range('A', 0x10000 - 'A')
            .Select(x => (char)x)
            .Where(c => !char.IsSurrogate(c) && c != UPath.DirectorySeparatorCharAlt)
            .GroupBy(char.ToUpperInvariant)
            .Select(x => x.Append(x.Key).Distinct().Select(c => new UFile($"Assets/{c}.png")).ToArray())
            .Where(x => x.Length > 1);

        var equalPairs = 0;
        var broken = new List<string>();
        foreach (var group in groups)
        {
            foreach (var left in group)
            {
                foreach (var right in group)
                {
                    if (ReferenceEquals(left, right) || !left.Equals(right))
                        continue;
                    equalPairs++;
                    if (left.GetHashCode() != right.GetHashCode())
                        broken.Add($"{left} / {right}");
                }
            }
        }

        Assert.Empty(broken);
        Assert.True(equalPairs > 1000, $"Only {equalPairs} equal pairs were compared.");
    }

    /// <summary>
    /// A constant hash would also satisfy the contract, but makes every lookup linear: different paths must spread.
    /// </summary>
    [Fact]
    public void DifferentPaths_SpreadOverHashCodes()
    {
        var hashes = Enumerable.Range(0, 10000).Select(x => new UFile($"Assets/Folder{x % 100}/File{x}.png").GetHashCode());

        Assert.True(hashes.Distinct().Count() > 9900);
    }

    /// <summary>
    /// Paths that are not equal stay different keys: accents and lookalike letters are not case variants.
    /// </summary>
    [Theory]
    [InlineData("Assets/e.png", "Assets/\u00E9.png")]
    [InlineData("Assets/\u00E9.png", "Assets/e\u0301.png")]
    [InlineData("Assets/a.png", "Assets/\u0430.png")]
    [InlineData("Assets/ss.png", "Assets/\u00DF.png")]
    public void DifferentPaths_StayDifferentKeys(string left, string right)
    {
        var paths = new HashSet<UFile> { new UFile(left), new UFile(right) };

        Assert.Equal(2, paths.Count);
    }
}
