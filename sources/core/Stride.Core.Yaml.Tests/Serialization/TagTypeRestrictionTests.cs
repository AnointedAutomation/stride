// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Yaml.Serialization;
using Xunit;

namespace Stride.Core.Yaml.Tests.Serialization;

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

    [Fact]
    public void AcceptsDataContractTypeByName()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var probe = Assert.IsType<ContractProbe>(serializer.Deserialize($"{TagFor(typeof(ContractProbe))}\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }

    [Fact]
    public void AcceptsRegisteredTagMapping()
    {
        var settings = CreateSettings(restrictTagTypes: true);
        settings.RegisterTagMapping("plain", typeof(PlainProbe));
        var serializer = new Serializer(settings);

        var probe = Assert.IsType<PlainProbe>(serializer.Deserialize("!plain\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }

    [Fact]
    public void AcceptsListOfDataContractType()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var list = Assert.IsType<List<ContractProbe>>(serializer.Deserialize($"{TagFor(typeof(List<ContractProbe>))}\n- Name: one\n- Name: two"));

        Assert.Equal(2, list.Count);
        Assert.Equal("one", list[0].Name);
        Assert.Equal("two", list[1].Name);
    }

    [Fact]
    public void RejectsListOfPlainType()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"{TagFor(typeof(List<PlainProbe>))}\n- Name: probe"));

        Assert.Contains(typeof(PlainProbe).FullName!, exception.Message);
    }

    [Fact]
    public void RejectsTagNotAssignableToDeclaredMember()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var exception = Assert.Throws<YamlException>(() => serializer.Deserialize($"Shape: {TagFor(typeof(ContractProbe))}\n  Name: probe", typeof(Holder)));

        Assert.Contains(typeof(ContractProbe).FullName!, exception.Message);
        Assert.Contains("member 'Shape'", exception.Message);
        Assert.Contains("is not assignable", exception.Message);
    }

    [Fact]
    public void AcceptsAssignableTag()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: true));

        var holder = Assert.IsType<Holder>(serializer.Deserialize($"Shape: {TagFor(typeof(Circle))}\n  Name: circle", typeof(Holder)));

        var circle = Assert.IsType<Circle>(holder.Shape);
        Assert.Equal("circle", circle.Name);
    }

    [Fact]
    public void UnrestrictedSettingsKeepOldBehaviour()
    {
        var serializer = new Serializer(CreateSettings(restrictTagTypes: false));

        var probe = Assert.IsType<PlainProbe>(serializer.Deserialize($"{TagFor(typeof(PlainProbe))}\nName: probe"));

        Assert.Equal("probe", probe.Name);
    }
}
