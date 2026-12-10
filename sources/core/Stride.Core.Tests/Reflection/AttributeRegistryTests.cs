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

    /// <summary>
    /// Proves that the attributes declared on a type come back from the registry, both as the raw list and through the typed helper.
    /// </summary>
    [Fact]
    public void GetAttributes_ReturnsTheDeclaredAttributes()
    {
        var registry = new AttributeRegistry();

        Assert.Equal("declared", Assert.Single(registry.GetAttributes(typeof(Tagged)).OfType<TagAttribute>()).Value);
        Assert.Equal("declared", Assert.Single(registry.GetAttributes<TagAttribute>(typeof(Tagged))).Value);
    }

    /// <summary>
    /// Proves that an attribute inherited from a base type is returned only when inheritance is requested.
    /// </summary>
    [Fact]
    public void GetAttributes_HonoursTheInheritFlag()
    {
        var registry = new AttributeRegistry();

        Assert.Single(registry.GetAttributes(typeof(DerivedFromTagged), inherit: true).OfType<TagAttribute>());
        Assert.Empty(registry.GetAttributes(typeof(DerivedFromTagged), inherit: false).OfType<TagAttribute>());
    }

    /// <summary>
    /// Proves that the typed lookup returns the first matching attribute and null when the member has none.
    /// </summary>
    [Fact]
    public void GetAttribute_ReturnsTheFirstMatchOrNull()
    {
        var registry = new AttributeRegistry();

        var declared = registry.GetAttribute<TagAttribute>(typeof(Tagged));
        Assert.NotNull(declared);
        Assert.Equal("declared", declared.Value);
        Assert.Null(registry.GetAttribute<TagAttribute>(typeof(Plain)));
    }

    /// <summary>
    /// Proves that an attribute registered after the cache was filled replaces the declared attribute of the same type.
    /// </summary>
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
