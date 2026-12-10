// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Assets;
using Stride.Core.Serialization;
using Xunit;

namespace Stride.Core.Tests.Serialization;

public class AttachedReferenceManagerTests
{
    private class Proxy
    {
    }

    private class NoEmptyConstructor
    {
        public NoEmptyConstructor(int value) => Value = value;

        public int Value { get; }
    }

    /// <summary>
    /// Proves that a URL set on an object is read back by both the URL getter and the attached reference getter.
    /// </summary>
    [Fact]
    public void SetUrl_IsReadBackByGetUrlAndGetAttachedReference()
    {
        var obj = new object();
        Assert.Null(AttachedReferenceManager.GetUrl(obj));

        AttachedReferenceManager.SetUrl(obj, "assets/texture");

        Assert.Equal("assets/texture", AttachedReferenceManager.GetUrl(obj));
        Assert.NotNull(AttachedReferenceManager.GetAttachedReference(obj));
    }

    /// <summary>
    /// Proves that asking for the reference of null or of an object nothing was attached to returns null.
    /// </summary>
    [Fact]
    public void GetAttachedReference_ReturnsNullForNullAndForUntrackedObjects()
    {
        Assert.Null(AttachedReferenceManager.GetAttachedReference(null));
        Assert.Null(AttachedReferenceManager.GetAttachedReference(new object()));
    }

    /// <summary>
    /// Proves that the reference of an object is created once and then shared by every getter.
    /// </summary>
    [Fact]
    public void GetOrCreateAttachedReference_ReturnsTheSameInstanceEveryTime()
    {
        var obj = new object();

        var first = AttachedReferenceManager.GetOrCreateAttachedReference(obj);

        Assert.Same(first, AttachedReferenceManager.GetOrCreateAttachedReference(obj));
        Assert.Same(first, AttachedReferenceManager.GetAttachedReference(obj));
    }

    /// <summary>
    /// Proves that a proxy object carries the reference that marks it as a proxy with the given id and location.
    /// </summary>
    [Fact]
    public void CreateProxyObject_MarksTheObjectAsAProxyWithItsIdAndLocation()
    {
        var id = new AssetId(Guid.NewGuid());

        var proxy = AttachedReferenceManager.CreateProxyObject<Proxy>(id, "assets/proxy");

        var reference = AttachedReferenceManager.GetAttachedReference(proxy);
        Assert.NotNull(reference);
        Assert.True(reference.IsProxy);
        Assert.Equal(id, reference.Id);
        Assert.Equal("assets/proxy", reference.Url);
    }

    /// <summary>
    /// Proves that creating a proxy by type fails loudly when the type has no parameterless constructor.
    /// </summary>
    [Fact]
    public void CreateProxyObject_ByType_ThrowsWhenTheTypeHasNoEmptyConstructor()
    {
        Assert.Throws<InvalidOperationException>(
            () => AttachedReferenceManager.CreateProxyObject(typeof(NoEmptyConstructor), new AssetId(Guid.NewGuid()), "assets/proxy"));
    }
}
