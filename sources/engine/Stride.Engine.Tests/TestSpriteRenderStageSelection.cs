// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Engine;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Sprites;
using Xunit;

namespace Stride.Engine.Tests;

public class TestSpriteRenderStageSelection
{
    /// <summary>
    /// Proves that a sprite that ignores depth is put in the transparent stage even when its sprite is not
    /// transparent, and that a sprite without IgnoreDepth keeps the stage it had before.
    /// </summary>
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void Process_PicksStage(bool isTransparent, bool ignoreDepth, bool expectTransparent)
    {
        var (selector, renderSprite) = CreateSelectorAndSprite(isTransparent, ignoreDepth);

        selector.Process(renderSprite);

        Assert.Equal(expectTransparent, renderSprite.ActiveRenderStages[1].Active);
        Assert.Equal(!expectTransparent, renderSprite.ActiveRenderStages[0].Active);
    }

    /// <summary>
    /// Proves that IgnoreDepth does not bypass the render group of the selector: a sprite in another group is
    /// still left out of both stages.
    /// </summary>
    [Fact]
    public void Process_IgnoresOtherRenderGroups()
    {
        var (selector, renderSprite) = CreateSelectorAndSprite(isTransparent: false, ignoreDepth: true);
        selector.RenderGroup = RenderGroupMask.Group1;
        renderSprite.RenderGroup = RenderGroup.Group2;

        selector.Process(renderSprite);

        Assert.False(renderSprite.ActiveRenderStages[0].Active);
        Assert.False(renderSprite.ActiveRenderStages[1].Active);
    }

    private static (SpriteTransparentRenderStageSelector Selector, RenderSprite RenderSprite) CreateSelectorAndSprite(bool isTransparent, bool ignoreDepth)
    {
        var opaque = new RenderStage("Opaque", "Main") { Index = 0 };
        var transparent = new RenderStage("Transparent", "Main") { Index = 1 };
        var selector = new SpriteTransparentRenderStageSelector
        {
            OpaqueRenderStage = opaque,
            TransparentRenderStage = transparent,
            EffectName = "Test",
        };
        var renderSprite = new RenderSprite
        {
            Sprite = new Sprite { IsTransparent = isTransparent },
            IgnoreDepth = ignoreDepth,
            ActiveRenderStages = new ActiveRenderStage[2],
        };
        return (selector, renderSprite);
    }
}
