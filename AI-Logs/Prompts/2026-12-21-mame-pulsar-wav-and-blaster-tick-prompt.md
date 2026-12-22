# Tempest C#: MAME Pulsar Sound and Blaster Lane-Change Tick

**Task:** Focused audio implementation and automated validation.

**Objective:** Replace normal Pulsar audio playback with Neal's MAME recording and add a tick sound for every actual Blaster lane transition.

Preserve the accepted synthesized bonus-life sound and all gameplay behavior.

Do not perform Git closeout, commit, or push.

## Mandatory task-integrity check

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or accessing the repository, locate the unique completion token near the end of this task.

Verify that exactly one complete token beginning with `TEMPEST-` appears on a line by itself.

The token must begin with `TEMPEST-END-` and contain only uppercase ASCII letters, digits, and hyphens.

Automatically appended VS Code context, reminders, attachment metadata, or tagged-file information may follow the token without invalidating it.

This check detects incomplete or truncated user instructions, not appended agent context.

If the check fails, stop before any project action and explain why.

## 1. Accepted project baseline

The Tempest C# project implements Levels 1–99.

All required gameplay functionality is complete.

Recent accepted work includes:

- Corrected Pulsar gameplay timing.
- Configurable bonus lives.
- Starting-level completion life.
- Bonus-life tube-color animation.
- ROM-informed synthesized bonus-life sound.

The bonus-life sound is manually accepted and must remain unchanged.

The recent ROM-informed Pulsar audio experiments improved technical understanding but did not produce a satisfactory final sound.

Neal has decided to use a MAME-recorded sound instead.

This is a deliberate project audio-fidelity decision.

Do not reopen the POKEY investigation.

## 2. New normal Pulsar sound

Use:

`sfx/MAME-Pulse.wav`

This is the authoritative normal Pulsar playback asset.

### Required behavior

1. Play the WAV once at the existing Pulsar audio-start event.
2. Allow the recording to finish naturally.
3. Do not loop it.
4. Do not stretch it.
5. Do not synthesize a replacement.
6. Do not change playback speed.
7. Do not apply the existing modulation diagnostic to normal WAV playback.
8. Do not apply the existing sound-duration diagnostic to normal WAV playback.
9. Preserve one global Pulsar sound event for multiple Pulsars.

### Audio lifecycle

Preserve the existing audio-start event.

Preserve cancellation when:

- The final Pulsar disappears.
- The player dies.
- Level exit begins.
- Game Over occurs.
- The wave or gameplay lifecycle is replaced.

If the destructive phase begins before the recording finishes, preserve the existing mandatory stop behavior.

If the recording finishes before the next phase transition, do not automatically restart it.

One legitimate start event produces one WAV playback.

### Recording characteristics

The earlier MAME recording contained leading/trailing silence and recording pops.

Inspect the actual new file:

`sfx/MAME-Pulse.wav`

Determine whether those artifacts remain.

Do not assume it is identical to the earlier reference file.

Do not modify the WAV automatically.

If the recording contains artifacts that materially affect playback, document them for Neal rather than silently editing the asset.

## 3. Preserve POKEY synthesis for future use

Retain:

- PokeyAudioSynthesis.
- TempestAudioPrograms.
- Existing Pulsar synthesis implementation.
- Existing modulation diagnostic.
- Existing sound-duration diagnostic.
- Existing fallback mechanisms.

Do not delete historical POKEY work.

Normal gameplay must use the MAME WAV.

The development diagnostics may remain available for the experimental synthesis path, but they must not affect normal MAME WAV playback.

Avoid adding unnecessary new command-line options.

Do not redesign the audio architecture.

## 4. Blaster lane-change tick

Use:

`sfx/tick.wav`

Play one tick for every **actual Blaster lane transition**.

### Triggering requirements

Trigger the tick when the Blaster changes from one lane to another because of player-controlled movement.

This includes:

- Keyboard movement.
- Spinner movement.
- Continuous movement.
- Multiple lane transitions during sustained input.
- Normal gameplay.
- Between-level exit.
- Between-level approach.

### Important distinction

The tick must correspond to an actual lane transition.

Do not trigger it merely because an input event occurred.

Examples:

