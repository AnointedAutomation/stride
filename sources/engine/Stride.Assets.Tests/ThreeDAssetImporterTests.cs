// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using Stride.Assets.Models;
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
        /// Proves that a .blend file is rejected with the not-supported message, whatever the case of its extension,
        /// so the editor shows the user why the import cannot work instead of an error from the native importer.
        /// </summary>
        [Fact]
        public void IsSupportingFile_Blend_ThrowsNotSupported()
        {
            var importer = new ThreeDAssetImporter();

            foreach (var filePath in new[] { "model.blend", "MODEL.BLEND" })
            {
                var exception = Assert.Throws<NotSupportedException>(() => importer.IsSupportingFile(filePath));

                Assert.Equal(ThreeDAssetImporter.BlendNotSupportedMessage, exception.Message);
            }
        }

        /// <summary>
        /// Proves that the importer still claims the formats that can be imported, so rejecting .blend does not stop
        /// the normal model import path.
        /// </summary>
        [Fact]
        public void IsSupportingFile_Fbx_True()
        {
            var importer = new ThreeDAssetImporter();

            Assert.True(importer.IsSupportingFile("model.fbx"));
        }
    }
}
