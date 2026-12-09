// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Audio.Assets;
using Xunit;

namespace Stride.Assets.Tests
{
    public class TestSoundAssetSampleRate
    {
        /// <summary>
        /// Proves that a source rate the Celt encoder accepts is imported unchanged.
        /// </summary>
        [Theory]
        [InlineData(8000)]
        [InlineData(22050)]
        [InlineData(44100)]
        [InlineData(48000)]
        [InlineData(96000)]
        public void GetImportSampleRate_KeepsSupportedRates(int sourceSampleRate)
        {
            Assert.Equal(sourceSampleRate, SoundAsset.GetImportSampleRate(sourceSampleRate));
        }

        /// <summary>
        /// Proves that a source rate above the encoder limit is capped to 96000 Hz instead of failing the asset build.
        /// </summary>
        [Theory]
        [InlineData(96001)]
        [InlineData(176400)]
        [InlineData(192000)]
        [InlineData(384000)]
        public void GetImportSampleRate_CapsHighRates(int sourceSampleRate)
        {
            Assert.Equal(SoundAsset.MaxSampleRate, SoundAsset.GetImportSampleRate(sourceSampleRate));
        }

        /// <summary>
        /// Proves that the published limits are the range of the Celt encoder, 8000 to 96000 Hz.
        /// </summary>
        [Fact]
        public void Limits_MatchCeltRange()
        {
            Assert.Equal(8000, SoundAsset.MinSampleRate);
            Assert.Equal(96000, SoundAsset.MaxSampleRate);
        }
    }
}
