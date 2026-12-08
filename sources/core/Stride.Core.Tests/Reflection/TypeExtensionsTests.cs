// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Xunit;

namespace Stride.Core.Tests.Reflection;

public class TypeExtensionsTests
{
    private enum SampleEnum
    {
        A,
    }

    private struct PureStruct
    {
        public PureStruct() { }

        public int Value = 0;
    }

    private struct MixedStruct
    {
        public MixedStruct() { }

        public string? Text = null;
    }

    [Fact]
    public void Default_ReturnsZeroForValueTypesAndNullForReferences()
    {
        Assert.Equal(0, typeof(int).Default());
        Assert.Equal(default(DateTime), typeof(DateTime).Default());
        Assert.Null(typeof(string).Default());
    }

    [Fact]
    public void IsNumeric_CoversIntegralAndFloatingPointTypes()
    {
        Assert.True(typeof(int).IsNumeric());
        Assert.True(typeof(ulong).IsNumeric());
        Assert.True(typeof(float).IsNumeric());
        Assert.True(typeof(decimal).IsNumeric());
        Assert.False(typeof(bool).IsNumeric());
        Assert.False(typeof(char).IsNumeric());
        Assert.False(typeof(string).IsNumeric());
    }

    [Fact]
    public void IsIntegral_ExcludesFloatingPointAndChar()
    {
        Assert.True(typeof(byte).IsIntegral());
        Assert.True(typeof(long).IsIntegral());
        Assert.False(typeof(double).IsIntegral());
        Assert.False(typeof(char).IsIntegral());
        Assert.False(typeof(decimal).IsIntegral());
    }

    [Fact]
    public void IsNullable_DetectsNullableValueTypes()
    {
        Assert.True(typeof(int?).IsNullable());
        Assert.False(typeof(int).IsNullable());
        Assert.False(typeof(string).IsNullable());
    }

    [Fact]
    public void IsStruct_ExcludesPrimitivesAndEnums()
    {
        Assert.True(typeof(DateTime).IsStruct());
        Assert.True(typeof(PureStruct).IsStruct());
        Assert.False(typeof(int).IsStruct());
        Assert.False(typeof(SampleEnum).IsStruct());
        Assert.False(typeof(string).IsStruct());
    }

    [Fact]
    public void IsPureValueType_RequiresEveryFieldToBeAValueType()
    {
        Assert.True(typeof(int).IsPureValueType());
        Assert.True(typeof(DateTime).IsPureValueType());
        Assert.True(typeof(PureStruct).IsPureValueType());
        Assert.False(typeof(MixedStruct).IsPureValueType());
        Assert.False(typeof(string).IsPureValueType());
        Assert.False(typeof(IntPtr).IsPureValueType());
    }

    [Fact]
    public void GetInterfaceAndHasInterface_ResolveGenericInterfaceDefinitions()
    {
        Assert.Equal(typeof(IEnumerable<int>), typeof(List<int>).GetInterface(typeof(IEnumerable<>)));
        Assert.Equal(typeof(ICollection<int>), typeof(List<int>).GetInterface(typeof(ICollection<>)));
        Assert.Null(typeof(List<int>).GetInterface(typeof(IDictionary<,>)));
        Assert.Equal(typeof(IDisposable), typeof(Stream).GetInterface(typeof(IDisposable)));
        Assert.True(typeof(List<int>).HasInterface(typeof(IEnumerable<>)));
        Assert.False(typeof(List<int>).HasInterface(typeof(IDictionary<,>)));
    }

    [Fact]
    public void IsAnonymous_OnlyForCompilerGeneratedAnonymousTypes()
    {
        var anonymous = new { Value = 1 };

        Assert.True(anonymous.GetType().IsAnonymous());
        Assert.False(typeof(PureStruct).IsAnonymous());
        Assert.False(typeof(TypeExtensionsTests).IsAnonymous());
    }
}
