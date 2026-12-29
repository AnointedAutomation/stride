// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Mono.Cecil;
using Xunit;

namespace Stride.Core.AssemblyProcessor.Tests;

/// <summary>
/// Tests the scan that decides whether an assembly is registered in the <c>Assets</c> category, where the editor and
/// the asset compiler look for asset types.
/// </summary>
/// <remarks>
/// The modules are built in memory, not read from built assemblies: this project must not reference the engine, which a
/// reference to a built asset assembly would. The base type lives in another module, as <c>Stride.Core.Assets.Asset</c>
/// does for a game.
/// </remarks>
public class AssetAssemblyRegistrationTests
{
    /// <summary>
    /// Proves that a class deriving from <c>Stride.Core.Assets.Asset</c> makes its assembly an asset assembly, even when
    /// the base class lives in another assembly.
    /// </summary>
    [Fact]
    public void ContainsAssetType_AssemblyWithAssetSubclass_True()
    {
        var assetsAssembly = AssemblyDefinition.CreateAssembly(
            new AssemblyNameDefinition("Stride.Core.Assets", new Version(1, 0)), "Stride.Core.Assets", ModuleKind.Dll);
        var assetType = new TypeDefinition("Stride.Core.Assets", "Asset", TypeAttributes.Public | TypeAttributes.Class);
        assetsAssembly.MainModule.Types.Add(assetType);
        var resolver = new SingleAssemblyResolver(assetsAssembly);

        var gameModule = CreateModule("Game", resolver);
        var intermediate = new TypeDefinition("Library", "BaseAsset", TypeAttributes.Public | TypeAttributes.Abstract, assetType);
        assetsAssembly.MainModule.Types.Add(intermediate);
        var assetTypeReference = gameModule.ImportReference(intermediate);
        gameModule.Types.Add(new TypeDefinition("Game", "MyAsset", TypeAttributes.Public | TypeAttributes.Class, assetTypeReference));

        Assert.True(SerializationProcessor.ContainsAssetType(gameModule, TextWriter.Null));
    }

    /// <summary>
    /// Proves that a class deriving from a type that does not reach <c>Stride.Core.Assets.Asset</c> leaves its assembly
    /// out of the <c>Assets</c> category.
    /// </summary>
    [Fact]
    public void ContainsAssetType_AssemblyWithoutAsset_False()
    {
        var gameModule = CreateModule("Game", new DefaultAssemblyResolver());
        var baseType = new TypeDefinition("Game", "MyComponent", TypeAttributes.Public | TypeAttributes.Class);
        gameModule.Types.Add(baseType);
        gameModule.Types.Add(new TypeDefinition("Game", "MyDerivedComponent", TypeAttributes.Public | TypeAttributes.Class, baseType));

        Assert.False(SerializationProcessor.ContainsAssetType(gameModule, TextWriter.Null));
    }

    [Fact]
    public void MissingBaseAssemblyReportsTheDerivedTypeAndKeepsTheResolutionError()
    {
        using var resolver = new DefaultAssemblyResolver();
        using var module = CreateModule("Game", resolver);
        var reference = new AssemblyNameReference("MissingAssetLibrary", new Version(1, 0));
        var baseType = new TypeReference("Library", "AssetBase", module, reference);
        module.Types.Add(new TypeDefinition("Game", "MyAsset", TypeAttributes.Public | TypeAttributes.Class, baseType));
        using var log = new StringWriter();

        var failure = Assert.Throws<InvalidOperationException>(() => SerializationProcessor.ContainsAssetType(module, log));

        Assert.IsType<AssemblyResolutionException>(failure.InnerException);
        Assert.Contains("Game.MyAsset", failure.Message);
        Assert.Contains("Library.AssetBase", failure.Message);
        Assert.Contains("MissingAssetLibrary", failure.Message);
        Assert.Contains(failure.Message, log.ToString());
    }

    private static ModuleDefinition CreateModule(string name, IAssemblyResolver resolver)
        => ModuleDefinition.CreateModule(name, new ModuleParameters { Kind = ModuleKind.Dll, AssemblyResolver = resolver });

    // The only assembly the modules under test reference: the one that defines Asset
    private sealed class SingleAssemblyResolver(AssemblyDefinition assembly) : IAssemblyResolver
    {
        public AssemblyDefinition? Resolve(AssemblyNameReference name)
            => string.Equals(name.Name, assembly.Name.Name, StringComparison.OrdinalIgnoreCase) ? assembly : null;

        public AssemblyDefinition? Resolve(AssemblyNameReference name, ReaderParameters parameters) => Resolve(name);

        public void Dispose()
        {
        }
    }
}
