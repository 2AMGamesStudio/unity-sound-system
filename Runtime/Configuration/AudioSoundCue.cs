using UnityEngine;

namespace TwoAMGames.SoundSystem.Configuration
{
    /// <summary>A lightweight project-owned set of direct clips from which one sound is selected per request.</summary>
    [CreateAssetMenu(menuName = "2AM Games/Sound System/Sound Cue", fileName = "AudioSoundCue")]
    public sealed class AudioSoundCue : ScriptableObject
    {
        [SerializeField, Tooltip("Direct AudioClip variants. One non-null clip is selected uniformly for each playback request.")]
        private AudioClip[] _clips = System.Array.Empty<AudioClip>();

        /// <summary>Number of non-null clips available for selection.</summary>
        public int ValidClipCount
        {
            get
            {
                int count = 0;
                if (_clips == null) return 0;
                for (int i = 0; i < _clips.Length; i++) if (_clips[i] != null) count++;
                return count;
            }
        }

        internal AudioClip SelectClip()
        {
            int count = ValidClipCount;
            if (count == 0) return null;
            int selection = AudioRandom.Next(count);
            for (int i = 0; i < _clips.Length; i++)
            {
                if (_clips[i] == null) continue;
                if (selection-- == 0) return _clips[i];
            }
            return null;
        }
    }
}
