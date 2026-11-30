# Changelog

## [1.0.0] - Unreleased

Initial release line for `com.twoamgames.soundsystem`, consolidating the package's current capabilities.

### Added

- Project-owned mixer configuration and bus assets for routing, spatial defaults and per-bus volume controls, including optional saved preferences.
- A bounded `AudioSource` pool with one-shot and looping playback, predictable capacity handling, and 2D or 3D playback at a position or following a `Transform`.
- Playback handles for stop, pause, resume and fades, plus delayed and DSP-clock scheduling.
- Optional pitch and volume variation, project-owned sound cue assets, and owned music playback with bounded two-source crossfades.
- Application suspension and window-focus handling, generation-safe lifetime callbacks, and deterministic cleanup of package-owned sources.
- A **Basic Audio Setup** sample with a playable scene, mixer, bus assets, wired `AudioManager` prefab and manual controls.

### Changed

- Established the `com.twoamgames.soundsystem` package identity and `TwoAMGames.SoundSystem` namespace.
- Changed the default saved preference prefix to `TwoAMGames.SoundSystem`; previous preference values are not migrated.

### Fixed

- Corrected the serialized class identifier in the Basic Audio Setup sample scene so Unity can import its controls.

### Compatibility

- Requires Unity 2023.1 or later and Unity's built-in Audio module.
- Adds no third-party runtime dependencies.
