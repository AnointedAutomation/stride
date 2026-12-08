// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Xunit;

namespace Stride.Core.Tests.Reflection;

public class AttributeRegistryTests
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
    private sealed class TagAttribute : Attribute
    {
        public TagAttribute(string value) => Value = value;

        public string Value { get; }
    }

    [Tag("declared")]
    private class Tagged
    {
    }

    private class DerivedFromTagged : Tagged
    {
    }

    private class Plain
    {
    }

    [Fact]
    public void GetAttributes_ReturnsTheDeclaredAttributes()
    {
        var registry = new AttributeRegistry();

        Assert.Equal("declared", Assert.Single(registry.GetAttributes(typeof(Tagged)).OfType<TagAttribute>()).Value);
        Assert.Equal("declared", Assert.Single(registry.GetAttributes<TagAttribute>(typeof(Tagged))).Value);
    }

    [Fact]
    public void GetAttributes_HonoursTheInheritFlag()
    {
        var registry = new AttributeRegistry();

        Assert.Single(registry.GetAttributes(typeof(DerivedFromTagged), inherit: true).OfType<TagAttribute>());
        Assert.Empty(registry.GetAttributes(typeof(DerivedFromTagged), inherit: false).OfType<TagAttribute>());
    }

    [Fact]
    public void GetAttribute_ReturnsTheFirstMatchOrNull()
    {
        var registry = new AttributeRegistry();

        var declared = registry.GetAttribute<TagAttribute>(typeof(Tagged));
        Assert.NotNull(declared);
        Assert.Equal("declared", declared.Value);
        Assert.Null(registry.GetAttribute<TagAttribute>(typeof(Plain)));
    }

    [Fact]
    public void Register_ReplacesADeclaredAttributeOfTheSameTypeEvenAfterTheCacheIsFilled()
    {
        var registry = new AttributeRegistry();
        var declared = registry.GetAttribute<TagAttribute>(typeof(Tagged));
        Assert.NotNull(declared);
        Assert.Equal("declared", declared.Value);

        registry.Register(typeof(Tagged), new TagAttribute("registered"));

        Assert.Equal("registered", Assert.Single(registry.GetAttributes(typeof(Tagged)).OfType<TagAttribute>()).Value);
    }
}
