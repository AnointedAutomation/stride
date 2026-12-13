// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using FsCheck;
using FsCheck.Xunit;
using Stride.Core.IO;
using Xunit;

namespace Stride.Core.Design.Tests;

/// <summary>
/// One segment of a uniform path: 1 to 8 characters the generator below can produce.
/// </summary>
public readonly record struct PathSegment(string Value);

/// <summary>
/// Generators of uniform paths, which stay in the character set a path accepts on every platform.
/// </summary>
public static class UPathGenerators
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz0123456789_";

    private static readonly Gen<int> SegmentLength = Gen.Elements(1, 2, 3, 4, 5, 6, 7, 8);

    private static readonly Gen<int> SegmentCount = Gen.Elements(1, 2, 3, 4, 5, 6);

    public static Gen<string> Segment =>
        from length in SegmentLength
        from chars in Gen.ListOf(length, Gen.Elements(Alphabet.ToCharArray()))
        select string.Concat(chars);

    public static Gen<string> AbsolutePath =>
        from count in SegmentCount
        from segments in Gen.ListOf(count, Segment)
        select "/" + string.Join("/", segments);
}

/// <summary>
/// Registers the path and segment generators with FsCheck.
/// </summary>
public static class UPathArbitraries
{
    public static Arbitrary<string> AbsolutePaths() => Arb.From(UPathGenerators.AbsolutePath);

    public static Arbitrary<PathSegment> Segments() => Arb.From(UPathGenerators.Segment.Select(s => new PathSegment(s)));
}

public class TestUPathProperties
{
    /// <summary>
    /// Proves that normalizing an already normalized path changes nothing.
    /// </summary>
    [Property(MaxTest = 200, Arbitrary = new[] { typeof(UPathArbitraries) })]
    public bool NormalizingTwiceEqualsNormalizingOnce(string p)
    {
        var once = new UFile(p).FullPath;

        return string.Equals(new UFile(once).FullPath, once, StringComparison.Ordinal);
    }

    /// <summary>
    /// Proves that a path and its upper-case form are equal and share a hash code.
    /// </summary>
    [Property(MaxTest = 200, Arbitrary = new[] { typeof(UPathArbitraries) })]
    public bool EqualPathsHaveEqualHashCodes(string p)
    {
        var path = new UFile(p);
        var upperCase = new UFile(p.ToUpperInvariant());

        return path.GetHashCode() == upperCase.GetHashCode() && path.Equals(upperCase);
    }

    /// <summary>
    /// Proves that combining a directory with the path made relative to it gives the original file.
    /// </summary>
    [Property(MaxTest = 200, Arbitrary = new[] { typeof(UPathArbitraries) })]
    public bool MakeRelativeThenCombineRoundTrips(string a, string f)
    {
        var directory = new UDirectory(a);
        var file = new UFile(f);
        var relative = (UFile)file.MakeRelative(directory);

        return UPath.Combine(directory, relative) == file;
    }

    /// <summary>
    /// Proves that '.' segments do not change the normalized path.
    /// </summary>
    [Property(MaxTest = 200, Arbitrary = new[] { typeof(UPathArbitraries) })]
    public bool DotSegmentsAreRemoved(string p)
    {
        var segments = p.Substring(1).Split('/');
        var withDotSegments = "/" + string.Join("/./", segments);

        return string.Equals(new UFile(withDotSegments).FullPath, new UFile(p).FullPath, StringComparison.Ordinal);
    }

    /// <summary>
    /// Proves that appending a segment and '..' returns the original directory.
    /// </summary>
    [Property(MaxTest = 200, Arbitrary = new[] { typeof(UPathArbitraries) })]
    public bool ParentSegmentCancelsTheSegmentBeforeIt(string p, PathSegment s)
    {
        return string.Equals(new UDirectory(p + "/" + s.Value + "/..").FullPath, new UDirectory(p).FullPath, StringComparison.Ordinal);
    }
}
