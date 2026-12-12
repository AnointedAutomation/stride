// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Microsoft.Build.Locator;

namespace Stride.Core.Assets.Tests;

/// <summary>
/// The message of the exception that no MSBuild can be used, and the reason each instance that MSBuildLocator found was not used.
/// </summary>
public class TestMSBuildNotFoundMessage
{
    /// <summary>
    /// An instance is rejected with the reason the issue gives, and accepted exactly when today's predicate accepted it.
    /// </summary>
    [Theory]
    [InlineData(DiscoveryType.DotNetSdk, "10.0.100", true, 10, null)]
    [InlineData(DiscoveryType.DotNetSdk, "9.0.100", true, 10, "needs .NET 9")]
    [InlineData(DiscoveryType.VisualStudioSetup, "17.0", true, 10, "not a .NET SDK")]
    [InlineData(DiscoveryType.VisualStudioSetup, "15.0", false, 10, "older than 16.0")]
    [InlineData(DiscoveryType.DotNetSdk, "10.0.100", false, 10, "not a Visual Studio install")]
    [InlineData(DiscoveryType.DeveloperConsole, "17.0", false, 10, null)]
    public void RejectReason_MatchesTodaysPredicate(DiscoveryType type, string versionText, bool isNETCore, int netMajor, string? expectedReason)
    {
        var reason = PackageSessionPublicHelper.RejectReason(type, new Version(versionText), isNETCore, netMajor);

        if (expectedReason == null)
            Assert.Null(reason);
        else
            Assert.Contains(expectedReason, reason);
    }

    /// <summary>
    /// When MSBuildLocator found instances, the message keeps today's text and adds one line per instance with its path, its version and the reason it was not used.
    /// </summary>
    [Fact]
    public void BuildNotFoundMessage_ListsEveryInstance()
    {
        List<(string Name, Version Version, DiscoveryType Type, string MSBuildPath)> instances =
        [
            ("Visual Studio Community 2022", new Version(15, 0), DiscoveryType.VisualStudioSetup, @"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin"),
            (".NET SDK 9.0.100", new Version(9, 0, 100), DiscoveryType.DotNetSdk, "/usr/share/dotnet/sdk/9.0.100"),
        ];

        var message = PackageSessionPublicHelper.BuildNotFoundMessage(instances, string.Empty, true, 10);

        Assert.StartsWith("Could not find a MSBuild installation", message);
        foreach (var instance in instances)
            Assert.Contains(instance.MSBuildPath, message);
        Assert.Contains("15.0", message);
        Assert.Contains("9.0.100", message);
        Assert.Contains("not a .NET SDK", message);
        Assert.Contains("needs .NET 9, this process runs on .NET 10", message);
    }

    /// <summary>
    /// When MSBuildLocator found no instance, the message says so and lists nothing.
    /// </summary>
    [Fact]
    public void BuildNotFoundMessage_NoInstances_SaysSo()
    {
        var message = PackageSessionPublicHelper.BuildNotFoundMessage([], string.Empty, true, 10);

        Assert.Contains("MSBuildLocator found no MSBuild instance.", message);
        Assert.DoesNotContain("- ", message);
    }

    /// <summary>
    /// The text that explains the SDK that dotnet resolved appears in the message unchanged.
    /// </summary>
    [Fact]
    public void BuildNotFoundMessage_KeepsResolvedSdkText()
    {
        const string resolvedSdkText = "The .NET 9.0.100 SDK that dotnet uses in /home/user/MyGame needs .NET 9, but this process runs on .NET 10, and no .NET 10 SDK is installed. ";

        var message = PackageSessionPublicHelper.BuildNotFoundMessage([], resolvedSdkText, true, 10);

        Assert.Contains(resolvedSdkText, message);
    }
}
