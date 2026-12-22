# MAME Pulsar WAV and Blaster Lane-Change Tick Final Closeout Report

## Executive Summary

**CLOSEOUT: COMPLETE**

The accepted MAME Pulsar playback and Blaster lane-transition tick milestone
was selectively committed and pushed. Neal's manual acceptance is recorded in
the durable behavior documents. No interactive game or MAME launch occurred
during closeout.

Implementation commit:

```text
a339aea1b9c7a6858d10a7ba11c3455b19f59ecc
Complete MAME Pulsar audio and Blaster lane ticks
```

## Accepted Behavior

- Normal Pulsar playback uses the protected `sfx/MAME-Pulse.wav`.
- Multiple Pulsars share one global sound.
- Playback is one-shot, natural-rate, non-looping, and not synthesized or
  stretched for normal playback.
- Existing cancellation remains for destructive-phase entry, final-Pulsar
  disappearance, death, exit, wave replacement, and Game Over.
- MP3-compressed data inside the RIFF/WAVE container is decoded through the
  retained Raylib audio infrastructure.
- Actual player-controlled Blaster lane transitions emit one `PlayerMove` tick
  each, including exit, approach, closed wrap, continuous movement, and visible
  recorded playback.
- Automatic placement and reconstruction remain silent.
- Rapid ticks use the bounded four-voice pool.
- The accepted ROM-informed synthesized bonus-life sound remains preserved.
- POKEY Pulsar synthesis and the modulation/sound-duration diagnostics remain
  available only as retained development functionality.

**NEAL MANUAL ACCEPTANCE — PASS (2026-12-21):** Neal confirmed correct MAME
Pulsar playback, working lane-change ticks, expected gameplay, no new bugs, and
no regressions.

## Current Authoritative Asset

The required named file is:

```text
sfx/MAME-Pulse.wav
```

Its closeout SHA-256 is:

```text
6E6C46727959C953C2E96955F26CCEFAA2AC7D4132FCBB288EFD3A3F74B46A17
```

The preserved asset decodes as 44.1 kHz stereo PCM16 with 9,979 decoded
frames. The unrelated `MAME-Pulse - Copy.wav` duplicate was ignored, left
untracked, and not staged or committed.

## Dependencies and Durable Documentation

The committed dependency set includes the necessary audio loader, event
lifecycle, audio output system, POKEY synthesis infrastructure, ROM-informed
audio programs, bonus-life synthesis, player movement integration, diagnostics,
startup integration, runtime asset handling, and focused regression tests.

`TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` now document the
accepted production WAV behavior, MP3-in-WAV loading, lane-transition ticks,
automatic-positioning exclusions, bonus-life preservation, retained
development-only diagnostics, completed validation, and Neal's manual
acceptance.

The audio-specific investigation, implementation, diagnostic, and MAME/tick
prompt/report records were preserved with the closeout prompt.

## Validation

Reused implementation validation:

- focused audio/movement tests: 66 passed;
- broader affected regression run: 322 passed, 0 failed, 0 skipped;
- the 66 focused tests are included in the 322;
- fresh non-incremental Release build: PASS, 0 warnings, 0 errors;
- prior worktree `git diff --check`: PASS.

Final staged-candidate validation used an export of the actual Git index:

```text
dotnet test tests\Tempest.Game.Tests\Tempest.Game.Tests.csproj
  --configuration Debug
  --filter "FullyQualifiedName~AudioEventTests|FullyQualifiedName~AudioAssetLoaderTests|FullyQualifiedName~ExitLaneControlTests|FullyQualifiedName~VisiblePlaybackControllerTests"
  --blame-hang-timeout 3m
```

Result: **PASS — 66 passed, 0 failed, 0 skipped**.

Both final `git diff --cached --check` and `git diff --check` passed.

## Selective Staging and Git Closeout

The implementation commit contains 39 files. Mixed source and documentation
files were hunk-staged:

- audio lifecycle, lane ticks, diagnostics, and accepted audio documentation
  were included;
- enemy-firing defaults, telemetry enrichment, playback-cadence edits,
  headless-player work, and unrelated documentation remained unstaged;
- `CorrectedLevel7FiringTimingPilotTests.cs` remained untracked and untouched;
- the duplicate MAME asset remained untracked and untouched.

Exact main push:

```text
git push origin master
```

Result:

```text
1ed4bee..a339aea  master -> master
exit 0
```

Post-push verification matched:

```text
local HEAD:       a339aea1b9c7a6858d10a7ba11c3455b19f59ecc
origin/master:    a339aea1b9c7a6858d10a7ba11c3455b19f59ecc
branch:           master
upstream:         origin/master
status:           master...origin/master
index:            clean
```

This report is added by a documentation-only follow-up commit and push.

## Remaining Worktree State

Pre-existing unrelated tracked firing, telemetry, recording, README, `.gitignore`,
headless-player, and documentation changes remain preserved and unstaged.
Existing unrelated untracked AI logs, diagnostic artifacts, the duplicate MAME
asset, firing-pilot test work, and test-result material also remain unmodified.

## Deferred Work

Pulsar POKEY fidelity experimentation remains deferred. Existing managed POKEY
code and diagnostics are preserved for later development and do not interfere
with normal MAME WAV playback.
