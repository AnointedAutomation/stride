// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.IO;
using Xunit;

namespace Stride.Core.Yaml.Tests;

public class ScannerTabTests
{
    /// <summary>
    /// Proves that a TAB used for indentation throws with a message that names the TAB and tells the user to use spaces.
    /// </summary>
    [Fact]
    public void TabIndentation_ThrowsWithTabMessage()
    {
        var exception = Assert.Throws<SyntaxErrorException>(() => ScanToEnd("RootAssets:\n\t- a\n"));

        Assert.Contains("TAB", exception.Message);
        Assert.Contains("use spaces", exception.Message);
    }

    /// <summary>
    /// Proves that any other character that cannot start a token keeps the generic message, which does not mention a TAB.
    /// </summary>
    [Fact]
    public void OtherInvalidCharacter_KeepsGenericMessage()
    {
        var exception = Assert.Throws<SyntaxErrorException>(() => ScanToEnd("key: value\n`bad\n"));

        Assert.Contains("cannot start any token", exception.Message);
        Assert.DoesNotContain("TAB", exception.Message);
    }

    /// <summary>
    /// Proves that a TAB inside a flow context is still accepted, because YAML allows it there.
    /// </summary>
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
