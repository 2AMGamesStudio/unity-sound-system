using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TwoAMGames.SoundSystem.Tests.Editor
{
    public sealed class AudioStarterSetupTests
    {
        [Test]
        public void BasicAudioSample_ContainsRootManagerPrefabWiredToItsConfiguration()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string prefabPath = Path.Combine(projectRoot, "Packages/com.twoamgames.soundsystem/Samples~/BasicAudioSetup/Prefabs/AudioManager.prefab");
            string configurationMetaPath = Path.Combine(projectRoot, "Packages/com.twoamgames.soundsystem/Samples~/BasicAudioSetup/Audio/AudioSystemConfiguration.asset.meta");
            string manifestPath = Path.Combine(projectRoot, "Packages/com.twoamgames.soundsystem/package.json");
            Assert.IsTrue(File.Exists(prefabPath), "The sample should ship a manager prefab users can place directly.");
            Assert.IsTrue(File.Exists(Path.Combine(projectRoot, "Packages/com.twoamgames.soundsystem/Samples~/BasicAudioSetup/Audio/AudioSystemConfiguration.asset")));
            string prefab = File.ReadAllText(prefabPath);
            string manifest = File.ReadAllText(manifestPath);
            string configGuid = File.ReadAllText(configurationMetaPath).Split('\n')[1].Replace("guid:", string.Empty).Trim();
            StringAssert.Contains("m_Name: AudioManager", prefab);
            StringAssert.Contains("_configuration:", prefab);
            StringAssert.Contains(configGuid, prefab);
            StringAssert.Contains("_persistAcrossScenes: 1", prefab);
            StringAssert.Contains("Basic Audio Setup", manifest);
            StringAssert.Contains("Samples~/BasicAudioSetup", manifest);
        }

    }
}