- Input received but Blaster remains in the same lane: no tick.
- Blaster moves one lane: one tick.
- Blaster moves three lanes: three ticks.
- Blaster reaches an open-tube boundary and cannot move farther: no additional tick.
- Blaster wraps around a closed tube from the last lane to the first: one tick.

Use the existing lane-change mechanism as the authority.

Do not infer movement from raw keyboard or spinner events.

### Automatic movement exclusions

Do not play ticks for:

- Initial Blaster placement.
- Automatic lane initialization.
- Reconstruction positioning.
- Automatic movement unrelated to player input.
- Internal lane normalization.
- Loading a recorded state or checkpoint without actual player-controlled movement.

### Recorded gameplay

Preserve deterministic recorded-input playback.

If playback reproduces actual player-controlled lane transitions, the tick should accompany those transitions during visible playback.

Do not change the recorded-input format.

Do not add tick events to gameplay state or recording metadata.

## 5. Tick audio behavior

Use the existing AudioSystem and Raylib playback infrastructure.

### Requirements

- Load `tick.wav` as a normal sound asset.
- Play it once per actual lane transition.
- Keep the sound short and responsive.
- Preserve the recording's natural pitch and character.
- Do not synthesize a replacement.
- Do not alter the WAV.
- Do not delay Blaster movement while playing audio.

### Rapid movement

Continuous spinner movement may produce frequent lane transitions.

Ensure the implementation handles rapid ticks without:

- Unbounded overlapping sound instances.
- Excessive resource allocation.
- Audio queue buildup.
- Gameplay stalls.
- Lost lane transitions.

Prefer bounded sound-voice reuse or another existing lightweight audio mechanism.

Do not suppress legitimate lane-change events merely to simplify audio handling.

If the audio device cannot reproduce every closely spaced tick distinctly, prioritize responsive bounded playback while preserving one logical tick event per actual transition.

## 6. Audio resource management

Ensure both WAV files are available at runtime:

- `sfx/MAME-Pulse.wav`
- `sfx/tick.wav`

Use existing project asset-copy conventions.

Do not introduce new audio frameworks.

Do not add native or non-.NET dependencies.

Preserve:

- Audio initialization.
- Sound loading.
- Resource ownership.
- Pause/resume behavior.
- Sound disposal.
- Application shutdown.

If an asset cannot be loaded, follow existing audio error-handling conventions.

Do not silently substitute the rejected synthesized Pulsar sound.

Report missing or invalid assets clearly.

## 7. Preserve bonus-life sound

The current ROM-informed synthesized bonus-life sound is manually accepted.

Neal reports that it sounds nearly identical to the arcade reference.

Do not modify:

- BonusLifeAudioSynthesis.
- Bonus-life register program.
- Bonus-life sound duration.
- Bonus-life output gain.
- Bonus-life event handling.

Retain existing deterministic PCM regression protection.

The new Pulsar and tick sounds must not affect bonus-life audio.

## 8. Preserve gameplay

Do not modify:

- Blaster movement rules.
- Lane-switch timing.
- Spinner sensitivity.
- Keyboard movement timing.
- Tube geometry.
- Pulsar gameplay oscillator.
- Pulsar damage.
- Enemy behavior.
- Enemy supply.
- Scoring.
- Bonus-life awards.
- Level progression.
- Death/reconstruction.
- Super Zapper.
- Leaderboard.
- Attract-mode behavior.

Audio must respond to existing gameplay state.

It must not control gameplay state.

## 9. Focused automated tests

Add tests for the new audio behavior.

### Pulsar WAV playback

Verify:

1. Normal Pulsar audio selects `MAME-Pulse.wav`.
2. One playback per legitimate start event.
3. No automatic looping.
4. No automatic restart after natural completion.
5. Multiple Pulsars share one global sound.
6. Existing cancellation conditions stop playback.
7. Modulation diagnostic does not alter normal WAV playback.
8. Sound-duration diagnostic does not alter normal WAV playback.
9. Gameplay timing remains unchanged.

### Lane-change tick

Verify:

1. One actual lane transition produces one logical tick.
2. No lane transition produces no tick.
3. Multiple transitions produce the corresponding tick count.
4. Closed-tube wrap produces one tick.
5. Open-tube blocked movement produces no tick.
6. Keyboard movement triggers ticks.
7. Spinner movement triggers ticks.
8. Normal gameplay triggers ticks.
9. Exit movement triggers ticks.
10. Approach movement triggers ticks.
11. Automatic initialization produces no tick.
12. Death/reconstruction positioning produces no tick.
13. Visible recorded-input playback preserves expected tick behavior.

