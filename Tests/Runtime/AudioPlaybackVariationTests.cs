using System.Collections;
using NUnit.Framework;
using System.Reflection;
using System.Text.RegularExpressions;
using TwoAMGames.SoundSystem.Configuration;
using TwoAMGames.SoundSystem.Playback;
using UnityEngine.TestTools;

namespace TwoAMGames.SoundSystem.Tests.Runtime
{
    public sealed class AudioPlaybackVariationTests : AudioPlaybackTestFixture
    {
        [Test]
        public void RangeValidation_RejectsNonFiniteUnorderedAndOutOfBoundsValues()
        {
            InitializeAudioTestContext();
            try
            {
                Assert.IsFalse(new AudioPlaybackOptions(new AudioValueRange(0.2f, 3.1f), null)
                    .TryResolve(Bus, false, out _, out _));
                Assert.IsFalse(new AudioPlaybackOptions(new AudioValueRange(2f, 1f), null)
                    .TryResolve(Bus, false, out _, out _));
                Assert.IsFalse(new AudioPlaybackOptions(null, new AudioValueRange(-0.1f, 0.5f))
                    .TryResolve(Bus, false, out _, out _));
                Assert.IsFalse(new AudioPlaybackOptions(new AudioValueRange(float.NaN, 1f), null)
                    .TryResolve(Bus, false, out _, out _));
            }
            finally { CleanupAudioTestContext(); }
        }

        [Test]
        public void EqualRanges_ResolveToTheirFixedValues()
        {
            InitializeAudioTestContext();
            try
            {
                var options = new AudioPlaybackOptions(new AudioValueRange(1.25f, 1.25f), new AudioValueRange(0.4f, 0.4f));
                Assert.IsTrue(options.TryResolve(Bus, false, out AudioPlaybackSettings settings, out _));
                Assert.AreEqual(1.25f, settings.Pitch);
                Assert.AreEqual(0.4f, settings.Volume);
            }
            finally { CleanupAudioTestContext(); }
        }

        [Test]
        public void ValidRanges_ResolveInsideInclusiveBounds()
        {
            InitializeAudioTestContext();
            try
            {
                var options = new AudioPlaybackOptions(new AudioValueRange(0.5f, 1.5f), new AudioValueRange(0.2f, 0.8f));
                for (int i = 0; i < 100; i++)
                {
                    Assert.IsTrue(options.TryResolve(Bus, false, out AudioPlaybackSettings settings, out _));
                    Assert.That(settings.Pitch, Is.InRange(0.5f, 1.5f));
                    Assert.That(settings.Volume, Is.InRange(0.2f, 0.8f));
                }
            }
            finally { CleanupAudioTestContext(); }
        }

        [Test]
        public void Variation_DoesNotConsumeUnityGlobalRandomSequence()
        {
            InitializeAudioTestContext();
            try
            {
                UnityEngine.Random.InitState(4312);
                float expected = UnityEngine.Random.value;
                UnityEngine.Random.InitState(4312);
                var options = new AudioPlaybackOptions(new AudioValueRange(0.8f, 1.2f), new AudioValueRange(0.5f, 0.9f));
                Assert.IsTrue(options.TryResolve(Bus, false, out _, out _));
                Assert.AreEqual(expected, UnityEngine.Random.value);
            }
            finally { CleanupAudioTestContext(); }
        }

        [Test]
        public void InvalidVariation_IsRejectedBeforeReplacingActivePlayback()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 1);
                AudioManager manager = CreateManager(ManagerConfiguration, "InvalidVariationManager");
                Assert.IsTrue(manager.TryPlay(Clip, Bus, out AudioPlaybackHandle current, new AudioPlaybackOptions(loop: true)));
                LogAssert.Expect(UnityEngine.LogType.Warning,
                    "AudioManager rejected playback options. Playback pitch range must be finite, ordered, and between 0.1 and 3.");
                Assert.IsFalse(manager.TryPlay(Clip, Bus, out _, new AudioPlaybackOptions(new AudioValueRange(4f, 5f), null, loop: true)));
                Assert.IsTrue(current.IsValid);
                Assert.IsTrue(current.Stop(false));
            }
            finally { CleanupAudioTestContext(); }
        }

        [Test]
        public void EachNonFixedRange_ConsumesOnePackageRandomSample()
        {
            InitializeAudioTestContext();
            try
            {
                FieldInfo stateField = typeof(AudioRandom).GetField("_state", BindingFlags.Static | BindingFlags.NonPublic);
                Assert.IsNotNull(stateField);
                const uint seed = 0x13579BDFu;
                stateField.SetValue(null, seed);
                var options = new AudioPlaybackOptions(new AudioValueRange(0.9f, 1.1f), new AudioValueRange(0.4f, 0.8f));
                Assert.IsTrue(options.TryResolve(Bus, false, out _, out _));
                uint actual = (uint)stateField.GetValue(null);
                uint expected = NextXorShift(NextXorShift(seed));
                Assert.AreEqual(expected, actual);
            }
            finally { CleanupAudioTestContext(); }
        }

        [UnityTest]
        public IEnumerator PoolRejection_DoesNotSampleVariationRanges()
        {
            InitializeAudioTestContext();
            try
            {
                ManagerConfiguration = CreateConfiguration(false);
                SetField(ManagerConfiguration, "_initialPoolSize", 1);
                SetField(ManagerConfiguration, "_maximumPoolSize", 1);
                AudioManager manager = CreateManager(ManagerConfiguration, "RejectedVariationManager");
                yield return null;
                Assert.IsTrue(manager.TryPlay(Clip, Bus, out AudioPlaybackHandle current, new AudioPlaybackOptions(loop: true)));
                FieldInfo stateField = typeof(AudioRandom).GetField("_state", BindingFlags.Static | BindingFlags.NonPublic);
                const uint seed = 0x2468ACE1u;
                stateField.SetValue(null, seed);
                LogAssert.Expect(UnityEngine.LogType.Warning, new Regex("AudioSource pool reached its limit"));
                var options = new AudioPlaybackOptions(new AudioValueRange(0.9f, 1.1f), new AudioValueRange(0.4f, 0.8f), loop: false);
                Assert.IsFalse(manager.TryPlay(Clip, Bus, out _, options));
                Assert.AreEqual(seed, (uint)stateField.GetValue(null));
                Assert.IsTrue(current.IsValid);
                Assert.IsTrue(current.Stop(false));
            }
            finally { CleanupAudioTestContext(); }
            yield return null;
        }

        private static uint NextXorShift(uint value)
        {
            value ^= value << 13;
            value ^= value >> 17;
            value ^= value << 5;
            return value == 0u ? 0xA341316Cu : value;
        }
    }
}
