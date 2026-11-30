using TwoAMGames.SoundSystem.Configuration;
using UnityEngine;

namespace TwoAMGames.SoundSystem.Playback
{
    /// <summary>Owns at most two music tracks and crossfades only playbacks started through its API.</summary>
    internal sealed class AudioMusicTransitionController
    {
        private readonly AudioManager _manager;
        private readonly AudioSourcePool _pool;
        private AudioPlaybackHandle _current;
        private AudioPlaybackHandle _outgoing;
        private double _startTime;
        private float _duration;
        private float _currentGain = 1f;
        private float _outgoingGain = 1f;
        private bool _applicationPaused;
        private double _applicationPauseTime;

        public bool IsTransitioning => _outgoing.IsValid && _current.IsValid && _duration > 0f;

        public AudioMusicTransitionController(AudioManager manager, AudioSourcePool pool)
        {
            _manager = manager;
            _pool = pool;
        }

        public bool CanAdmit(float duration)
        {
            if (_outgoing.IsValid || (duration <= 0f && _current.IsValid)) return true;
            return _pool.CanAdmitExclusive();
        }

        public bool TryPlay(AudioClip clip, AudioBusDefinition bus, AudioPlaybackSettings settings, float duration, out AudioPlaybackHandle handle)
        {
            handle = default;
            if (_outgoing.IsValid)
            {
                _outgoing.Stop(false);
                _outgoing = default;
            }

            if (duration <= 0f && _current.IsValid)
            {
                _current.Stop(false);
                _current = default;
                _currentGain = 1f;
            }

            if (!_current.IsValid)
            {
                if (!Admit(clip, bus, settings, out handle)) return false;
                _current = handle;
                _currentGain = 1f;
                return true;
            }

            float interruptedGain = _currentGain;
            AudioPlaybackSettings incomingSettings = new AudioPlaybackSettings(
                settings.Loop, settings.Volume, settings.Pitch, settings.MinDistance, settings.MaxDistance, settings.RolloffMode);
            if (!Admit(clip, bus, incomingSettings, out handle))
            {
                _manager.SetPlaybackTransitionGain(_current, 1f);
                _currentGain = 1f;
                return false;
            }
            _manager.SetPlaybackTransitionGain(handle, 0f);
            _outgoing = _current;
            _outgoingGain = interruptedGain;
            _current = handle;
            _currentGain = 0f;
            _startTime = AudioSettings.dspTime;
            _duration = duration;
            _manager.RequestPlaybackPump();
            return true;
        }

        public void Tick(double now)
        {
            if (_applicationPaused || !IsTransitioning) return;
            float t = Mathf.Clamp01((float)((now - _startTime) / _duration));
            _currentGain = t;
            _manager.SetPlaybackTransitionGain(_outgoing, _outgoingGain * (1f - t));
            _manager.SetPlaybackTransitionGain(_current, t);
            if (t >= 1f)
            {
                _outgoing.Stop(false);
                _outgoing = default;
                _duration = 0f;
                _outgoingGain = 1f;
            }
        }

        public void PauseForApplication(double now)
        {
            if (_applicationPaused) return;
            _applicationPaused = true;
            _applicationPauseTime = now;
        }

        public void ResumeFromApplication(double now)
        {
            if (!_applicationPaused) return;
            _startTime += System.Math.Max(0d, now - _applicationPauseTime);
            _applicationPaused = false;
            _applicationPauseTime = 0d;
            if (IsTransitioning) _manager.RequestPlaybackPump();
        }

        public void StopAll()
        {
            if (_outgoing.IsValid) _outgoing.Stop(false);
            if (_current.IsValid) _current.Stop(false);
            _outgoing = default;
            _current = default;
            _duration = 0f;
            _currentGain = 1f;
            _outgoingGain = 1f;
            _applicationPaused = false;
            _applicationPauseTime = 0d;
        }

        private bool Admit(AudioClip clip, AudioBusDefinition bus, AudioPlaybackSettings settings, out AudioPlaybackHandle handle)
        {
            if (_pool.PlayExclusive(clip, bus, settings, out AudioSourcePlayback playback))
            {
                handle = new AudioPlaybackHandle(_manager, playback.SlotIndex, playback.Generation);
                return true;
            }
            handle = default;
            return false;
        }
    }
}
