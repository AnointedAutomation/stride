// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System;
using System.Threading;
using Stride.Audio.Tests.Engine;
using Stride.Engine;
using Xunit;

namespace Stride.Audio.Tests
{
    /// <summary>
    /// Tests of <see cref="SoundInstance.Position"/> while an instance is restarted.
    /// </summary>
    public class TestSoundInstancePosition
    {
        /// <summary>
        /// Proves that the position of a restarted sound stays between zero and the length of the sound without
        /// throwing, both for a short sound kept in memory and for a sound streamed from disk, whose voice starts
        /// counting its samples again when its buffers are flushed.
        /// </summary>
        [SkippableFact]
        public void PositionStaysWithinTheSoundWhenPlayIsRestarted()
        {
            Skip.IfNot(OperatingSystem.IsWindows(), "The playback position is read from XAudio2, which only runs on Windows.");
            TestUtilities.CreateAndRunGame(RunTest, TestUtilities.ExitGame);
        }

        private static void RunTest(Game game)
        {
            AssertPositionWhenRestarted(game, "EffectBip");
            AssertPositionWhenRestarted(game, "MusicFishLampMp3");
        }

        private static void AssertPositionWhenRestarted(Game game, string asset)
        {
            var sound = game.Content.Load<Sound>(asset);
            var instance = sound.CreateInstance(game.Audio.AudioEngine.DefaultListener);
            instance.IsLooping = true;
            try
            {
                for (var restart = 0; restart < 3; restart++)
                {
                    instance.Play();
                    // Read right away: the voice counted no sample yet when its first buffer starts.
                    for (var read = 0; read < 20; read++)
                    {
                        Assert.InRange(instance.Position, TimeSpan.Zero, sound.TotalLength);
                        Thread.Sleep(10);
                    }
                    instance.Stop();
                }
            }
            finally
            {
                instance.Dispose();
            }
        }
    }
}
