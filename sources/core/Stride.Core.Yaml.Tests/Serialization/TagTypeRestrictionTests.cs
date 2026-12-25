// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Stride.Core.Yaml.Serialization;
using Xunit;

namespace Stride.Core.Yaml.Tests.Serialization;

/// <summary>
/// The tag type policy: a tag may only name a type Stride serializes on purpose, and a tag must fit the member it is read for.
/// </summary>
public class TagTypeRestrictionTests
{
    public class PlainProbe
    {
        public string Name { get; set; }
    }

    [DataContract]
    public class ContractProbe
    {
        public string Name { get; set; }
    }

    public interface IShape
    {
    }

    [DataContract]
    public class Circle : IShape
    {
        public string Name { get; set; }
    }

    [DataContract]
    public class Holder
    {
        public IShape Shape { get; set; }
    }

    [DataContract]
    public class NullableHolder
    {
        public int? Number { get; set; }
    }

    public struct PlainStruct
    {
        public int Value { get; set; }
    }

    public enum ProbeEnum
    {
        First,
    }

    private static SerializerSettings CreateSettings(bool restrictTagTypes)
    {
        var settings = new SerializerSettings { RestrictTagTypes = restrictTagTypes };
        settings.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly);
        return settings;
    }

    /// <summary>
    /// Builds the tag the serializer writes for a type: the escaped short type name.
    /// </summary>
    private static string TagFor(Type type) => "!" + Uri.EscapeDataString(type.FullName!);

    /// <summary>
    /// A type without [DataContract] is refused at the root and on a member, and the error names both the type and the member.
    /// </summary>
    [Fact]
    public void RejectsTypeWithoutDataContract()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"{TagFor(typeof(PlainProbe))}\nName: probe"));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
        Assert.Contains("document root", exception.Message);

        // The same tag on a member names the member in the error.
        exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"Shape: {TagFor(typeof(PlainProbe))}\n  Name: probe", typeof(Holder)));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
        Assert.Contains("member 'Shape'", exception.Message);
    }

    /// <summary>
    /// A type marked [DataContract] can still be resolved by name for older files.
    /// </summary>
    [Fact]
    public void AcceptsDataContractTypeByName()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var probe = Assert.IsType<ContractProbe>(serializer.Deserialize($"{TagFor(typeof(ContractProbe))}\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }

    /// <summary>
    /// An explicitly registered tag mapping is trusted even when the type has no [DataContract].
    /// </summary>
    [Fact]
    public void AcceptsRegisteredTagMapping()
    {
        var settings = CreateSettings(restrictTagTypes: true);
        settings.RegisterTagMapping("plain", typeof(PlainProbe));
        var serializer = new Serializer(settings);

        var probe = Assert.IsType<PlainProbe>(serializer.Deserialize("!plain\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }

    /// <summary>
    /// A standard generic collection is allowed when its type argument is [DataContract].
    /// </summary>
    [Fact]
    public void AcceptsListOfDataContractType()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var list = Assert.IsType<List<ContractProbe>>(serializer.Deserialize($"{TagFor(typeof(List<ContractProbe>))}\n- Name: one\n- Name: two"));

        Assert.Equal(2, list.Count);
        Assert.Equal("one", list[0].Name);
        Assert.Equal("two", list[1].Name);
    }

    /// <summary>
    /// A standard generic collection is refused when its type argument lacks [DataContract], and the error names that argument.
    /// </summary>
    [Fact]
    public void RejectsListOfPlainType()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"{TagFor(typeof(List<PlainProbe>))}\n- Name: probe"));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
    }

    /// <summary>
    /// A tag type that is not assignable to the declared member type is refused, and the error names the member.
    /// </summary>
    [Fact]
    public void RejectsTagNotAssignableToDeclaredMember()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"Shape: {TagFor(typeof(ContractProbe))}\n  Name: probe", typeof(Holder)));

        Assert.Contains(typeof(ContractProbe).FullName!, exception.Message);
        Assert.Contains("member 'Shape'", exception.Message);
        Assert.Contains("is not assignable", exception.Message);
    }

    /// <summary>
    /// A [DataContract] tag type assignable to the declared interface is accepted.
    /// </summary>
    [Fact]
    public void AcceptsAssignableTag()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var holder = Assert.IsType<Holder>(serializer.Deserialize($"Shape: {TagFor(typeof(Circle))}\n  Name: circle", typeof(Holder)));

        var circle = Assert.IsType<Circle>(holder.Shape);
        Assert.Equal("circle", circle.Name);
    }

    /// <summary>
    /// The policy is opt-in: with unrestricted settings a type without [DataContract] still resolves.
    /// </summary>
    [Fact]
    public void UnrestrictedSettingsKeepOldBehaviour()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: false));

        var probe = Assert.IsType<PlainProbe>(serializer.Deserialize($"{TagFor(typeof(PlainProbe))}\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }

    /// <summary>
    /// An array of an allowed type is allowed.
    /// </summary>
    [Fact]
    public void AcceptsArrayOfDataContractType()
    {
        Assert.Equal(typeof(ContractProbe[]), ResolveTag(typeof(ContractProbe[])));
    }

    /// <summary>
    /// An array with a disallowed element type is refused, and the error names the element type.
    /// </summary>
    [Fact]
    public void RejectsArrayOfPlainType()
    {
        var exception = Assert.ThrowsAny<YamlException>(() => ResolveTag(typeof(PlainProbe[])));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
    }

    /// <summary>
    /// Nullable of an allowed type follows the rule for its underlying type.
    /// </summary>
    [Fact]
    public void AcceptsNullableOfAllowedType()
    {
        Assert.Equal(typeof(int?), ResolveTag(typeof(int?)));
    }

    /// <summary>
    /// Nullable of a disallowed type is refused, and the error names the underlying type.
    /// </summary>
    [Fact]
    public void RejectsNullableOfPlainType()
    {
        var exception = Assert.ThrowsAny<YamlException>(() => ResolveTag(typeof(PlainStruct?)));

        Assert.Contains(typeof(PlainStruct).FullName!, exception.Message);
    }

    /// <summary>
    /// Primitives, enums and Guid remain resolvable by tag.
    /// </summary>
    [Fact]
    public void AcceptsPrimitiveEnumAndGuidTags()
    {
        Assert.Equal(typeof(long), ResolveTag(typeof(long)));
        Assert.Equal(typeof(Guid), ResolveTag(typeof(Guid)));
        Assert.Equal(typeof(ProbeEnum), ResolveTag(typeof(ProbeEnum)));
    }

    /// <summary>
    /// A dictionary is allowed when its key and value types are allowed.
    /// </summary>
    [Fact]
    public void AcceptsDictionaryOfAllowedTypes()
    {
        Assert.Equal(typeof(Dictionary<string, ContractProbe>), ResolveTag(typeof(Dictionary<string, ContractProbe>)));
    }

    /// <summary>
    /// A dictionary with a disallowed type argument is refused, and the error names that argument.
    /// </summary>
    [Fact]
    public void RejectsDictionaryWithPlainArgument()
    {
        var exception = Assert.ThrowsAny<YamlException>(() => ResolveTag(typeof(Dictionary<string, PlainProbe>)));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
    }

    /// <summary>
    /// A refused tag throws on every read instead of caching a null type.
    /// </summary>
    [Fact]
    public void RefusedTypeIsNotCached()
    {
        var settings = CreateSettings(restrictTagTypes: true);
        var tag = TagFor(typeof(PlainProbe));

        Assert.ThrowsAny<YamlException>(() => settings.TagTypeRegistry.TypeFromTag(tag, out _));
        // A cached null would end the second read with a null type instead of a refusal.
        Assert.ThrowsAny<YamlException>(() => settings.TagTypeRegistry.TypeFromTag(tag, out _));
    }

    /// <summary>
    /// A tag assignable to the underlying type of a Nullable member is accepted.
    /// </summary>
    [Fact]
    public void AcceptsTagAssignableToNullableMember()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var holder = Assert.IsType<NullableHolder>(serializer.Deserialize($"Number: {TagFor(typeof(int))} 3", typeof(NullableHolder)));

        Assert.Equal(3, holder.Number);
    }

    /// <summary>
    /// A tag not assignable to a Nullable member is refused and names the tag type.
    /// </summary>
    [Fact]
    public void RejectsTagNotAssignableToNullableMember()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"Number: {TagFor(typeof(ContractProbe))}\n  Name: probe", typeof(NullableHolder)));

        Assert.Contains(typeof(ContractProbe).FullName!, exception.Message);
        Assert.Contains("is not assignable", exception.Message);
    }

    /// <summary>
    /// A registry passed to RegisterAssembly decides only for types in that assembly, and does not change the settings' own registry.
    /// </summary>
    [Fact]
    public void ForeignRegistryDecidesOnlyForItsAssembly()
    {
        var settings = new SerializerSettings { RestrictTagTypes = true };
        settings.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly);

        var foreign = new AttributeRegistry();
        foreign.Register(typeof(Exception), new DataContractAttribute());
        settings.TagTypeRegistry.RegisterAssembly(typeof(Exception).Assembly, foreign);

        // The foreign registry decides for a type in its assembly.
        Assert.Equal(typeof(Exception), settings.TagTypeRegistry.TypeFromTag(TagFor(typeof(Exception)), out _));

        // The settings' own registry is unchanged: a plain type from the test assembly is still refused.
        Assert.ThrowsAny<YamlException>(() => settings.TagTypeRegistry.TypeFromTag(TagFor(typeof(PlainProbe)), out _));
        Assert.Null(settings.Attributes.GetAttribute<DataContractAttribute>(typeof(PlainProbe)));
    }

    /// <summary>
    /// The settings' own attribute registry takes precedence over a foreign one for the same assembly, in either registration order.
    /// </summary>
    [Fact]
    public void SettingsRegistryTakesPrecedenceOverForeignRegistry()
    {
        // A foreign registry registered first is replaced when the settings register the assembly.
        var settings = new SerializerSettings { RestrictTagTypes = true };
        var foreign = new AttributeRegistry();
        foreign.Register(typeof(PlainProbe), new DataContractAttribute());
        settings.TagTypeRegistry.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly, foreign);
        settings.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly);
        Assert.ThrowsAny<YamlException>(() => settings.TagTypeRegistry.TypeFromTag(TagFor(typeof(PlainProbe)), out _));

        // A foreign registry registered later does not replace the settings' own registry.
        settings = new SerializerSettings { RestrictTagTypes = true };
        settings.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly);
        settings.TagTypeRegistry.RegisterAssembly(typeof(TagTypeRestrictionTests).Assembly, foreign);
        Assert.ThrowsAny<YamlException>(() => settings.TagTypeRegistry.TypeFromTag(TagFor(typeof(PlainProbe)), out _));
    }

    private static Type ResolveTag(Type type)
    {
        return CreateSettings(restrictTagTypes: true).TagTypeRegistry.TypeFromTag(TagFor(type), out _);
    }
}
