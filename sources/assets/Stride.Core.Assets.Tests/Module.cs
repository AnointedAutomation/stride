// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.CompilerServices;

namespace Stride.Core.Assets.Tests;

// Somehow it helps Resharper NUnit to run module initializer first (to determine unit test configuration).
public class Module
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        // The assembly processor registers this assembly in the Assets category: it defines asset types.
        RuntimeHelpers.RunModuleConstructor(typeof(Asset).Module.ModuleHandle);

        PackageSessionPublicHelper.FindAndSetMSBuildVersion();
    }
}
