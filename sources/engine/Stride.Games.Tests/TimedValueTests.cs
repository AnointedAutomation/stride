// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Xunit;
using Stride.Games.Time;

namespace Stride.Games.Tests;

public class TimedValueTests
{
    [Fact]
    public void TimedValue_Constructor_SetsTimeAndValue()
    {
        var timedValue = new TimedValue<string>(2.5, "a");

        Assert.Equal(2.5, timedValue.Time);
        Assert.Equal("a", timedValue.Value);

        timedValue.Time = 4.0;
        timedValue.Value = "b";

        Assert.Equal(4.0, timedValue.Time);
        Assert.Equal("b", timedValue.Value);
    }

    [Fact]
    public void ReadOnlyTimedValue_Constructor_SetsTimeAndValue()
    {
        var readOnlyTimedValue = new ReadOnlyTimedValue<int>(1.5, 42);

        Assert.Equal(1.5, readOnlyTimedValue.Time);
        Assert.Equal(42, readOnlyTimedValue.Value);
    }

    [Fact]
    public void ReadOnlyTimedValue_CopyConstructor_CopiesTimeAndValue()
    {
        var source = new TimedValue<int>(3.5, 7);

        var copy = new ReadOnlyTimedValue<int>(source);

        Assert.Equal(3.5, copy.Time);
        Assert.Equal(7, copy.Value);

        source.Time = 9.0;
        source.Value = 8;

        Assert.Equal(3.5, copy.Time);
        Assert.Equal(7, copy.Value);
    }
}
