# Fresh Bounded Level 20 Implementation Prompt

Date: 2026-11-29

Scope: Implement displayed Level 20 fresh from the accepted Level 19
production boundary using the standard project milestone workflow.

Constraints:

- Preserve Levels 1-19 and existing accepted architecture.
- Do not restore removed Level 20 implementation lineage, old tests, files,
  lifecycle policies, envelope strategies, or candidate assumptions.
- Implement Level 20 only as configuration and composition of existing
  systems.
- Verify direct startup, natural Level 19 to 20 progression, terminal
  completion, Level 21 rejection, Shape 4/cycle-1 presentation equivalence,
  composition, cargo, Spiker/Spike behavior, firing, and deterministic
  regression.
- Do not launch the interactive game for acceptance.
- Do not stage, commit, or push.

Required implementation values:

- Displayed 20, effective ROM level 20, cycle-local position 4, canonical
  Shape 4, cycle-1 palette.
- Supply 23, physical enemy slots 7.
- Tanker 1-1, Spiker 1-2, Pulsar exactly 2, Fuseball 0-0.
- Ordinary Flipper selection disabled; Tanker cargo owns two Flipper
  identities.
- Raw starting Spike E0 through the accepted lane-state translation.
- Shot holdoff 23 ticks, capacity 3, raw shot speed 66; retain +3 host-depth
  enemy-shot movement.
- Flipper/Tanker raw speed A6, cargo and Tanker firing enabled, Spiker firing
  enabled, Pulsar firing disabled.
- Raw Spiker speed D0 through the existing resolver; Pulsar raw flip-rate 14.

Validation: run production-integrated smoke gates first, then accepted
campaign contracts, repeated-shape coverage, focused tests, full solution
suite, fresh Release build, and git diff --check.

Required closeout: paired report, stability decision, exact manual handoff
commands, and no staging/commit/push.

TEMPEST-END-FRESH-BOUNDED-LEVEL20-IMPLEMENTATION-COMPLETE
