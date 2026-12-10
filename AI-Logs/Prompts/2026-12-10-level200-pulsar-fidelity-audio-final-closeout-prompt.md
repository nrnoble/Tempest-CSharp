# Pulsar Fidelity / Level 200 Audio Architecture Final Closeout, Commit, and Push

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one complete standalone completion token beginning with `TEMPEST-END-` appears on a line by itself in this user-provided task and satisfies the current `.github/copilot-instructions.md`.

The purpose of this check is to detect incomplete/truncated user tasks, not appended agent/system context.

If exactly one valid complete token cannot be established, STOP before project or repository action and explain why.

Read and follow the current local `.github/copilot-instructions.md` and all current durable project instructions before doing anything else.

# Task class

**FINAL CLOSEOUT / MANUAL ACCEPTANCE RECORD / VALIDATION / COMMIT / PUSH.**

The current accumulated Pulsar fidelity milestone has passed Neal's manual testing.

Close out the current known-good worktree state carefully.

Do not redesign or retune Pulsars.

Do not reopen completed investigations.

Do not perform new MAME/ROM research.

Do not change accepted gameplay simply because another implementation might be cleaner.

# Neal's final manual result

Neal manually play-tested the current integrated candidate and reports:

**PASS.**

The integrated Pulsar audio preparation works in real gameplay.

The current Level 200 Pulsar behavior is accepted as the working diagnostic/calibration foundation.

Record this manual acceptance accurately.

# Accepted Level 200 timing calibration

Current manually accepted working calibration:

- total Pulsar cycle: **2000 ms nominal**
- fixed-step total cycle: **120 updates**
- destructive/unsafe interval: **approximately 266.667 ms**
- fixed-step destructive interval: **16 updates**
- safe interval: **104 updates / approximately 1733.333 ms**
- default Pulsar audio rate: **1.0**

Classification:

**MANUALLY ACCEPTED WORKING CALIBRATION / PROJECT TRANSLATION.**

Do not call 2000 ms arcade-exact.

Neal may fine-tune this later after additional MAME comparison.

# Accepted Pulsar rendering/presentation foundation

Preserve and document the already accepted Level 200 behavior:

- Pulsar rendering uses one complete deformation cycle per global Pulsar cycle;
- one full deformation peak occurs per cycle;
- full peak begins with the destructive pulse;
- full peak remains throughout the complete destructive interval;
- Pulsar spatial movement continues during peak hold;
- safe Pulsar glyph uses the appropriate yellow presentation;
- destructive Pulsar glyph is white;
- eligible destructive lane borders alternate white/green in the currently accepted shared phase;
- both borders of an affected lane use the same color simultaneously;
- all affected lanes share the same global pulse-color phase;
- affected near/top rim connector disappears during the destructive pulse;
- ordinary lane/rim presentation returns immediately at safe phase;
- below-rim Pulsars can create unsafe lanes once they satisfy the established Level-17-style `height > 16` foundation;
- outer-rim arrival is NOT required;
- real lateral lane transitions remain excluded from destructive eligibility.

Do not revisit the previously corrected erroneous `Height >= Level.Depth` interpretation.

# Accepted Pulsar admission safety

Preserve the manually accepted Level 200 admission rule:

- newly materializing Pulsars enter only at the destructive-to-safe cycle boundary;
- no new Pulsar enters during the destructive phase;
- no new Pulsar enters halfway through a safe interval;
- if capacity opens midway through a safe interval, the waiting Pulsar still waits until the next safe-cycle boundary;
- first Pulsar gets a complete initial safe cycle;
- post-death returning/newly materializing Pulsars follow the same boundary;
- existing live Pulsars continue normally;
- waiting identities remain conserved.

MaximumPulsars remains 5 in the current mixed diagnostic.

# Accepted mixed Level-17-style stress diagnostic

Preserve the current Level 200 mixed stress configuration and the source-derived/current-Level-17 policies already established by the preceding work.

The accepted mixed diagnostic includes:

- Pulsars;
- Tankers;
- Flippers.

