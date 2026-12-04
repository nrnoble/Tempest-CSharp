# Level 34+ Extension-Safety Guide

This guide establishes the decisions required before implementing a future
production level. It does not define Level 34+ behavior and must not preconfigure
Level 34. Level 34+ remains unsupported until a separately authorized milestone
with independent evidence.

## 1. Establish identity and authority

- Determine displayed level, progression index, effective gameplay parameter
  level, Board identity, and cycle palette identity independently.
- Verify direct-start support and progression/terminal obligations.
- Do not infer that the next level uses a neighboring level's ROM policy,
  tuning baseline, or canonical shape.
- Record arcade, ROM, project-translation, and unresolved evidence separately.

## 2. Establish the capability set

Read `LevelPolicyValidator.InventoryProductionCapabilities()` and
`LevelConfiguration` for the most similar accepted responsibilities, but treat
them as review data rather than proof of reuse.

Establish and record:

- ordinary enemy supply;
- physical and active enemy envelopes;
- Egg, pending-supply, and reserve behavior;
- ordinary species eligibility;
- species minima and maxima and their ROM consumer semantics;
- cargo species identity and Tanker capacity;
- cargo admission, movement, re-entry, and reconstruction;
- terminal conversion and completion obligations;
- fixed or variable composition and any RNG source;
- identity conservation and simultaneous actor envelopes.

## 3. Establish independent gameplay policies

Each of these belongs in its own accepted source seam:

- primary ROM wave-policy selector;
- parameter/tuning baseline;
- ordinary Flipper below-rim program;
- Flipper pivot geometry and lane-angle metadata;
- Tanker movement and cargo-movement family;
- Spiker speed, firing holdoff, and Spike lifecycle;
- Pulsar threshold/fixed/deep-side movement and firing;
- Fuseball movement and terminal behavior;
- player shot capacity, enemy shot capacity, and projectile speed;
- death/reconstruction policy;
- `Tanker` cargo identity and released-cargo movement.

Do not flatten combined levels into a single "source level." Level 28 is a
27/28 compatibility pairing; Level 31 combines a Level 11 development baseline
with its own 31 policy/tuning relationships; Level 32 combines its own policy,
Level 11 baseline, Level 16 cargo reuse, repeated shape, terminal status, and
lane-angle metadata.

## 4. Establish presentation independently

- Resolve ROM shape row and canonical first-cycle presentation owner.
- Resolve cycle palette independently from shape and gameplay.
- Preserve model geometry, projection, calibration, lane-angle, and
  entity/lane output for the selected canonical owner.
- Repeated shape reuse must not imply enemy, cargo, tuning, or wave reuse.
- Protect effective host-space output for all repeated-shape pairs.

## 5. Implement with the existing architecture

Preferred homes:

- level identity, geometry, supply, and tuning inputs:
  `LevelConfiguration`;
- authoritative per-level enemy admission and composition:
  existing `LevelNWaveSelection` plus its tests;
- shared lifecycle and runtime orchestration:
  existing actors and `Level`/`TempestGame` seams;
- construction and metadata dependencies:
  `LevelPolicyValidator`;
- progression and direct startup:
  `LevelProgression`;
- canonical presentation:
  `RomTubeMappingCatalog`, `RomPresentationMetadataCatalog`,
  `AtariPresentationAdapter`, and `VectorRenderer`;
- fixed-step determinism and playback:
  the existing game loop and recording infrastructure.

Do not implement a universal wave-policy object or migrate existing selectors
merely for uniformity. Preserve explicit responsibilities and proven
compatibility combinations.

## 6. Add bounded regressions

Before production implementation, decide the minimum focused coverage:

- configuration identity, direct startup, and natural progression;
- ordinary supply and ineligible-species absence;
- physical and active envelopes;
- required minima and maxima/availability semantics;
- Tanker cargo and identity conservation;
- cargo re-entry/reconstruction;
- pivot/lane-angle metadata;
- tuning and firing resolution;
- terminal conversion/completion;
- canonical presentation and repeated-shape effective output;
- Level 28, 31, and 32 representative contracts where they exercise shared code;
- accepted earlier-level deterministic recordings where shared behavior may change.

Update `LevelPolicyValidator` only for invariants that are source-backed and
independent of unverified Level 33 behavior.

## 7. Acceptance gate

Automated validation establishes implementation invariants only. Provide the
task-appropriate direct-start and representative manual commands, but do not
launch the game or claim manual acceptance. Neal's manual acceptance is required
for gameplay, timing, presentation, input, and enemy behavior.
