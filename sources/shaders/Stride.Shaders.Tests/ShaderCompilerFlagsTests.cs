// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Graphics;
using Stride.Shaders.Compiler.Direct3D;

namespace Stride.Shaders.Parsers.Tests;

/// <summary>
/// The fxc flags of a Direct3D Shader build: the optimization level of each compilation mode, and the profile that decides
/// whether debug bytecode can be left unoptimized.
/// </summary>
public class ShaderCompilerFlagsTests
{
    /// <summary>
    /// Proves that debug bytecode on Level 10.0 and above skips optimization, so a debugger such as RenderDoc steps
    /// through the source rather than optimized code.
    /// </summary>
    [Theory]
    [InlineData(GraphicsProfile.Level_10_0)]
    [InlineData(GraphicsProfile.Level_10_1)]
    [InlineData(GraphicsProfile.Level_11_0)]
    [InlineData(GraphicsProfile.Level_11_1)]
    public void Debug_Level10AndAbove_SkipsOptimization(GraphicsProfile profile)
    {
        uint flags = ShaderCompiler.ComputeShaderFlags(isDebug: true, optimizationLevel: 0, profile);

        Assert.Equal(ShaderCompiler.D3DCOMPILE_DEBUG | ShaderCompiler.D3DCOMPILE_SKIP_OPTIMIZATION, flags);
    }

    /// <summary>
    /// Proves that debug bytecode below Level 10.0 keeps the debug flag alone, because unoptimized 9.x Shaders exceed the
    /// bytecode limits of that profile.
    /// </summary>
    [Theory]
    [InlineData(GraphicsProfile.Level_9_1)]
    [InlineData(GraphicsProfile.Level_9_3)]
    public void Debug_Level9_KeepsDebugOnly(GraphicsProfile profile)
    {
        uint flags = ShaderCompiler.ComputeShaderFlags(isDebug: true, optimizationLevel: 0, profile);

        Assert.Equal(ShaderCompiler.D3DCOMPILE_DEBUG, flags);
    }

    /// <summary>
    /// Proves that a release build maps every accepted optimization level, 0 to 3, to the fxc flag of that level.
    /// </summary>
    [Theory]
    [InlineData(0, ShaderCompiler.D3DCOMPILE_OPTIMIZATION_LEVEL0)]
    [InlineData(1, ShaderCompiler.D3DCOMPILE_OPTIMIZATION_LEVEL1)]
    [InlineData(2, ShaderCompiler.D3DCOMPILE_OPTIMIZATION_LEVEL2)]
    [InlineData(3, ShaderCompiler.D3DCOMPILE_OPTIMIZATION_LEVEL3)]
    public void Release_MapsOptimizationLevel(int optimizationLevel, uint expectedFlags)
    {
        uint flags = ShaderCompiler.ComputeShaderFlags(isDebug: false, optimizationLevel, GraphicsProfile.Level_11_0);

        Assert.Equal(expectedFlags, flags);
    }

    /// <summary>
    /// Proves that an optimization level outside 0 to 3 fails a release build with an error naming the value, instead of
    /// being silently compiled at level 1.
    /// </summary>
    [Fact]
    public void Release_InvalidLevel_Throws()
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            ShaderCompiler.ComputeShaderFlags(isDebug: false, optimizationLevel: 4, GraphicsProfile.Level_11_0);
        });

        Assert.Equal("optimizationLevel", exception.ParamName);
        Assert.Equal(4, exception.ActualValue);
    }
}
