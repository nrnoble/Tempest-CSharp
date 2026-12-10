# Level 200 Pulsar Recording and Playback Round-Trip Correction Prompt

Date: 2026-12-09

## Task

Fix Level 200 gameplay recording and playback so the current development-only Pulsar
diagnostic configuration is accepted by the recording parser, persisted with deterministic
fixed-step semantics, restored by visible and headless playback, and replayed equivalently.

Scope:
- accept `--pulsar-cycle-ms`, `--pulsar-hazard-ms`, and `--pulsar-audio-rate`
- preserve production Levels 1-99 and existing accepted recording behavior
- do not stage, commit, or push
- do not launch interactive Tempest
- do not change final Pulsar timing values or production Level 17 behavior

## Required command

`dotnet run --project src/Tempest.Game -- --start-level 200 --lives 20 --pulsar-cycle-ms 1200 --pulsar-hazard-ms 600 --pulsar-audio-rate 1 --record-gameplay .\Temp\GameplayRecordings\lvl-17.json`

## Milestone and authority

Follow the current local `.github/copilot-instructions.md`, including fail-closed precheck,
correction/bugfix, deterministic recording/playback, protected-asset, frozen-production,
AI-Log, validation, and repository-safety requirements.

## Completion requirements

- add and preserve explicit recording startup metadata for effective Level 200 cycle updates,
  hazard updates, and Pulsar audio rate
- visible and headless playback restore the same metadata through the ordinary shared startup path
- preserve backward compatibility for existing recording versions
- reject playback diagnostic overrides and invalid non-Level-200 metadata
- add parser, serialization, visible playback, headless playback, deterministic equivalence, and
  five-second runtime smoke coverage
- run focused tests, relevant recording regressions, full solution tests, a fresh Release build,
  and `git diff --check`
- create the paired report
- do not overwrite the protected `lvl-17.json` artifact
- provide exact record, visible-playback, and supported headless-playback commands

TEMPEST-END-LEVEL200-PULSAR-RECORDING-PLAYBACK-ROUNDTRIP-CORRECTION-COMPLETE
