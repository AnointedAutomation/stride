// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Serialization;
using Xunit;

namespace Stride.Core.Tests;

[DataContract]
public struct InheritedRef
{
    public string? Name { get; set; }
}

[DataContract("InheritedGenericBase", Inherited = true)]
public abstract class InheritedGenericBase
{
    [DataMember]
    public InheritedRef Ref { get; set; }
}

public abstract class InheritedGenericOne<T> : InheritedGenericBase;

public abstract class InheritedGenericTwo<T> : InheritedGenericOne<T>;

public abstract class InheritedGenericThree<T> : InheritedGenericTwo<T>;

public class LeafOneLevel : InheritedGenericOne<object>;

public class LeafTwoLevels : InheritedGenericTwo<object>;

public class LeafThreeLevels : InheritedGenericThree<object>;

public class TestSerializationInheritedGeneric
{
    /// <summary>
    /// Proves that a type with one generic base between it and the inherited contract keeps its data member.
    /// </summary>
    [Fact]
    public void OneGenericLevel_RoundTrips()
    {
        var source = new LeafOneLevel { Ref = new InheritedRef { Name = "a" } };

        var copy = TestSerialization.CopyBySerialization(source, TestSerialization.SerializationBackend.Binary);

        Assert.Equal("a", copy.Ref.Name);
    }

    /// <summary>
    /// Proves that a type with two generic bases between it and the inherited contract keeps its data member.
    /// </summary>
    [Fact]
    public void TwoGenericLevels_RoundTrips()
    {
        var source = new LeafTwoLevels { Ref = new InheritedRef { Name = "a" } };

        var copy = TestSerialization.CopyBySerialization(source, TestSerialization.SerializationBackend.Binary);

        Assert.Equal("a", copy.Ref.Name);
    }

    /// <summary>
    /// Proves that a type with three generic bases between it and the inherited contract keeps its data member.
    /// </summary>
    [Fact]
    public void ThreeGenericLevels_RoundTrips()
    {
        var source = new LeafThreeLevels { Ref = new InheritedRef { Name = "a" } };

        var copy = TestSerialization.CopyBySerialization(source, TestSerialization.SerializationBackend.Binary);

        Assert.Equal("a", copy.Ref.Name);
    }

    /// <summary>
    /// Proves that a copy declared as the inherited contract keeps the concrete leaf type and its data member
    /// when the runtime type is written.
    /// </summary>
    [Fact]
    public void TwoGenericLevels_AsBaseType_RoundTrips()
    {
        InheritedGenericBase source = new LeafTwoLevels { Ref = new InheritedRef { Name = "a" } };

        // A root declared as an abstract type has no instance of its own, so the copy goes through the extended
        // serialization, which stores the runtime type. The plain root path keeps its existing format.
        var memoryStream = new MemoryStream();
        var writer = new BinarySerializationWriter(memoryStream);
        writer.SerializeExtended(ref source, ArchiveMode.Serialize);
        writer.Flush();

        memoryStream.Seek(0, SeekOrigin.Begin);
        InheritedGenericBase copy = null!;
        var reader = new BinarySerializationReader(memoryStream);
        reader.SerializeExtended(ref copy, ArchiveMode.Deserialize);

        var leaf = Assert.IsType<LeafTwoLevels>(copy);
        Assert.Equal("a", leaf.Ref.Name);
    }
}
