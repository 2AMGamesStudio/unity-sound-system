using System.Collections;
using NUnit.Framework;
using TwoAMGames.SoundSystem.Playback;
using UnityEngine.TestTools;

namespace TwoAMGames.SoundSystem.Tests.Runtime
{
    public sealed class AudioMusicTransitionTests : AudioPlaybackTestFixture
    {
        [UnityTest]
        public IEnumerator Crossfade_UsesTwoOwnedSourcesAndReturnsHandles()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 2);
                AudioManager manager = CreateManager(ManagerConfiguration, "MusicTransitionManager");
                var options = new AudioPlaybackOptions(loop: true);
                yield return null;
                Assert.IsNotNull(GetField<object>(manager, "_musicTransitions"));
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out AudioPlaybackHandle first, options));
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 2f, out AudioPlaybackHandle second, options));
                Assert.IsTrue(first.IsValid);
                Assert.IsTrue(second.IsValid);
                var pool = GetField<AudioSourcePool>(manager, "_sourcePool");
                var slots = GetField<System.Collections.Generic.List<AudioSourcePlayback>>(pool, "_playbacks");
                Assert.AreEqual(2, slots.Count);
                Assert.AreEqual(0f, slots[1].Source.volume);
                var transitions = GetField<AudioMusicTransitionController>(manager, "_musicTransitions");
                double transitionStart = UnityEngine.AudioSettings.dspTime;
                transitions.Tick(transitionStart + 1d);
                Assert.That(slots[1].Source.volume, Is.EqualTo(0.5f).Within(0.02f));
                transitions.Tick(transitionStart + 2d);
                Assert.IsFalse(first.IsValid);
                Assert.AreEqual(1f, slots[1].Source.volume);
                Assert.IsTrue(second.Stop(false));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator ZeroDuration_ReplacesOwnedTrackImmediately()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 2);
                AudioManager manager = CreateManager(ManagerConfiguration, "ImmediateMusicReplacementManager");
                yield return null;
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out AudioPlaybackHandle first, new AudioPlaybackOptions(loop: true)));
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out AudioPlaybackHandle second, new AudioPlaybackOptions(loop: true)));
                Assert.IsFalse(first.IsValid);
                Assert.IsTrue(second.IsValid);
                Assert.IsTrue(second.Stop(false));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator CapacityFailure_PreservesCurrentOwnedTrack()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 1);
                AudioManager manager = CreateManager(ManagerConfiguration, "MusicCapacityManager");
                yield return null;
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out AudioPlaybackHandle current, new AudioPlaybackOptions(loop: true)));
                Assert.IsFalse(manager.TryPlayMusic(Clip, Bus, 1f, out _, new AudioPlaybackOptions(loop: true)));
                Assert.IsTrue(current.IsValid);
                Assert.IsTrue(current.Stop(false));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator ApplicationSuspension_PausesAndResumesTransitionProgress()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 2);
                AudioManager manager = CreateManager(ManagerConfiguration, "SuspendedMusicTransitionManager");
                yield return null;
                var options = new AudioPlaybackOptions(loop: true);
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out _, options));
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 10f, out _, options));
                var controller = GetField<AudioMusicTransitionController>(manager, "_musicTransitions");
                double pauseAt = UnityEngine.AudioSettings.dspTime;
                controller.PauseForApplication(pauseAt);
                controller.Tick(pauseAt + 5d);
                var pool = GetField<AudioSourcePool>(manager, "_sourcePool");
                var slots = GetField<System.Collections.Generic.List<AudioSourcePlayback>>(pool, "_playbacks");
                Assert.AreEqual(0f, slots[1].Source.volume);
                controller.ResumeFromApplication(pauseAt + 5d);
                controller.Tick(pauseAt + 10d);
                Assert.That(slots[1].Source.volume, Is.EqualTo(0.5f).Within(0.02f));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator InterruptedTransition_ContinuesFromIncomingTracksCurrentGain()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 3);
                AudioManager manager = CreateManager(ManagerConfiguration, "InterruptedMusicTransitionManager");
                yield return null;
                var options = new AudioPlaybackOptions(loop: true);
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 0f, out _, options));
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 10f, out _, options));
                var controller = GetField<AudioMusicTransitionController>(manager, "_musicTransitions");
                double start = UnityEngine.AudioSettings.dspTime;
                controller.Tick(start + 4d);
                Assert.IsTrue(manager.TryPlayMusic(Clip, Bus, 10f, out _, options));
                var pool = GetField<AudioSourcePool>(manager, "_sourcePool");
                var slots = GetField<System.Collections.Generic.List<AudioSourcePlayback>>(pool, "_playbacks");
                float incomingStartingGain = 0f;
                int active = 0;
                for (int i = 0; i < slots.Count; i++)
                {
                    if (!slots[i].IsActive) continue;
                    active++;
                    if (slots[i].Source.volume > 0f) incomingStartingGain = slots[i].Source.volume;
                }
                Assert.AreEqual(2, active, "Only the currently fading-out and new tracks remain active.");
                Assert.That(incomingStartingGain, Is.EqualTo(0.4f).Within(0.02f));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }
    }
}
