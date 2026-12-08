// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Annotations;
using Xunit;

namespace Stride.Core.Tests.Annotations;

public class DataMemberRangeAttributeTests
{
    [Fact]
    public void ObsoleteConstructor_RejectsMoreThan15DecimalPlaces()
    {
#pragma warning disable CS0618
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(-100, 100));
#pragma warning restore CS0618

        Assert.Equal("decimals", exception.ParamName);
    }

    [Fact]
    public void MainConstructor_RejectsMoreThan15DecimalPlaces()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(minimum: 0, decimalPlaces: 16));

        Assert.Equal("decimalPlaces", exception.ParamName);
    }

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

    [Fact]
    public void ObsoleteConstructor_Accepts15()
    {
#pragma warning disable CS0618
        var attribute = new DataMemberRangeAttribute(0, 15);
#pragma warning restore CS0618

        Assert.Equal(15, attribute.DecimalPlaces);
    }

    [Fact]
    public void MainConstructor_RejectsBelowMinusOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DataMemberRangeAttribute(minimum: 0, decimalPlaces: -2));
    }
}
