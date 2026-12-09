// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Core.Mathematics;
using Stride.Rendering;

namespace Stride.Engine.Tests;

public class ParameterCollectionLayoutTypeTest
{
    /// <summary>
    ///   Proves that a layout update which keeps a parameter and its type copies the stored value unchanged.
    /// </summary>
    [Fact]
    public void UpdateLayout_SameKey_KeepsValue()
    {
        var key = new ValueParameterKey<Color3>("ParameterCollectionLayoutTypeTest.Color", 1);
        var value = new Color3(0.25f, 0.5f, 0.75f);

        var parameters = new ParameterCollection();
        parameters.Set(key, value);

        var layout = new ParameterCollectionLayout { BufferSize = key.Size };
        layout.LayoutParameterKeyInfos.Add(new ParameterKeyInfo(key, 0, 1));

        parameters.UpdateLayout(layout);

        Assert.Equal(value, parameters.Get(key));
    }

    /// <summary>
    ///   Proves that a layout storing a different type under an existing key name fails fast, instead of
    ///   copying the smaller value into the larger slot and zeroing the remaining bytes.
    /// </summary>
    [Fact]
    public void UpdateLayout_SizeChange_Throws()
    {
        var storedKey = new ValueParameterKey<Color3>("ParameterCollectionLayoutTypeTest.SameName", 1);
        var layoutKey = new ValueParameterKey<Color4>("ParameterCollectionLayoutTypeTest.SameName", 1);

        var parameters = new ParameterCollection();
        parameters.Set(storedKey, new Color3(1, 1, 1));

        var layout = new ParameterCollectionLayout { BufferSize = layoutKey.Size };
        layout.LayoutParameterKeyInfos.Add(new ParameterKeyInfo(layoutKey, 0, 1));

        var exception = Assert.Throws<InvalidOperationException>(() => parameters.UpdateLayout(layout));

        Assert.Contains(layoutKey.Name, exception.Message);
    }
}
