# Bounded Level 25 Production Implementation

Date: 2026-11-30

## Scope

Implement displayed Level 25 only. Preserve Levels 1-24, the canonical
presentation-owner consolidation, and the global development-only
`--invincible` diagnostic. Do not implement Levels 26-27 or revive the rejected
generic actor-limits/speed/ammunition routing consolidation.

Use the Level 25 section of the combined Levels 25-27 ROM configuration
assessment and the completed `$53` movement-selector closure:

- effective gameplay parameter level `$19`
- canonical shape 14 / owner Level 9
- palette cycle 1
- ordinary enemy supply `$1C` (28)
- starting Spike raw `$C0`
- Flipper minimum/maximum 0/4, ordinary Flippers disabled, cargo remains `$01`
- Tanker 1/1
- Spiker 1/2
- Pulsar 2/2
- Fuseball 1/1
- Flipper/Tanker speed raw `$97` / 3.28125
- Spiker speed raw `$D0` / 1.5
- Pulsar threshold `$A0`, pulse beat `$04`, flip rate `$14`
- fixed Pulsar speed 1.375
- Fuseball flag `$00`, probability `$C0`
- firing holdoff `$14`, 3 active enemy-shot slots, shot speed `$C0`, medium Pulsar firing disabled

Configure ordinary Level 25 Flippers as `BelowRimFlipperProgram.Level9SpikeSensitive`
for `$53`. Configure Tanker cargo separately as the existing straight `$07` cargo
route. Add direct and natural progression through Level 25, make Level 25 the
terminal boundary, and leave Level 26+ unsupported.

Validate focused configuration/integration, canonical 9/25 presentation,
frozen Levels 1-24, profiles/recordings, invincibility, full suite, Release build,
and `git diff --check`. Do not launch the game or stage/commit/push.

TEMPEST-END-BOUNDED-LEVEL25-IMPLEMENTATION-COMPLETE
