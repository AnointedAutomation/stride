// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Linq;
using Xunit;

namespace Stride.Engine.Tests
{
    /// <summary>
    /// Tests for the results documented on <see cref="Entity.Get{T}()"/> and <see cref="Entity.GetAll{T}()"/>.
    /// </summary>
    public class TestEntityGetAll
    {
        /// <summary>
        /// A component that an entity can hold several times, unlike <see cref="ModelComponent"/>.
        /// </summary>
        [AllowMultipleComponents]
        public sealed class MultipleTestComponent : EntityComponent
        {
        }

        /// <summary>
        /// Proves that <see cref="Entity.GetAll{T}()"/> returns an empty sequence, not null, when no component matches.
        /// </summary>
        [Fact]
        public void GetAll_NoMatch_ReturnsEmptyNotNull()
        {
            var components = new Entity().GetAll<ModelComponent>();

            Assert.NotNull(components);
            Assert.Empty(components);
        }

        /// <summary>
        /// Proves that <see cref="Entity.GetAll{T}()"/> returns every matching component, in the order they were added.
        /// </summary>
        [Fact]
        public void GetAll_ReturnsMatchesInOrder()
        {
            var first = new MultipleTestComponent();
            var second = new MultipleTestComponent();
            var entity = new Entity();
            entity.Add(first);
            entity.Add(second);

            var components = entity.GetAll<MultipleTestComponent>().ToArray();

            Assert.Equal(2, components.Length);
            Assert.Same(first, components[0]);
            Assert.Same(second, components[1]);
        }

        /// <summary>
        /// Proves that <see cref="Entity.Get{T}()"/> returns null, not an empty value, when no component matches.
        /// </summary>
        [Fact]
        public void Get_NoMatch_ReturnsNull()
        {
            Assert.Null(new Entity().Get<ModelComponent>());
        }
    }
}
