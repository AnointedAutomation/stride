// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Linq;
using Stride.Assets.Models;
using Stride.Core.IO;
using Xunit;

namespace Stride.Assets.Tests
{
    public class ThreeDAssetImporterTests
    {
        /// <summary>
        /// Proves that .blend is no longer advertised as a supported extension, since the bundled Assimp cannot read
        /// files from Blender 2.8 or newer.
        /// </summary>
        [Fact]
        public void FileExtensions_DoesNotContainBlend()
        {
            var extensions = ThreeDAssetImporter.FileExtensions.Split(';', StringSplitOptions.RemoveEmptyEntries);

            Assert.DoesNotContain(".blend", extensions);
        }

        /// <summary>
        /// Proves that importing a .blend file fails at once with a not-supported error that names the formats to
        /// export from Blender instead, rather than an error from the native importer.
        /// </summary>
        [Fact]
        public void Import_BlendFile_ThrowsNotSupportedWithClearMessage()
        {
            var importer = new ThreeDAssetImporter();
            var importParameters = importer.GetDefaultParameters(isForReImport: false);

            var exception = Assert.Throws<NotSupportedException>(() => importer.Import(new UFile("/opt/models/modern.blend"), importParameters).ToList());

            Assert.Contains(".fbx", exception.Message);
            Assert.Contains(".gltf", exception.Message);
        }
    }
}
