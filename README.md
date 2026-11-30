# Sound System

<p align="center"><img src="Documentation~/images/SoundSystemOverview.webp" alt="2AM Games Sound System overview" width="800"></p>

Published by **2AM Games**.

A reusable Unity audio runtime for mixer-routed playback, bounded source pooling, per-playback controls, spatial audio, and bus volume settings.

## Features

- **Mixer bus routing** — Route sounds through project-defined audio buses and their `AudioMixer` groups, giving each category its own mixer processing and volume control.
- **2D and spatial playback** — Play sounds in 2D, at a fixed 3D position, or following a `Transform`, so audio can match both interface events and objects in the world.
- **Per-playback settings** — Set looping, volume, and pitch for each request, and override 3D distance and rolloff settings when needed for spatial sounds.
- **Playback handles** — Inspect the state of an individual playback and pause, resume, or stop it without affecting other sounds.
- **Group playback controls** — Pause, resume, or stop matching sounds by bus or clip, making it easy to manage a category or repeated sound together.
- **Scheduling and fades** — Delay playback and use configurable fades when pausing, resuming, or stopping, for timed starts and smoother transitions.
- **Sound variation** — Randomize pitch and volume within defined ranges, or use a sound cue to select a non-null clip variant, adding variety to repeated sounds.
- **Music crossfades** — Transition between tracks started through the music API; if a second pool source is unavailable, the current track continues playing.
- **Bounded source pool** — Reuse `AudioSource` slots up to a configured limit; at capacity, replace an eligible oldest playback on the same bus and loop category or reject the request, keeping resource use predictable.
- **Bus volume and preferences** — Adjust exposed mixer bus volumes as percentages or decibels and optionally save them locally, allowing player settings to persist between sessions.
- **Application suspension** — Optionally pause package-owned playback when the application is suspended and resume only sounds paused by that mechanism, preserving caller-paused sounds.

## Install

The package manifest is at version `1.0.0`. Its initial GitHub release has not been published yet; stable installation instructions will be added after a verified release is available.

To test unreleased source in a Unity project, add `com.twoamgames.soundsystem` to that project's `Packages/manifest.json` as a local `file:` dependency pointing to this repository root. The path is relative to `Packages/manifest.json`; choose it to match your checkout layout. No particular parent directory name or shared workspace layout is required.

## Get started

Create an `AudioMixer`, add its mixer groups as `AudioBusDefinition` assets, register those assets in an `AudioSystemConfiguration`, then assign that configuration to an `AudioManager` component on a root GameObject.

```csharp
using TwoAMGames.SoundSystem;
using TwoAMGames.SoundSystem.Configuration;
using UnityEngine;

public sealed class AudioCue : MonoBehaviour
{
    [SerializeField] private AudioClip _clip;
    [SerializeField] private AudioBusDefinition _bus;

    public void Play()
    {
        AudioManager.Instance?.TryPlay(_clip, _bus, out _);
    }
}
```

This example requests 2D playback. The full manual explains configuration, playback handles, delays and fades, volume persistence, pool limits, suspension, and 3D options.

## Sample

Import **Basic Audio Setup** from the package's **Samples** tab in Package Manager. For a new scene, drag its wired `Prefabs/AudioManager.prefab` into that scene, then pass a clip and bus to `TryPlay`. The sample scene also demonstrates volume controls, playback handles, pool behavior, and 3D sounds.

The sample uses generated tones and example `Music`/`SFX` buses. Your project supplies its own mixer, buses, clips, scene, and UI.

## Documentation

- [User manual](Documentation~/index.md): setup, API behavior, examples, limits, and troubleshooting.
- [Performance guide](Documentation~/performance.md): measured costs, pool sizing, and measurement limits.
- [Maintainer guide](Documentation~/maintenance.md): code ownership, lifecycle invariants, and safe changes.
- [Changelog](CHANGELOG.md)

## Compatibility and license

Requires Unity 2023.1 or later and Unity's built-in Audio module. The runtime package does not add a third-party dependency.

MIT licensed. See [LICENSE.md](LICENSE.md).

If Sound System helps your project, mentioning it in your credits is appreciated, but entirely optional.

## Repository governance

The package repository protects `main` with owner-reviewed pull requests. Changes require one approval, code-owner review and resolved review conversations; new pushes dismiss stale approvals, and squash is the allowed merge method. Creation, updates, deletion and force pushes on repository branches are restricted by a separate ruleset; the configured owner has bypass access. See `.github/CODEOWNERS` and the repository rulesets for the authoritative configuration. External contributors should work in forks.