Current sourced Level 17-style values used by the diagnostic include:

- ordinary supply: 20;
- MaximumPulsars: 5;
- MaximumTankers: 1;
- MaximumFlippers: 3;
- Tanker Flipper cargo;
- current Level-17-style physical-enemy/admission policies previously implemented.

Do not change these during closeout.

Do not add Spikers or Fuseballs.

# Accepted audio design requirement

Record Neal's durable audio requirement:

> Individual Pulsar warning pulses should retain the same recognizable pitch and sonic character throughout the game.

Higher-level difficulty/urgency may primarily come from:

- pulses occurring more frequently;
- shorter safe intervals;

rather than necessarily shortening or pitch-shifting each individual unsafe pulse.

Exact later-level timing remains UNKNOWN pending future MAME investigation.

Keep independent:

1. total cycle duration;
2. destructive/unsafe duration;
3. safe interval;
4. pulse frequency;
5. individual pulse sound character/pitch.

Do not derive individual sound duration from total cycle duration.

# Accepted SoundTouch result

Neal manually compared the temporary SoundTouch.Net candidates against the preferred pitch-preserved comparison files.

Manual result:

**SoundTouch files sound identical to the comparison files for this use case.**

Neal also manually play-tested the production-integrated audio-preparation path:

**PASS.**

Record SoundTouch.Net as the accepted current production implementation for pitch-preserving Pulsar audio preparation.

Do not claim waveform identity to FFmpeg atempo.

The claim is perceptual/manual acceptance for the Pulsar use case.

# Production audio architecture to preserve

Current accepted architecture:

**prepare once, play many.**

Preserve:

- authoritative source `sfx/pulse.wav`;
- source SHA verification currently implemented;
- SoundTouch.Net 2.3.2 production dependency;
- SoundTouch preparation only when effective destructive duration differs from source duration;
- original-source baseline bypass when target matches approximately 266.666667 ms;
- pitch = 1.0 during preparation;
- rate = 1.0 during preparation;
- tempo adjusted to target duration;
- in-memory prepared PCM;
- ordinary Raylib Wave/Sound creation;
- bounded Pulsar voice aliases;
- prepared audio reused across pulses;
- no DSP per game frame;
- no DSP per individual pulse;
- no generated runtime WAV files;
- no external FFmpeg/Rubber Band runtime dependency.

# Baseline audio behavior

For the current accepted Level 200:

- hazard = 16 updates;
- effective duration = approximately 266.666667 ms;
- preparation selects original baseline bypass;
- original `pulse.wav` plays unchanged;
- Raylib playback rate = 1.0.

Unsafe start:

- one shared Pulsar sound begins.

Unsafe end:

- sound's semantic duration ends with the unsafe event.

Safe phase:

- no new Pulsar pulse sound.

Multiple Pulsars do not multiply the sound events.

Do not let physical audio completion control simulation/collision.

# CLI options

Preserve and document the three current development controls distinctly.

## `--pulsar-cycle-ms`

Controls:

**total global Pulsar cycle duration / pulse frequency**

Changing cycle duration changes the safe interval/frequency when hazard duration remains constant.

It must not automatically change individual pulse pitch/character.

Current omitted Level 200 default:

**2000 ms / 120 updates.**

## `--pulsar-hazard-ms`

Controls:

**individual destructive/unsafe pulse duration**

After fixed-step quantization, effective hazard duration controls:

- simulation unsafe boundary;
- semantic pitch-preserved audio preparation target.

Current default:

**approximately 266.667 ms / 16 updates.**

## `--pulsar-audio-rate`

Retain as the low-level DEVELOPMENT-ONLY post-preparation Raylib pitch/rate A/B diagnostic.

Default:

`1`

Normal accepted play should use 1.

A non-1 value deliberately couples pitch and playback duration and is not the semantic pulse-duration control.

Do not redefine it during closeout.

# Recording/playback

Preserve the accepted Level 200 record/playback round trip.

Recordings retain effective:

