// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Collections.Generic;
using Stride.AssetCompiler;
using Stride.Core.Diagnostics;

namespace Stride.Core.Assets.Tests;

public class TestLavapipeConfiguration
{
    [Fact]
    public void ConfiguresOnlyWhenSoftwareRenderingIsOptedInAndNoDriverIsSet()
    {
        Assert.True(LavapipeConfiguration.ShouldConfigure("1", null));
        Assert.True(LavapipeConfiguration.ShouldConfigure("1", string.Empty));
        Assert.False(LavapipeConfiguration.ShouldConfigure(null, null));
        Assert.False(LavapipeConfiguration.ShouldConfigure("0", null));
        Assert.False(LavapipeConfiguration.ShouldConfigure("1", "/path/to/icd.json"));
    }

    [Fact]
    public void LogsWarningWhenLavapipeManifestIsMissing()
    {
        var logged = new List<ILogMessage>();
        void OnLogged(ILogMessage message) => logged.Add(message);

        GlobalLogger.GlobalMessageLogged += OnLogged;
        try
        {
            Assert.False(LavapipeConfiguration.Configure(() => false));
        }
        finally
        {
            GlobalLogger.GlobalMessageLogged -= OnLogged;
        }

        var warning = Assert.Single(logged, message =>
            message.Type == LogMessageType.Warning && message.Module == nameof(LavapipeConfiguration));
        Assert.Contains("Lavapipe", warning.Text);
    }

    [Fact]
    public void LogsNothingWhenLavapipeManifestIsFound()
    {
        var logged = new List<ILogMessage>();
        void OnLogged(ILogMessage message) => logged.Add(message);

        GlobalLogger.GlobalMessageLogged += OnLogged;
        try
        {
            Assert.True(LavapipeConfiguration.Configure(() => true));
        }
        finally
        {
            GlobalLogger.GlobalMessageLogged -= OnLogged;
        }

        Assert.DoesNotContain(logged, message => message.Module == nameof(LavapipeConfiguration));
    }
}
