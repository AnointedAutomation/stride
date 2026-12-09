// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Shaders;

namespace Stride.Engine.Tests;

public class EffectValueKeyTypeTest
{
    /// <summary>
    ///   Proves that a shader value whose name is already declared reuses the declared key and takes the
    ///   shader default, so the key keeps the type the material sets.
    /// </summary>
    [Fact]
    public void ReflectedValue_SameType_ReusesDeclaredKey()
    {
        var name = "EffectValueKeyTypeTest.SameType";
        var declaredKey = new ValueParameterKey<Color3>(name, 1);
        ParameterKeys.Merge(declaredKey, null, name);

        var binding = new EffectValueDescription
        {
            KeyInfo = new EffectParameterKeyInfo { KeyName = name },
            DefaultValue = new Color3(1, 2, 3),
        };

        var resolved = Effect.FindOrCreateValueKey<Color3>(ref binding);

        Assert.Same(declaredKey, resolved);
        Assert.Equal(new Color3(1, 2, 3), declaredKey.DefaultValueMetadataT.DefaultValue);
    }

    /// <summary>
    ///   Proves that a shader value reflected with another type than the declared key fails fast, instead of
    ///   creating a second key with the same name and a type the material cannot fill.
    /// </summary>
    [Fact]
    public void ReflectedValue_OtherType_Throws()
    {
        var name = "EffectValueKeyTypeTest.OtherType";
        ParameterKeys.Merge(new ValueParameterKey<Color3>(name, 1), null, name);

        var binding = new EffectValueDescription
        {
            KeyInfo = new EffectParameterKeyInfo { KeyName = name },
        };

        var exception = Assert.Throws<InvalidOperationException>(() => Effect.FindOrCreateValueKey<Color4>(ref binding));

        Assert.Contains(name, exception.Message);
        Assert.Contains(nameof(Color3), exception.Message);
        Assert.Contains(nameof(Color4), exception.Message);
    }
}
