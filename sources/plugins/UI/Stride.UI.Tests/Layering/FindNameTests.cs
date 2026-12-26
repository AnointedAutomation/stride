// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using Xunit;

using Stride.UI.Controls;
using Stride.UI.Panels;

namespace Stride.UI.Tests.Layering
{
    /// <summary>
    /// Tests for <see cref="UIElement.FindName"/> search order.
    /// </summary>
    public class FindNameTests
    {
        [Fact]
        public void FindName_ReturnsSelf_WhenSelfAndChildShareName()
        {
            var grid = new Grid { Name = "A" };
            var button = new Button { Name = "A" };
            grid.Children.Add(button);

            Assert.Same(grid, grid.FindName("A"));
        }

        [Fact]
        public void FindName_ReturnsChild_WhenOnlyChildMatches()
        {
            var grid = new Grid { Name = "G" };
            var button = new Button { Name = "B" };
            grid.Children.Add(button);

            Assert.Same(button, grid.FindName("B"));
        }

        [Fact]
        public void FindName_ReturnsFirstChildInOrder_WhenTwoChildrenMatch()
        {
            var grid = new Grid { Name = "G" };
            var button1 = new Button { Name = "B" };
            var button2 = new Button { Name = "B" };
            grid.Children.Add(button1);
            grid.Children.Add(button2);

            Assert.Same(button1, grid.FindName("B"));
        }

        [Fact]
        public void FindName_ReturnsNull_WhenNoMatch()
        {
            var grid = new Grid { Name = "G" };

            Assert.Null(grid.FindName("Z"));
        }
    }
}
