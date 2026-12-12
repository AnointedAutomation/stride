// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.Serialization;
using Stride.Core.Extensions;
using Xunit;

namespace Stride.Core.Design.Tests.Extensions;

/// <summary>
/// Tests for <see cref="TypeDescriptorExtensions"/>.
/// </summary>
public class TestTypeDescriptorExtensions
{
    /// <summary>
    /// Proves that a public, non-generic, non-abstract type with a public parameterless constructor and a
    /// <see cref="DataContractAttribute"/> is still reported as instantiable.
    /// </summary>
    [Fact]
    public void IsInstantiableType_ConcreteType_True()
    {
        Assert.True(TypeDescriptorExtensions.IsInstantiableType(typeof(ConcreteSample)));
    }

    /// <summary>
    /// Proves that an open generic type definition is never reported as instantiable, because it cannot be constructed.
    /// </summary>
    [Fact]
    public void IsInstantiableType_OpenGeneric_False()
    {
        Assert.False(TypeDescriptorExtensions.IsInstantiableType(typeof(GenericSample<>)));
    }

    /// <summary>
    /// Proves that an open generic type definition with two type parameters is never reported as instantiable.
    /// </summary>
    [Fact]
    public void IsInstantiableType_OpenGenericTwoParameters_False()
    {
        Assert.False(TypeDescriptorExtensions.IsInstantiableType(typeof(GenericSample2<,>)));
    }
}

// The sample types are top-level, not nested in the test class: the assembly processor rejects a nested type that
// has generic parameters and a DataContract.
[DataContract]
public class ConcreteSample
{
}

[DataContract]
public class GenericSample<T>
{
}

[DataContract]
public class GenericSample2<T1, T2>
{
}
