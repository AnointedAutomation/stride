// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Core;
using Stride.Games;
using Stride.Input;
using Stride.UI.Controls;
using Stride.UI.Panels;
using Xunit;

namespace Stride.UI.Tests.Layering
{
    /// <summary>
    /// Checks that a selection asked for before the element has UI services is kept until the services are there.
    /// </summary>
    public sealed class EditTextSelectionTests : IDisposable
    {
        private readonly InputManager input;
        private readonly UISystem uiSystem;
        private readonly ServiceRegistry services;
        private readonly Canvas root;

        public EditTextSelectionTests()
        {
            input = new InputManager();
            input.Initialize(new GameContextHeadless());

            services = new ServiceRegistry();
            services.AddService(input);
            uiSystem = new UISystem(services);
            uiSystem.Initialize();
            services.AddService(uiSystem);

            root = new Canvas();
        }

        public void Dispose()
        {
            uiSystem.Dispose();
            input.Dispose();
        }

        /// <summary>
        /// Proves that a selection set before the element has services is applied on the first update with services,
        /// and moves the focus to it.
        /// </summary>
        [Fact]
        public void SelectionSetBeforeServices_IsAppliedOnFirstUpdate()
        {
            var edit = new EditText();
            edit.IsSelectionActive = true;

            AttachToPage(edit);
            ((IUIElementUpdate)root).Update(new GameTime());

            Assert.True(edit.IsSelectionActive);
            Assert.Same(edit, uiSystem.FocusedElement);
        }

        /// <summary>
        /// Proves that setting the selection back to false before the services are there cancels the request.
        /// </summary>
        [Fact]
        public void SelectionSetBeforeServices_ThenFalse_IsNotApplied()
        {
            var edit = new EditText();
            edit.IsSelectionActive = true;
            edit.IsSelectionActive = false;

            AttachToPage(edit);
            ((IUIElementUpdate)root).Update(new GameTime());

            Assert.False(edit.IsSelectionActive);
            Assert.Null(uiSystem.FocusedElement);
        }

        /// <summary>
        /// Proves that making the element read only before the services are there cancels the request.
        /// </summary>
        [Fact]
        public void SelectionSetBeforeServices_ThenReadOnly_IsNotApplied()
        {
            var edit = new EditText();
            edit.IsSelectionActive = true;
            edit.IsReadOnly = true;

            AttachToPage(edit);
            ((IUIElementUpdate)root).Update(new GameTime());

            Assert.False(edit.IsSelectionActive);
            Assert.Null(uiSystem.FocusedElement);
        }

        /// <summary>
        /// Proves that disabling the element before the services are there cancels the request.
        /// </summary>
        [Fact]
        public void SelectionSetBeforeServices_ThenDisabled_IsNotApplied()
        {
            var edit = new EditText();
            edit.IsSelectionActive = true;
            edit.IsEnabled = false;

            AttachToPage(edit);
            ((IUIElementUpdate)root).Update(new GameTime());

            Assert.False(edit.IsSelectionActive);
            Assert.Null(uiSystem.FocusedElement);
        }

        /// <summary>
        /// Proves that enabling the element again before the services are there does not bring back a request that disabling it cancelled.
        /// </summary>
        [Fact]
        public void SelectionSetBeforeServices_ThenDisabledAndEnabled_DoesNotComeBack()
        {
            var edit = new EditText();
            edit.IsSelectionActive = true;
            edit.IsEnabled = false;
            edit.IsEnabled = true;

            AttachToPage(edit);
            ((IUIElementUpdate)root).Update(new GameTime());

            Assert.False(edit.IsSelectionActive);
            Assert.Null(uiSystem.FocusedElement);
        }

        /// <summary>
        /// Proves that with services already there the selection is applied at once, without waiting for an update.
        /// </summary>
        [Fact]
        public void SelectionWithServices_AppliesAtOnce()
        {
            var edit = new EditText();
            AttachToPage(edit);

            edit.IsSelectionActive = true;

            Assert.True(edit.IsSelectionActive);
            Assert.Same(edit, uiSystem.FocusedElement);
        }

        private void AttachToPage(EditText edit)
        {
            root.Children.Add(edit);
            root.UIElementServices = new UIElementServices { Services = services };
        }
    }
}
