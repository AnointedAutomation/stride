// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.IO;
using Stride.AssetCompiler;
using Stride.Core.IO;
using Stride.Core.Storage;
using Xunit;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// The bundle packer reading raw content, which has no chunk header.
/// </summary>
public sealed class TestBundlePackerRawContent : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), $"stride-bundle-packer-{Guid.NewGuid():N}");
    private readonly IVirtualFileProvider mount;
    private readonly ObjectDatabase database;
    private readonly DatabaseFileProvider provider;

    public TestBundlePackerRawContent()
    {
        Directory.CreateDirectory(directory);
        var url = $"/bundle_packer_{Guid.NewGuid():N}";
        mount = VirtualFileSystem.MountFileSystem(url, directory);
        database = new ObjectDatabase(url, "index", loadDefaultBundle: false);
        provider = new DatabaseFileProvider(database);
    }

    public void Dispose()
    {
        provider.Dispose();
        database.Dispose();
        mount.Dispose();
        Directory.Delete(directory, recursive: true);
    }

    /// <summary>
    /// An empty raw object packs with no references instead of crashing the bundle packer.
    /// </summary>
    [Fact]
    public void EmptyRawContentHasNoReferences()
    {
        // An empty file: shorter than the chunk magic, so it is raw data with nothing to reference.
        using (provider.OpenStream("Effects/Empty", VirtualFileMode.Create, VirtualFileAccess.Write))
        {
        }

        var bundle = new ResolvedBundle(new Bundle { Name = "default" });

        new BundlePacker().CollectBundle(provider, bundle, "Effects/Empty", referencedBy: null);

        Assert.Single(bundle.IndexMap);
    }
}
