// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Xunit;

namespace Stride.Core.Yaml.Tests;

public class TestDataContractMetadataValidator
{
    [DataContractMetadataType(typeof(AllMembersMatchMetadata))]
    private class AllMembersMatchContract
    {
        public float A = 0;
        public string Name { get; set; }
    }

    private class AllMembersMatchMetadata
    {
        public float A = 0;
        public string Name { get; set; }
    }

    [DataContractMetadataType(typeof(FieldMatchesPropertyMetadata))]
    private class FieldMatchesPropertyContract
    {
        public float A { get; set; }
    }

    private class FieldMatchesPropertyMetadata
    {
        public float A = 0;
    }

    [DataContractMetadataType(typeof(MemberInBaseClassMetadata))]
    private class MemberInBaseClassContract : MemberInBaseClassBase
    {
    }

    private class MemberInBaseClassBase
    {
        public float A = 0;
    }

    private class MemberInBaseClassMetadata
    {
        public float A = 0;
    }

    [DataContractMetadataType(typeof(WrongTypeMetadata))]
    private class WrongTypeContract
    {
        public float A = 0;
    }

    private class WrongTypeMetadata
    {
        public int A = 0;
    }

    [DataContractMetadataType(typeof(MissingMemberMetadata))]
    private class MissingMemberContract
    {
        public float A = 0;
    }

    private class MissingMemberMetadata
    {
        public float A = 0;
        public float B = 0;
    }

    /// <summary>
    /// Proves that a metadata class whose members all match the data contract reports no mismatch.
    /// </summary>
    [Fact]
    public void AllMembersMatch_NoMismatch()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(AllMembersMatchContract), new AttributeRegistry());

        Assert.Empty(mismatches);
    }

    /// <summary>
    /// Proves that a metadata field matches a data contract property of the same name and type.
    /// </summary>
    [Fact]
    public void FieldMatchesProperty_NoMismatch()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(FieldMatchesPropertyContract), new AttributeRegistry());

        Assert.Empty(mismatches);
    }

    /// <summary>
    /// Proves that a member declared on a base class of the data contract matches.
    /// </summary>
    [Fact]
    public void MemberInBaseClass_NoMismatch()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(MemberInBaseClassContract), new AttributeRegistry());

        Assert.Empty(mismatches);
    }

    /// <summary>
    /// Proves that a metadata member with a type that differs from the data contract member is reported, with its name and both types.
    /// </summary>
    [Fact]
    public void WrongType_ReportsMember()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(WrongTypeContract), new AttributeRegistry());

        var message = Assert.Single(mismatches);
        Assert.Contains("'A'", message);
        Assert.Contains("System.Int32", message);
        Assert.Contains(typeof(WrongTypeMetadata).FullName!, message);
        Assert.Contains(typeof(WrongTypeContract).FullName!, message);
    }

    /// <summary>
    /// Proves that a metadata member with no matching data contract member is reported, with its name.
    /// </summary>
    [Fact]
    public void MissingMember_ReportsMember()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(MissingMemberContract), new AttributeRegistry());

        var message = Assert.Single(mismatches);
        Assert.Contains("'B'", message);
    }

    /// <summary>
    /// Proves that a type without a metadata class reports no mismatch.
    /// </summary>
    [Fact]
    public void NoAttribute_NoMismatch()
    {
        var mismatches = DataContractMetadataValidator.FindMismatches(typeof(NoAttributeContract), new AttributeRegistry());

        Assert.Empty(mismatches);
    }

    private class NoAttributeContract
    {
        public float A = 0;
    }
}
