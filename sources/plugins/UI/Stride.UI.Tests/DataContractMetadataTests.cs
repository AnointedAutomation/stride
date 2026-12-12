// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Linq;
using System.Reflection;
using Stride.Core;
using Stride.Core.Reflection;
using Xunit;

namespace Stride.UI.Tests;

public class DataContractMetadataTests
{
    /// <summary>
    /// Proves that every data contract metadata class of the Stride.UI assembly has a field or property of the same name and type on its data contract.
    /// </summary>
    [Fact]
    public void BuiltInMetadataClasses_NoMismatch()
    {
        var attributeRegistry = new AttributeRegistry();
        var assembly = typeof(Controls.Button).Assembly;
        var checkedTypeCount = 0;

        foreach (var type in assembly.GetTypes())
        {
            if (!type.GetCustomAttributes<DataContractMetadataTypeAttribute>(inherit: false).Any())
                continue;

            var mismatches = DataContractMetadataValidator.FindMismatches(type, attributeRegistry);
            Assert.True(mismatches.Count == 0, $"{type.FullName}: {string.Join(" ", mismatches)}");
            checkedTypeCount++;
        }

        Assert.True(checkedTypeCount > 0, "The Stride.UI assembly has no data contract metadata type to check.");
    }
}
