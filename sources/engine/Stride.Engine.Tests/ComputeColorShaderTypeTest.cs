// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;

using Xunit;

using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using Stride.Shaders;

namespace Stride.Engine.Tests;

public class ComputeColorShaderTypeTest
{
    /// <summary>
    ///   Proves that a color node bound to the specular key declares a 3-component constant member and sets
    ///   the matching Color3 value, so the shader member and the material value have one type.
    /// </summary>
    [Fact]
    public void SpecularValue_DeclaresThreeComponentMember()
    {
        var value = new Color4(0.8f, 0.4f, 0.2f, 1.0f);
        var context = new ShaderGeneratorContext();
        var computeColor = new ComputeColor(value) { PremultiplyAlpha = false };

        var shaderSource = computeColor.GenerateShaderSource(context, new MaterialComputeColorKeys(MaterialKeys.SpecularMap, MaterialKeys.SpecularValue));

        var classSource = Assert.IsType<ShaderClassSource>(shaderSource);
        Assert.Equal("ComputeColorConstantColor3Link", classSource.ClassName);
        Assert.Equal((Color3)value.ToColorSpace(context.ColorSpace), context.Parameters.Get(MaterialKeys.SpecularValue));
    }

    /// <summary>
    ///   Proves that a color node whose key cannot store a color fails fast, instead of declaring a
    ///   4-component member that the material never fills.
    /// </summary>
    [Fact]
    public void UnsupportedKeyType_Throws()
    {
        var key = new ValueParameterKey<Vector2>("ComputeColorShaderTypeTest.Unsupported", 1);
        var context = new ShaderGeneratorContext();
        var computeColor = new ComputeColor(new Color4(1, 1, 1, 1)) { Key = key };

        var exception = Assert.Throws<InvalidOperationException>(() => computeColor.GenerateShaderSource(context, new MaterialComputeColorKeys(null, key)));

        Assert.Contains(key.Name, exception.Message);
    }

    /// <summary>
    ///   Proves that a key name registered with another type fails fast in the generator instead of emitting
    ///   a member of that other type.
    /// </summary>
    [Fact]
    public void RegisteredOtherType_Throws()
    {
        var name = "ComputeColorShaderTypeTest.RegisteredOtherType";
        var registeredKey = new ValueParameterKey<Color4>(name, 1);
        ParameterKeys.Merge(registeredKey, null, name);

        var declaredKey = new ValueParameterKey<Color3>(name, 1);
        var context = new ShaderGeneratorContext();
        context.GetParameterKey(declaredKey);

        var exception = Assert.Throws<InvalidOperationException>(() => context.GetParameterKey(declaredKey));

        Assert.Contains(name, exception.Message);
    }
}
