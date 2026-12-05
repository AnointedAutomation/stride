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
        public string? Text;

        [DataMemberIgnore]
        public int Ignored { get; set; }

        private int Hidden { get; set; }
    }

    [Fact]
    public void Find_ReturnsNullForANullType()
    {
        Assert.Null(new TypeDescriptorFactory().Find(null));
    }

    [Fact]
    public void Find_ClassifiesPrimitivesCollectionsDictionariesSetsArraysAndNullables()
    {
        var factory = new TypeDescriptorFactory();

        Assert.Equal(DescriptorCategory.Primitive, factory.Find(typeof(int))!.Category);
        Assert.Equal(DescriptorCategory.List, factory.Find(typeof(List<int>))!.Category);
        Assert.Equal(DescriptorCategory.Dictionary, factory.Find(typeof(Dictionary<string, int>))!.Category);
        Assert.Equal(DescriptorCategory.Set, factory.Find(typeof(HashSet<int>))!.Category);
        Assert.Equal(DescriptorCategory.Array, factory.Find(typeof(int[]))!.Category);
        Assert.Equal(DescriptorCategory.Nullable, factory.Find(typeof(int?))!.Category);
        Assert.Equal(DescriptorCategory.Object, factory.Find(typeof(Sample))!.Category);
    }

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

    [Fact]
    public void Find_TreatsMultiDimensionalArraysAsUnsupportedObjects()
    {
        var descriptor = new TypeDescriptorFactory().Find(typeof(int[,]));

        Assert.Equal(DescriptorCategory.NotSupportedObject, descriptor!.Category);
    }

    [Fact]
    public void Find_CachesOneDescriptorPerTypePerFactory()
    {
        var factory = new TypeDescriptorFactory();

        Assert.Same(factory.Find(typeof(Sample)), factory.Find(typeof(Sample)));
    }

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
