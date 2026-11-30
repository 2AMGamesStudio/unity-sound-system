using NUnit.Framework;
using TwoAMGames.SoundSystem.Configuration;
using TwoAMGames.SoundSystem.Playback;

namespace TwoAMGames.SoundSystem.Tests.Runtime
{
    public sealed class AudioSoundCueTests : AudioPlaybackTestFixture
    {
        [Test]
        public void Cue_ChoosesNonNullClipsAndEmptyCueHasNoSelection()
        {
            InitializeAudioTestContext();
            AudioSoundCue cue = TrackForCleanup(UnityEngine.ScriptableObject.CreateInstance<AudioSoundCue>());
            try
            {
                SetField(cue, "_clips", new[] { null, Clip });
                Assert.AreEqual(1, cue.ValidClipCount);
                Assert.AreSame(Clip, cue.SelectClip());
                ManagerConfiguration = CreateConfiguration(false);
                AudioManager manager = CreateManager(ManagerConfiguration, "SoundCueManager");
                var options = new AudioPlaybackOptions(new AudioValueRange(1.3f, 1.3f), new AudioValueRange(0.4f, 0.4f));
                Assert.IsTrue(manager.TryPlay(cue, Bus, out AudioPlaybackHandle handle, options));
                var pool = GetField<AudioSourcePool>(manager, "_sourcePool");
                var slots = GetField<System.Collections.Generic.List<AudioSourcePlayback>>(pool, "_playbacks");
                Assert.AreSame(Clip, slots[0].Source.clip);
                Assert.AreEqual(0.4f, slots[0].Source.volume);
                Assert.AreEqual(1.3f, slots[0].Source.pitch);
                Assert.IsTrue(handle.Stop(false));
                SetField(cue, "_clips", new UnityEngine.AudioClip[0]);
                Assert.AreEqual(0, cue.ValidClipCount);
                Assert.IsNull(cue.SelectClip());
            }
            finally { CleanupAudioTestContext(); }
        }
    }
}
