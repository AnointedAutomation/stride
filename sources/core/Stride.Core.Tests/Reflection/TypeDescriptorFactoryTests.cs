// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Xunit;

namespace Stride.Core.Tests.Reflection;

public class TypeDescriptorFactoryTests
{
    private class Sample
    {
        public int Number { get; set; }
        public string? Text = null;

        [DataMemberIgnore]
        public int Ignored { get; set; }

        private int Hidden { get; set; }
    }

    private static DescriptorCategory CategoryOf(TypeDescriptorFactory factory, Type type)
    {
        var descriptor = factory.Find(type);
        Assert.NotNull(descriptor);
        return descriptor.Category;
    }

    /// <summary>
    /// Proves that asking the factory for the descriptor of no type returns nothing instead of throwing.
    /// </summary>
    [Fact]
    public void Find_ReturnsNullForANullType()
    {
        Assert.Null(new TypeDescriptorFactory().Find(null));
    }

    /// <summary>
    /// Proves that the factory picks the descriptor matching each kind of type: primitive, list, dictionary, set, array, nullable and object.
    /// </summary>
    [Fact]
    public void Find_ClassifiesPrimitivesCollectionsDictionariesSetsArraysAndNullables()
    {
        var factory = new TypeDescriptorFactory();

        Assert.Equal(DescriptorCategory.Primitive, CategoryOf(factory, typeof(int)));
        Assert.Equal(DescriptorCategory.List, CategoryOf(factory, typeof(List<int>)));
        Assert.Equal(DescriptorCategory.Dictionary, CategoryOf(factory, typeof(Dictionary<string, int>)));
        Assert.Equal(DescriptorCategory.Set, CategoryOf(factory, typeof(HashSet<int>)));
        Assert.Equal(DescriptorCategory.Array, CategoryOf(factory, typeof(int[])));
        Assert.Equal(DescriptorCategory.Nullable, CategoryOf(factory, typeof(int?)));
        Assert.Equal(DescriptorCategory.Object, CategoryOf(factory, typeof(Sample)));
    }

    /// <summary>
    /// Proves that the collection, nullable and dictionary descriptors report the element, underlying, key and value types.
    /// </summary>
    [Fact]
    public void Find_ReportsTheElementKeyAndUnderlyingTypes()
    {
        var factory = new TypeDescriptorFactory();

        Assert.Equal(typeof(int), Assert.IsType<ArrayDescriptor>(factory.Find(typeof(int[]))).ElementType);
        Assert.Equal(typeof(Sample), Assert.IsType<ListDescriptor>(factory.Find(typeof(List<Sample>))).ElementType);
        Assert.Equal(typeof(Guid), Assert.IsType<SetDescriptor>(factory.Find(typeof(HashSet<Guid>))).ElementType);
        Assert.Equal(typeof(int), Assert.IsType<NullableDescriptor>(factory.Find(typeof(int?))).UnderlyingType);

        var dictionary = Assert.IsType<DictionaryDescriptor>(factory.Find(typeof(Dictionary<string, int>)));
        Assert.Equal(typeof(string), dictionary.KeyType);
        Assert.Equal(typeof(int), dictionary.ValueType);
    }

    /// <summary>
    /// Proves that a multi-dimensional array gets the descriptor of an unsupported object, since only one dimension is supported.
    /// </summary>
    [Fact]
    public void Find_TreatsMultiDimensionalArraysAsUnsupportedObjects()
    {
        var descriptor = new TypeDescriptorFactory().Find(typeof(int[,]));

        Assert.NotNull(descriptor);
        Assert.Equal(DescriptorCategory.NotSupportedObject, descriptor.Category);
    }

    /// <summary>
    /// Proves that a factory caches one descriptor per type, so the same instance comes back for the same type.
    /// </summary>
    [Fact]
    public void Find_CachesOneDescriptorPerTypePerFactory()
    {
        var factory = new TypeDescriptorFactory();

        Assert.Same(factory.Find(typeof(Sample)), factory.Find(typeof(Sample)));
    }

    /// <summary>
    /// Proves that an object descriptor lists the readable members and leaves out the ignored, non-public and missing ones.
    /// </summary>
    [Fact]
    public void ObjectDescriptor_ListsTheReadableMembersAndSkipsTheIgnoredOnes()
    {
        var descriptor = Assert.IsType<ObjectDescriptor>(new TypeDescriptorFactory().Find(typeof(Sample)));

        Assert.Equal(2, descriptor.Count);
        Assert.True(descriptor.Contains(nameof(Sample.Number)));
        Assert.True(descriptor.Contains(nameof(Sample.Text)));
        Assert.False(descriptor.Contains(nameof(Sample.Ignored)));
        Assert.False(descriptor.Contains("Hidden"));
        var text = Assert.IsType<FieldDescriptor>(descriptor[nameof(Sample.Text)]);
        Assert.Equal(typeof(string), text.Type);
        Assert.Null(descriptor.TryGetMember("missing"));
    }
}
