// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Annotations;
using Xunit;

namespace Stride.Core.Tests.Annotations;

/// <summary>
/// Checks that <see cref="DataMemberRangeAttribute"/> refuses decimal places that <see cref="Math.Round(double, int)"/> cannot round to.
/// </summary>
public class DataMemberRangeAttributeTests
{
    /// <summary>
    /// Proves that the obsolete two-argument constructor refuses a decimal count above 15 instead of storing it.
    /// </summary>
    [Fact]
    public void ObsoleteConstructor_RejectsMoreThan15DecimalPlaces()
    {
#pragma warning disable CS0618
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(-100, 100));
#pragma warning restore CS0618

        Assert.Equal("decimals", exception.ParamName);
    }

    /// <summary>
    /// Proves that the main constructor refuses a decimal count above 15.
    /// </summary>
    [Fact]
    public void MainConstructor_RejectsMoreThan15DecimalPlaces()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(minimum: 0, decimalPlaces: 16));

        Assert.Equal("decimalPlaces", exception.ParamName);
    }

    /// <summary>
    /// Proves that -1, 0 and 15 decimal places are accepted, with -1 meaning that the count is left unset.
    /// </summary>
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(15)]
    public void MainConstructor_AcceptsValidDecimalPlaces(int places)
    {
        var attribute = new DataMemberRangeAttribute(minimum: 0, decimalPlaces: places);

        if (places == -1)
            Assert.Null(attribute.DecimalPlaces);
        else
            Assert.Equal(places, attribute.DecimalPlaces);
    }

    /// <summary>
    /// Proves that 15 is still the most the obsolete constructor accepts.
    /// </summary>
    [Fact]
    public void ObsoleteConstructor_Accepts15()
    {
#pragma warning disable CS0618
        var attribute = new DataMemberRangeAttribute(0, 15);
#pragma warning restore CS0618

        Assert.Equal(15, attribute.DecimalPlaces);
    }

    /// <summary>
    /// Proves that the main constructor refuses -2, which is below the -1 that means unset.
    /// </summary>
    [Fact]
    public void MainConstructor_RejectsBelowMinusOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(minimum: 0, decimalPlaces: -2));
    }
}