- cycle updates;
- hazard updates;
- diagnostic audio rate.

Visible playback restores the same effective semantic configuration.

Headless playback remains silent and deterministic.

Do not put generated PCM in recordings.

Do not rewrite existing recording files.

# Production Levels 1-99

Production Levels 1–99 remain frozen.

The reusable SoundTouch audio-preparation infrastructure now exists in production source, but do not activate new timing/audio semantics on production Level 17 or other production levels during closeout.

Do not infer later-level pulse timing.

Future Pulsar-family calibration is a separate milestone.

# Manual acceptance documentation

Update the relevant existing implementation report:

`AI-Logs/Reports/2026-12-09-pulsar-production-pitch-preserved-audio-preparation-level200-integration-report.md`

Change its manual status from PENDING to PASS.

Record succinctly:

- Neal manually tested baseline Level 200 production-integrated audio;
- Neal manually tested the integrated SoundTouch-prepared cases as appropriate in the completed workflow;
- play testing passed;
- SoundTouch prepared audio retains the accepted Pulsar character/pitch;
- no blocking audio/runtime regression was observed;
- Level 200 2000-ms cycle / approximately 266-ms unsafe calibration passes manual play testing;
- exact timing remains subject to future fine tuning rather than being arcade-exact.

Do not rewrite historical findings.

Append/finalize acceptance cleanly.

# Durable documentation

Update durable project documents as appropriate to record the accepted current foundation.

At minimum review:

- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`

Record only currently accepted facts.

Preserve evidence classifications:

- ARCADE-OBSERVED where explicitly established by Neal/MAME observation;
- MANUALLY ACCEPTED PROJECT CALIBRATION where Neal selected/tuned C# values;
- PROJECT TRANSLATION / PROJECT IMPLEMENTATION where appropriate;
- UNKNOWN/DEFERRED for later level-family timings.

Do not convert hypotheses into arcade facts.

# Prompt/report preservation

Ensure the substantial relevant prompts and reports for this Pulsar milestone are present under:

- `AI-Logs/Prompts`
- `AI-Logs/Reports`

Per Neal's current project policy, include the relevant current-milestone prompt/report records in this closeout commit/push so future M365 Copilot sessions can retrieve them.

Do not blindly commit every historical AI-Log file.

Identify the relevant Pulsar-milestone files changed/created in the current worktree and include the appropriate records.

Do not commit temporary prototype audio artifacts.

# Temporary artifacts

Do not stage or commit:

- `TEMP/`
- `Temp/`
- generated WAV comparisons;
- SoundTouch prototype projects under TEMP;
- listening sets;
- diagnostic screenshots;
- temporary recordings;
- temporary analyzer output;
- bin/obj;
- user data.

These remain ignored/local.

# Dependency/license review

Before staging:

- verify production SoundTouch.Net PackageReference is exactly version 2.3.2;
- verify no accidental FFmpeg/Rubber Band production dependency was introduced;
- verify no production runtime executable/tool invocation exists for FFmpeg/Rubber Band;
- verify the current repository dependency/license handling remains consistent with project conventions.

Do not invent a new legal conclusion during closeout.

Do not add an unrelated licensing infrastructure milestone.

# Starting Git audit

Before final validation or staging:

1. record branch;
2. record HEAD;
3. record upstream;
4. inspect `git status --short --branch`;
5. inspect tracked modifications;
6. inspect untracked nonignored files;
7. inspect staging/index state;
8. identify all current Pulsar-milestone changes;
9. distinguish unrelated pre-existing worktree changes.

Do not reset, clean, stash, or discard anything.

Do not stage unrelated work.

The final report must identify exactly what belongs to this Pulsar milestone.

# Final validation

Re-run fresh final validation from the current manually accepted worktree.

At minimum:

1. focused Level 200 Pulsar timing/admission/rendering/audio tests;
2. focused mixed Level 200 tests;
3. Pulsar audio-preparation tests;
4. Level 200 recording/visible-playback/headless-playback tests;
5. Level 17 focused regression;
6. affected shared audio regressions;
7. full solution test suite;
8. fresh non-incremental Release solution build;
9. `git diff --check`;
10. `git diff --cached --check` after staging.

All long operations must remain bounded under current project stall/hang rules.

Do not launch interactive Tempest; Neal has already completed manual acceptance.

# Runtime/manual gate

Manual acceptance is already PASS.

Do not ask Neal to rerun the game unless final automated validation uncovers a specific regression that invalidates the accepted build.

Do not downgrade manual acceptance merely because interactive gameplay is not launched during closeout.

# Final staging audit

Stage only intended Pulsar-milestone files.

Before commit:

- show/record staged file list;
- verify no TEMP/Temp/UserData artifacts;
- verify no generated WAV comparison files;
- verify no screenshots or gameplay recordings;
- verify no unrelated files;
- run staged whitespace check;
- inspect staged diff for accidental large/generated content;
- verify package change only adds intended SoundTouch dependency.

If unrelated working changes cannot be safely separated:

STOP and report the conflict rather than committing too much.

# Commit

After all validation and staging audits pass, create one closeout commit for the complete accepted Pulsar milestone.

Use a concise message such as:

`Finalize Level 200 Pulsar fidelity and audio preparation`

A different concise accurate message is acceptable if it better reflects the staged diff.

Include the relevant AI prompt/report history required by Neal's current continuity policy.

Do not use `--no-verify`.

Do not amend unrelated historical commits.

# Push

After successful commit:

1. verify the new commit;
2. verify worktree/index status;
3. push normally to the configured upstream `master`;
4. do not force-push;
5. verify local HEAD and remote/upstream state after push.

If push fails:

- do not claim success;
- preserve the local commit;
- report the exact error and required handoff.

# GitHub verification

After push, if safe and available through the current local Git configuration:

- verify the normal push reported success;
- verify upstream/master resolves to the new commit.

Do not perform unrelated remote modifications.

# Final closeout report

Create a new closeout report rather than rewriting older historical implementation reports beyond their acceptance-status update.

Suggested:

`AI-Logs/Reports/2026-12-10-level200-pulsar-fidelity-audio-final-closeout-report.md`

Record:

- starting Git state;
- final manually accepted Level 200 behavior;
- 2000/266.667 working calibration;
- mixed diagnostic values;
- safe-cycle-boundary admission;
- rendering/presentation acceptance;
- SoundTouch manual audible acceptance;
- production audio-preparation architecture;
- CLI semantics;
- tests run and exact results;
- Release build result;
- staged file inventory;
- excluded TEMP/generated artifacts;
- commit SHA/message;
- push result;
- final branch/upstream status;
- any remaining deferred work.

Deferred work should include:

- future MAME fine tuning of Level 200/Level-17-family cycle timing if Neal chooses;
- production Pulsar-family timing calibration;
- determining whether higher-level urgency primarily changes safe interval/frequency, destructive duration, or both;
- future procedural sound synthesis if later desired;
- activating duration-based preparation for production levels only after their timing is accepted.

# Stop conditions

Complete only when:

1. manual acceptance is documented as PASS;
2. accepted Pulsar rendering/gameplay/admission work remains unchanged;
3. SoundTouch production audio preparation remains intact;
4. baseline original-WAV bypass remains intact;
5. 2000/16/104 Level 200 timing remains intact;
6. recording/playback remains intact;
7. production Levels 1–99 remain unchanged;
8. final automated validation passes;
9. Release build passes;
10. intended files only are staged;
11. temporary/generated artifacts are excluded;
12. staged diff/check passes;
13. closeout report is complete;
14. commit succeeds;
15. normal push succeeds;
16. local/upstream commit state is verified.

If any required validation, staging audit, commit, or push step fails:

STOP.

Do not claim the milestone is closed.

Preserve the worktree and clearly report the blocker.

TEMPEST-END-PULSAR-FIDELITY-AUDIO-FINAL-CLOSEOUT-COMMIT-PUSH-COMPLETE