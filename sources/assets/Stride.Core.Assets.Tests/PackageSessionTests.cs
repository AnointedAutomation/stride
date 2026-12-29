// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Linq;
using Stride.Core.Diagnostics;
using Stride.Core.Reflection;
using Xunit;
using Xunit.Abstractions;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// Tests that a session loads the asset assemblies of every package it holds, whatever path of references leads to them.
/// </summary>
public class PackageSessionTests(ITestOutputHelper output) : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "Stride.PackageSession." + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            Directory.Delete(directory, recursive: true);
        }
        catch (IOException ex)
        {
            LogDeleteFailure(ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogDeleteFailure(ex);
        }
    }

    // The session loads the emitted assembly from disk, and Windows locks it until the test host exits.
    private void LogDeleteFailure(Exception ex)
        => output.WriteLine($"Unable to delete the temporary directory [{directory}]: {ex.Message}");

    /// <summary>
    /// Proves that the assembly of a library the game reaches only through another library is loaded, and registered in
    /// the <c>Assets</c> category, so the editor and the asset compiler find the asset types it defines.
    /// </summary>
    [Fact]
    public void TryLoadAssemblies_LoadsTransitiveAssetAssembly()
    {
        using var session = new PackageSession();

        // Game -> Lib2 -> MyAssets: only MyAssets holds an asset type
        var assetsAssemblyPath = EmitAssetLibrary("Stride.MyAssetsProbe" + Guid.NewGuid().ToString("N"));
        var assetsPackage = AddAssemblyPackage(session, "MyAssets", assetsAssemblyPath);
        var lib2 = AddProject(session, "Lib2", ProjectType.Library, assetsPackage);
        AddProject(session, "Game", ProjectType.Executable, lib2.Package);

        var log = new LoggerResult();
        session.LoadMissingAssets(log, [.. session.Packages]);

        var loadedAssembly = Assert.Single(assetsPackage.LoadedAssemblies).Assembly;
        Assert.NotNull(loadedAssembly);
        Assert.Contains(loadedAssembly.GetTypes(), type => typeof(Asset).IsAssignableFrom(type));
        Assert.Contains(loadedAssembly, AssemblyRegistry.Find(AssemblyCommonCategories.Assets));
        Assert.False(log.HasErrors, "The session load logged errors.");
    }

    [Fact]
    public void LoadingOnlyTheGameProjectDiscoversAnIndirectAssetLibrary()
    {
        var name = "MyAssets" + Guid.NewGuid().ToString("N");
        var library = WriteProject(name, new XElement("Reference", new XAttribute("Include", typeof(Asset).Assembly.Location)));
        File.WriteAllText(Path.ChangeExtension(library, ".cs"), """
            using Stride.Core.Assets;

            [AssetDescription(".indirect")]
            public class IndirectAsset : Asset { }
            """);
        var middle = WriteProject("Middle", new XElement("ProjectReference", new XAttribute("Include", library)));
        var game = WriteProject("Game", new XElement("ProjectReference", new XAttribute("Include", middle)), executable: true);
        File.WriteAllText(Path.ChangeExtension(game, ".cs"), "return 0;");

        var result = new PackageSessionResult();
        PackageSession.Load(game, result);
        using var session = result.Session;
        Assert.False(result.HasErrors, string.Join(Environment.NewLine, result.Messages.Select(x => x.Text)));
        var package = Assert.Single(session.Packages, item => item.Meta.Name == name);
        var assembly = Assert.Single(package.LoadedAssemblies).Assembly;
        Assert.NotNull(assembly);
        Assert.Contains(assembly, AssemblyRegistry.Find(AssemblyCommonCategories.Assets));
        Assert.IsAssignableFrom<Asset>(Activator.CreateInstance(assembly.GetType("IndirectAsset", throwOnError: true)!));
    }

    private string WriteProject(string name, XElement reference, bool executable = false)
    {
        var folder = Directory.CreateDirectory(Path.Combine(directory, name));
        var path = Path.Combine(folder.FullName, name + ".csproj");
        new XElement("Project", new XAttribute("Sdk", "Microsoft.NET.Sdk"),
            new XElement("PropertyGroup",
                new XElement("TargetFramework", "net10.0"),
                new XElement("OutputType", executable ? "Exe" : "Library"),
                new XElement("RestoreSources", directory)),
            new XElement("ItemGroup", reference)).Save(path);
        return path;
    }

    // A dependency package that holds the given assembly, as a NuGet package does
    private Package AddAssemblyPackage(PackageSession session, string name, string assemblyPath)
    {
        var package = CreatePackage(name);
        var container = new StandalonePackage(package) { IsDependencyPackage = true };
        container.Assemblies.Add(assemblyPath);
        session.Projects.Add(container);
        return package;
    }

    // A project of the game's reference chain, which depends on the given package and defines no asset type
    private SolutionProject AddProject(PackageSession session, string name, ProjectType type, Package dependency)
    {
        var package = CreatePackage(name);
        var project = new SolutionProject(package, Guid.NewGuid(), Path.Combine(directory, name, name + ".csproj"))
        {
            Type = type,
            ContainsAssetTypes = false,
        };
        project.FlattenedDependencies.Add(new Dependency(dependency));
        session.Projects.Add(project);
        return project;
    }

    private Package CreatePackage(string name)
    {
        var package = new Package
        {
            Meta = { Name = name, Version = new PackageVersion("1.0.0") },
            FullPath = Path.Combine(directory, name, name + ".sdpkg"),
            // The session loads only the packages whose dependencies are ready
            State = PackageState.DependenciesReady,
        };
        return package;
    }

    private string EmitAssetLibrary(string name)
    {
        var builder = new PersistedAssemblyBuilder(new AssemblyName(name), typeof(object).Assembly);
        var module = builder.DefineDynamicModule(name);
        module.DefineType("MyAssets.MyAsset", TypeAttributes.Public | TypeAttributes.Class, typeof(Asset)).CreateType();
        var path = Path.Combine(directory, name, name + ".dll");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        builder.Save(path);
        return path;
    }
}
