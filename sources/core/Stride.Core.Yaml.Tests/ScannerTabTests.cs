// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.IO;
using Xunit;

namespace Stride.Core.Yaml.Tests;

public class ScannerTabTests
{
    [Fact]
    public void TabIndentation_ThrowsWithTabMessage()
    {
        var exception = Assert.Throws<SyntaxErrorException>(() => ScanToEnd("RootAssets:\n\t- a\n"));

        Assert.Contains("TAB", exception.Message);
        Assert.Contains("use spaces", exception.Message);
    }

    [Fact]
    public void OtherInvalidCharacter_KeepsGenericMessage()
    {
        var exception = Assert.Throws<SyntaxErrorException>(() => ScanToEnd("key: value\n`bad\n"));

        Assert.Contains("cannot start any token", exception.Message);
        Assert.DoesNotContain("TAB", exception.Message);
    }

    [Fact]
    public void TabInsideFlowContext_StillParses()
    {
        ScanToEnd("[a,\tb]");
    }

    private static void ScanToEnd(string yaml)
    {
        var scanner = new Scanner(new StringReader(yaml));
        while (scanner.MoveNext())
        {
        }
    }
}
