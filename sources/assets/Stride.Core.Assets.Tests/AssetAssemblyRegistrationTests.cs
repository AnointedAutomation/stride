// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core.Reflection;
using Xunit;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// Tests that an assembly which defines asset types is registered in the <c>Assets</c> category without hand registration.
/// </summary>
public class AssetAssemblyRegistrationTests
{
    /// <summary>
    /// Proves that the module initializer the assembly processor adds to this test assembly, which defines asset types,
    /// registers it in the <c>Assets</c> category, where the editor builds its "Add asset" menu from.
    /// </summary>
    [Fact]
    public void AssemblyWithAssetType_IsRegisteredInAssetsCategory()
    {
        Assert.Contains(typeof(AssetAssemblyRegistrationTests).Assembly, AssemblyRegistry.Find(AssemblyCommonCategories.Assets));
    }
}
