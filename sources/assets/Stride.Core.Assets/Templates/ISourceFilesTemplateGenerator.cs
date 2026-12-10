// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

namespace Stride.Core.Assets.Templates;

/// <summary>
/// A template generator that asks the user for the source files of its asset, so that an editor can let it ask before it creates
/// the assets (the files of a file import are copied into the resource folders of the package first).
/// </summary>
public interface ISourceFilesTemplateGenerator
{
    /// <summary>
    /// Asks the user for the source files of the template and adds them to <paramref name="parameters"/>.
    /// </summary>
    /// <returns><c>true</c> when the user picked files; <c>false</c> when they cancelled the picker.</returns>
    Task<bool> PickSourceFilesAsync(AssetTemplateGeneratorParameters parameters);
}