### Audio resources

Verify:

- Both WAV files are included in runtime output.
- Both load successfully through existing audio infrastructure.
- Audio resources are disposed correctly.
- Rapid tick events remain bounded.
- No gameplay timing changes.
- Bonus-life PCM remains unchanged.

Use deterministic tests where practical.

Do not rely solely on audio helper tests.

Include production-path lane-transition coverage.

## 10. Validation execution

Run:

1. Focused Pulsar audio tests.
2. Lane-transition audio tests.
3. Existing audio-event tests.
4. Bonus-life audio regression tests.
5. Pulsar gameplay-timing regression tests.
6. Relevant exit/approach movement tests.
7. Relevant recorded-playback tests.
8. Fresh Release build.
9. `git diff --check`.

Use explicit timeouts.

Do not run the full solution suite without a concrete regression reason.

Do not launch the interactive game.

Do not launch MAME.

Do not perform additional POKEY investigations.

Follow existing Windows-security and stall self-stop instructions.

Never report blocked, canceled, timed-out, or stalled commands as passed.

## 11. Repository protection

Inspect starting Git status.

Preserve unrelated tracked and untracked changes.

Do not reset, clean, stash, delete, or overwrite unrelated files.

Do not stage, commit, or push.

Do not create another worktree.

Do not treat unrelated files merely open in VS Code as task input.

Do not reopen completed enemy-firing pilot work.

### Protected audio assets

Treat these as user-provided assets:

- `sfx/MAME-Pulse.wav`
- `sfx/tick.wav`

Do not modify, rename, delete, normalize, trim, or regenerate them.

Do not inspect unrelated screenshots or video frames.

No image/frame analysis is authorized.

## 12. Documentation and reporting

Save the substantive prompt under:

`AI-Logs/Prompts`

Create one corresponding concise implementation report under:

`AI-Logs/Reports`

Use descriptive date-prefixed paired filenames.

Do not modify historical reports.

The report should include:

### A. Implementation

- Files changed.
- Pulsar WAV integration.
- Tick event integration.
- Runtime asset handling.
- Audio resource management.

### B. Behavior

- Pulsar playback lifecycle.
- Lane-transition triggering.
- Rapid movement behavior.
- Recorded-playback compatibility.
- Bonus-life audio preservation.

### C. Validation

- Exact test groups.
- Passed/failed/skipped counts.
- Release build result.
- Diff integrity.
- Any blocked validation.

### D. Manual acceptance

Mark:

**MANUAL ACCEPTANCE: PENDING**

Provide working launch commands using the repository's actual project path and command-line conventions.

Neal will manually evaluate:

1. MAME Pulsar sound quality.
2. Correct one-shot playback.
3. Multiple-Pulsar behavior.
4. Tick sound during keyboard movement.
5. Tick sound during spinner movement.
6. Tick sound during exit/approach.
7. Rapid movement sound quality.
8. Bonus-life sound unchanged.
9. No gameplay regressions.

Do not claim manual acceptance before Neal confirms it.

## 13. Completion criteria

The candidate is ready for manual acceptance when:

1. Normal Pulsar audio uses `sfx/MAME-Pulse.wav`.
2. The recording plays once per legitimate event.
3. No looping or stretching occurs.
4. Existing cancellation remains correct.
5. Multiple Pulsars share one global sound.
6. The accepted bonus-life sound remains unchanged.
7. Actual Blaster lane transitions trigger ticks.
8. Rapid movement is handled safely.
9. Exit and approach movement produce ticks.
10. Automatic positioning does not produce ticks.
11. Runtime assets are available and correctly disposed.
12. Gameplay and recorded-input behavior remain unchanged.
13. Focused automated validation passes.
14. Release build succeeds.
15. Unrelated worktree contents remain preserved.
16. The implementation report is complete.

Do not perform Git closeout.

Stop after implementation, focused validation, and reporting.

Neal will perform manual listening and gameplay acceptance before authorizing closeout.

TEMPEST-END-MAME-PULSAR-WAV-AND-BLASTER-TICK