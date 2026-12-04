READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, reading project files, running commands, changing files, or performing repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete completion token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other automatically appended context after the user's token do not invalidate it.
4. This check detects an incomplete or truncated user task, not appended agent context.
5. If exactly one complete `TEMPEST-END-` token cannot be found, STOP before any project or repository action.

# Tempest Level 33 bounded implementation

## Task context

TASK TYPE: NEW LEVEL IMPLEMENTATION

ACCEPTED PRODUCTION: Levels 1–32

CURRENT TERMINAL LEVEL: Level 32

TARGET: Level 33 only

LEVEL 34+: unsupported

OBJECTIVE: Implement the investigated and approved Level 33 configuration using the adopted post-Level-32 architecture, including typed Flipper/Fuseball Tanker cargo, third-cycle observed palette translation, production validation, focused regression coverage, and manual handoff.

Do not implement Level 34.

Do not begin another architecture redesign.

Do not reopen settled Level 33 investigation questions.

---

# Required authority

Before implementation, read completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `AI-Logs/Reports/2026-12-03-level33-read-only-investigation-revised-report.md`
- `AI-Logs/Reports/2026-12-03-level33-final-preimplementation-investigation-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-03-architecture-production-adoption-report.md`
- current production `LevelConfiguration`
- current `LevelProgression`
- current `LevelPolicyValidator`
- relevant current Tanker, cargo-ledger, Egg, Flipper, Fuseball, selector, palette, and presentation source
- relevant existing focused tests.

Use current production source and the final Level 33 investigation as implementation authority.

Do not redo the investigation.

---

# Production branch requirement

Level 33 is the first production level after the architecture experiment was adopted.

Implementation must be based on current production `master`, not the preserved `experiment/architecture-redesign` branch.

Before edits:

- verify current branch and HEAD;
- inspect local worktree and staging;
- perform a non-destructive fetch if needed to establish current remote state;
- verify current `master` and `origin/master`;
- preserve all unrelated local tracked and untracked work.

If the normal working tree cannot safely switch to current `master` because of unrelated local changes, use a safe linked-worktree approach permitted by current project policy rather than overwriting, stashing, resetting, cleaning, or discarding unrelated work.

Do not blindly invoke Sync Changes.

Do not merge the experiment branch again. Its retained architecture has already been adopted into production.

---

# Level 33 identity

Implement:

- Displayed level: 33.
- Progression index: 32.
- Effective gameplay parameter level: 33 / `$21`.
- Ordinary enemy supply: 33.
- Level 33 becomes the new terminal supported level.
- Level 34+ remains unsupported.

Implement natural progression from Level 32 to Level 33 and direct Level 33 startup through existing production mechanisms.

Do not implement Level 34 placeholders or behavior.

---

# Canonical geometry and presentation

Level 33 begins the third 16-level tube cycle.

Use:

Level 33 → canonical Level 1 tube geometry/presentation.

Preserve Level 1 geometry, projection, calibration, lane geometry, and entity registration.

Do not duplicate or recalibrate the Level 1 tube for Level 33.

Repeated Level 1 geometry does not imply Level 1 gameplay configuration.

---

# Level 33 palette decision

Do not investigate the Level 33 palette bytes further in the Atari ROM.

Previous attempts to recover comparable later-cycle palette information through ROM analysis were not useful enough to justify more investigation.

Neal has directly observed and supplied Level 33 MAME visual evidence.

Implement a named third-cycle host-color PROJECT TRANSLATION consistent with Neal's observed Level 33 MAME palette.

Observed role colors include:

- tube/rim/rails: yellow;
- Blaster/player lane presentation: blue;
- Tanker outline: cyan/turquoise;
- Flipper: green;
- Pulsar: magenta/purple;
- HUD/game text includes red with Level 33 shown in yellow;
- Fuseball-cargo Tanker center marker uses red, green, blue, and yellow.

Do not claim these are recovered raw Atari `$C20D` bytes.

Classify the host palette as:

PROJECT TRANSLATION based on ARCADE-OBSERVED MAME visual evidence.

Add cycle 2 through the existing palette/presentation architecture.

Do not alter cycles 0 or 1.

Do not fit or redesign tube geometry around the screenshots.

---

# Settled Level 33 enemy composition

Implement these investigated/accepted values:

- Flippers: minimum 0, maximum 5.
- Ordinary direct Flipper admission: disabled.
- Tankers: minimum 1, maximum 2.
- Spikers: none.
- Pulsars: minimum 1, maximum 3.
- Fuseballs: minimum 1, maximum 2.
- Starting Spikes: none.
- Physical enemy project envelope: reuse the existing accepted seven-unit PROJECT TRANSLATION.

Neal directly verified:

- MaximumPulsars = 3.
- MaximumFuseballs = 2.
- No Spikers.
- No starting Spikes.

Do not investigate or change those values.

---

# Level 33 selector

Implement an explicit Level 33 production wave-selection policy through the existing per-level architecture.

Do not create a universal wave-policy abstraction.

Real Level 33 production must dispatch to the intended Level 33 selector/policy and must not be intercepted by an earlier compatibility baseline.

Add production-path regression coverage proving selector ownership.

Do not accept an isolated direct selector test as sufficient integration evidence.

---

# Level 33 Tanker cargo: settled behavior

Neal directly observed in MAME:

A Level 33 Tanker carries exactly one homogeneous pair:

- two Flippers; OR
- two Fuseballs.

Level 33 Tankers do not carry Pulsars.

A single Tanker never carries a mixed pair.

Different Tankers in the same Level 33 wave may carry different valid homogeneous pairs.

The investigated cargo-selection vector is `[01, 01, 03, 01]`, with existing accepted mappings:

- `$01` → two Flippers;
- `$03` → two Fuseballs.

Preserve the investigated randomized-start/cyclic availability selection semantics where supported by current source evidence.

Do not introduce mixed cargo.

Do not introduce Pulsar cargo.

---

# Approved typed-cargo PROJECT TRANSLATION

Neal explicitly approves this translation:

Preserve Tanker cargo as two typed cargo identities.

Each cargo identity retains:

- owning Tanker/original identity;
- child ordinal;
- cargo species;
- lifecycle state.

Fuseball cargo materializes the existing Fuseball actor.

Flipper cargo continues to materialize the existing Flipper actor.

After materialization, each species uses its existing accepted actor behavior.

Extend the generic identity/ledger/re-entry lifecycle to retain cargo species.

Do not create:

- `Level33FuseballCargo`;
- a separate Fuseball cargo actor;
- a new Fuseball movement engine;
- a Level-33-only reconstruction system;
- duplicated Fuseball collision/scoring/zap behavior.

The change should generalize the existing cargo seam enough to represent the species that Level 33 actually requires.

---

# Typed-cargo identity requirements

Refactor only as necessary so an unresolved cargo identity can preserve species through:

- latent Tanker ownership;
- release;
- pending activation;
- active actor representation;
- destruction;
- Super Zapper/stillborn state;
- player-death reconstruction;
- re-entry reserve;
- Egg representation where applicable;
- terminal resolution.

Preserve existing owner/ordinal identity conservation.

Each Tanker still owns exactly two cargo identities.

Do not alter accepted Levels 1–32 Flipper-cargo behavior.

Existing Flipper-only levels must produce behavior identical to the accepted production baseline.

---

# Cargo factory/materialization

Generalize the current Flipper-specific cargo materialization seam only as far as required for typed Level 33 cargo.

Use the cargo species to select the already existing accepted actor:

- Flipper species → existing Flipper actor/factory semantics;
- Fuseball species → existing Fuseball actor/factory semantics.

Do not introduce a broad general-purpose enemy factory unless current architecture already has an appropriate narrow seam.

Keep the change understandable and maintainable.

---

# Fuseball cargo behavior

Fuseball cargo uses existing Fuseball fundamentals after materialization:

- current Fuseball movement;
- current Fuseball collision behavior;
- current Fuseball destruction behavior;
- current Fuseball scoring;
- current Fuseball Super Zapper/timer behavior.

The implementation must resolve terminal state against the cargo identity rather than incorrectly treating a cargo Fuseball as a new original identity.

Do not change ordinary/direct Fuseball behavior.

---

# Super Zapper and stillborn cargo

Preserve the accepted common zap-timer behavior and existing Fuseball zap behavior.

Extend cargo routing so typed Fuseball cargo can remain identity-correct when:

- destroyed before normal release where applicable;
- materialized with a zap timer;
- resolved by Super Zapper;
- unresolved at player death;
- reconstructed for re-entry.

Do not invent special Level 33 zap semantics.

If implementation reveals a genuinely undefined lifecycle semantic that contradicts the approved typed-cargo translation, STOP rather than guessing.

Do not launch MAME automatically.

---

# Cargo scoring

Preserve current Tanker destruction scoring independent of child species.

After cargo materialization:

- Flipper cargo uses accepted Flipper scoring;
- Fuseball cargo uses accepted Fuseball scoring.

Do not invent cargo-specific bonus scores unless current accepted behavior already provides them.

---

# Cargo/count interaction

Respect the investigated species-availability semantics.

Level 33 Fuseball maximum remains 2.

Latent and/or released Fuseball cargo must participate in the same established availability accounting identified by the investigation.

Do not allow typed Fuseball cargo to bypass the maximum merely because it originates inside a Tanker.

Similarly preserve accepted Flipper availability/accounting semantics.

---

# Fuseball-carrying Tanker rendering

Neal directly observed that Fuseball-carrying Tankers are rendered differently from ordinary Flipper-carrying Tankers.

A Fuseball-carrying Tanker retains the normal cyan/turquoise Tanker outline and includes a small Fuseball-like multicolor marker in its center.

The marker looks approximately like a tiny crosshair/Fuseball indicator using:

- red;
- green;
- blue;
- yellow.

Implement this as cargo-dependent Tanker presentation.

Do not create a separate Tanker gameplay actor.

Do not change Tanker movement, collision, firing, lifecycle, or score based on this presentation distinction.

The renderer should determine the marker from the Tanker's typed cargo species.

A Flipper-carrying Tanker retains the existing normal Tanker appearance.

No Pulsar cargo marker is needed because Level 33 does not use Pulsar cargo.

Use Neal's supplied MAME screenshots only for this specifically authorized Level 33 visual reference.

Do not inspect unrelated repository images or screenshots.

Do not attempt pixel-perfect screenshot fitting.

The acceptance criterion is that the Fuseball-carrying Tanker is recognizably distinguished with the small multicolor center marker in an arcade-faithful way.

---

# Flipper behavior

Level 33 ordinary direct Flippers are disabled.

Tanker-released Flippers use the investigated existing semantic movement corresponding to `$07` / `Straight07`.

Do not investigate a new Flipper movement pattern.

Do not modify accepted existing `Straight07` behavior for earlier levels.

Do not infer a new movement strategy merely because Level 33 is a new cycle.

---

# Level 33 practical speed

Use:

Flipper/Tanker host speed = `3.09375`

Classification:

PROJECT TRANSLATION.

Preserve the Level 33 raw source value `$94` as evidence/provenance where current architecture records it.

Do not claim `$94` literally converts to 3.09375.

Neal observes no meaningful manually detectable climb-speed change across the relevant higher levels.

Do not perform another MAME/runtime speed investigation.

Do not pursue perfect speed fidelity.

If implementation mechanically reveals that 3.09375 cannot be represented without changing accepted shared speed architecture, STOP and report the conflict rather than broadening.

---

# Projectile speed

Preserve the accepted high-level enemy projectile translation:

`5 host units/update`

The resulting configured Tanker projectile lead remains positive.

Do not change projectile speed merely because Level 33 raw Tanker speed differs.

---

# Spiker/Spike handling

Level 33 has:

- no Spikers;
- no starting Spikes.

Do not add any Level 33 Spiker/Spike behavior.

Do not investigate Spiker speed or firing.

The implementation should prove absence through production configuration/selection.

---

# Pulsars

Implement the investigated remaining Level 33 Pulsar configuration:

- minimum 1;
- maximum 3;
- direct admission enabled;
- no Pulsar Tanker cargo;
- threshold `$A0`;
- pulse beat `$06`;
- flip rate `$14`;
- firing disabled.

Use the current accepted Pulsar implementation.

Do not reopen the deferred broader Pulsar behavior investigation during Level 33 implementation.

Use current investigated speed/tuning values from the Level 33 investigation report and existing accepted semantic owners.

Do not infer new Pulsar behavior.

---

# Fuseballs

Implement:

- direct Fuseball admission;
- minimum 1;
- maximum 2;
- Tanker-carried Fuseball eligibility;
- movement flag `$C0`;
- probability threshold `$C0`;
- existing Fuseball behavior after materialization.

Do not introduce a new Level 33 Fuseball behavior mode.

---

# Physical/admission envelope

Use the existing accepted seven-unit physical-envelope PROJECT TRANSLATION.

Do not add a new second active-enemy cap solely to emulate the ROM six-count gate.

Document the distinction in tests/comments where useful:

- Atari ROM has seven addressable records plus a separate six-count activation gate;
- accepted C# translation uses its established seven-unit physical/project envelope.

Do not redesign admission architecture during this milestone.

---

# Presentation and palette independence

Keep these independent:

- canonical geometry/presentation owner → Level 1;
- palette cycle → Level 33 third-cycle host translation;
- gameplay policy → Level 33;
- cargo policy → Level 33.

Do not flatten them into a single “source level.”

This is exactly the separation required by the adopted extension-safety architecture.

---

# Progression

Implement:

Level 32 → ExitZoom → Level 33 Approach → Level 33 Playing.

After implementation:

- Level 32 is no longer terminal;
- Level 33 is terminal;
- Level 34+ remains unsupported.

Support direct Level 33 startup through the existing mechanisms.

Do not implement Level 34.

---

# LevelPolicyValidator

Extend the validator only with source-backed Level 33 invariants required by this implementation.

At minimum ensure the capability inventory can represent Level 33:

- displayed/effective identity;
- Level 33 primary wave policy;
- supply;
- physical envelope;
- species minima/maxima;
- typed cargo types;
- canonical presentation owner;
- shape row;
- palette cycle index 2;
- Flipper program;
- reconstruction behavior;
- firing/shot capacity;
- projectile speed;
- terminal status.

Do not turn the validator into a second gameplay database.

Do not encode user observations redundantly if they can be derived from Level 33 production configuration.

---

# Production selector ownership

Add an explicit Level 33 wave-selection seam through the existing architecture.

Real production must dispatch to the Level 33 selector.

Add production-path coverage proving actual Level 33 Eggs reach the Level 33 policy.

Do not repeat the Level 31 mistake where the intended selector existed but production dispatch chose another policy.

---

# Required fail-first coverage

Before or alongside production implementation, add focused tests that would fail against the current Level 1–32 baseline for the reasons Level 33 is not yet supported.

Tests should cover the new Level 33 requirements rather than merely asserting constants.

At minimum include:

1. direct Level 33 startup is currently unsupported before implementation;
2. Level 32 is currently terminal before implementation;
3. Level 33 selector/policy ownership;
4. Level 33 species composition and settled caps;
5. no Spikers;
6. no starting Spikes;
7. Flipper or Fuseball Tanker cargo only;
8. no Pulsar cargo;
9. no mixed cargo;
10. typed cargo identity conservation;
11. Fuseball cargo materialization;
12. Fuseball cargo destruction/terminal identity;
13. Super Zapper/stillborn Fuseball cargo;
14. player-death reconstruction/re-entry of unresolved typed cargo;
15. Tanker cargo remains exactly two identities;
16. seven-unit project envelope;
17. practical Tanker speed 3.09375;
18. projectile speed 5 and positive lead;
19. Level 1 canonical presentation reuse;
20. third-cycle palette role mapping;
21. Fuseball-carrying Tanker marker rendering through an appropriate renderer-level contract;
22. Level 32→33 progression;
23. Level 33 terminal / Level 34 unsupported.

Do not require a brittle exact whole-wave species sequence unless the investigated selector semantics guarantee one.

---

# Regression coverage for accepted Levels 1–32

Typed cargo generalization is shared architecture and therefore requires strong regression protection.

At minimum regression-check:

- accepted Flipper-only Tanker cargo levels;
- Level 7 cargo behavior;
- relevant Level 11/16/27–32 Flipper cargo behavior;
- Level 26 reconstruction behavior;
- Level 31 selector correction;
- Level 32 shared-center regression;
- direct Fuseball behavior;
- Super Zapper cargo paths;
- repeated death/re-entry identity conservation;
- deterministic campaign/profile;
- protected Level 17-origin recording.

Do not modify accepted values to make shared typed cargo easier.

Earlier levels remain frozen.

---

# Architecture effectiveness checkpoint

Because Level 33 is the first new implementation using the adopted architecture, create a short report section:

`POST-ARCHITECTURE LEVEL 33 IMPLEMENTATION EFFECTIVENESS`

Record objectively:

- whether the Level 33 extension-safety guide clarified the implementation responsibilities;
- whether `LevelPolicyValidator` caught incomplete configuration during development;
- whether capability inventory reduced policy/configuration rediscovery;
- whether typed cargo integration fit existing architecture cleanly;
- whether implementation required fewer accidental cross-level edits than earlier levels;
- any new regression introduced despite the architecture safeguards.

Do not bias the result toward success.

This section is observational and should help evaluate whether the architecture experiment paid off in real development.

---

# Do not perform new arcade investigation

Do not launch MAME.

Do not inspect new ROM palette data.

Do not recover `$C20D` bytes.

Do not perform speed calibration.

Do not investigate the already settled enemy maxima.

Do not research Spikers/Spikes.

If a genuinely new gameplay semantic appears that contradicts the approved implementation decisions:

STOP.

Report the exact ambiguity.

Do not autonomously reopen arcade investigation.

---

# Scope control

This task is Level 33 implementation only.

Do not:

- refactor unrelated architecture;
- begin Level 34;
- redesign admissions;
- redesign Fuseball behavior;
- redesign rendering broadly;
- revisit the post-Level-32 architecture program;
- normalize Levels 1–32;
- clean up unrelated technical debt.

If a shared typed-cargo change exposes unrelated debt, document it and keep implementation bounded.

---

# Automated validation

Use the normal bounded ladder.

At minimum:

1. Level 33 focused configuration tests;
2. Level 33 selector ownership and mixed-admission tests;
3. typed cargo identity/factory tests;
4. Flipper and Fuseball homogeneous-pair cargo tests;
5. no Pulsar/mixed cargo tests;
6. Fuseball cargo lifecycle/reconstruction/zap tests;
7. Tanker marker rendering contract;
8. Level 33 palette role tests;
9. speed/projectile lead;
10. Level 32→33 progression;
11. Level 33 terminal / Level 34 unsupported;
12. LevelPolicyValidator production validation;
13. relevant accepted cargo/reconstruction regressions;
14. Level 32 shared-center regression;
15. Levels 1–32 accepted-contract coverage;
16. Levels 1–16 campaign/profile;
17. protected Level 17-origin recording;
18. full solution suite with bounded hang timeout;
19. fresh non-incremental Release build;
20. `git diff --check`.

Do not regenerate protected recordings or expected profiles.

Canceled, timed-out, hung, stalled, or security-blocked work is not a pass.

Follow the project's Windows Application Control / Smart App Control and bounded-command policies.

---

# Manual handoff

Do not launch the interactive game.

If automated validation passes, provide:

`dotnet run --project src\Tempest.Game -- --start-level 33 --lives 10`

and observation mode:

`dotnet run --project src\Tempest.Game -- --start-level 33 --lives 10 --invincible`

Also provide the natural-transition command beginning at Level 32 if appropriate.

Manual acceptance focus:

- Level 1 canonical tube geometry/presentation;
- correct third-cycle colors;
- normal mixed Level 33 wave;
- no Spikers/Spikes;
- Pulsars capped at 3;
- Fuseballs capped at 2;
- Tankers carry either two Flippers or two Fuseballs;
- no Pulsar cargo;
- no mixed cargo;
- Fuseball-carrying Tanker shows the small multicolor center marker;
- Flipper cargo behaves normally;
- Fuseball cargo releases and behaves like ordinary Fuseballs;
- player death/re-entry preserves unresolved cargo sensibly;
- Super Zapper cargo handling looks normal;
- practical enemy climb speed remains consistent with higher levels;
- Tanker projectiles clearly lead;
- Level 32→33 transition works;
- wave completes;
- Level 33 is terminal;
- no regressions seen in accepted earlier levels.

Manual acceptance remains pending until Neal explicitly reports it.

---

# Prompt/report preservation

Save this prompt as:

`AI-Logs/Prompts/2026-12-03-level33-implementation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-03-level33-implementation-report.md`

The report must include:

- task classification and objective;
- starting repository state;
- adopted Level 33 investigation facts;
- approved typed-cargo project translation;
- palette project translation;
- Level 33 configuration sheet;
- production files changed;
- typed cargo architecture changes;
- Fuseball materialization/lifecycle;
- Tanker cargo marker rendering;
- selector ownership;
- validator integration;
- focused tests;
- regression validation;
- deterministic compatibility;
- full-suite results;
- Release result;
- `git diff --check`;
- architecture-effectiveness checkpoint;
- manual commands;
- unresolved issues;
- manual acceptance status;
- final worktree/staging state.

End with exactly one:

`LEVEL 33 STABLE FOR MANUAL TESTING`

or:

`LEVEL 33 IMPLEMENTATION NOT STABLE ENOUGH FOR MANUAL TESTING`

---

# Repository boundary

Do not stage, commit, or push.

Level 33 remains an unaccepted candidate until Neal manually tests it.

Preserve every unrelated worktree file.

Do not absorb residual experiment-branch artifacts or unrelated AI logs into this implementation.

---

# Completion criteria

Complete only when:

- Level 33 production exists;
- Level 34 remains unsupported;
- Level 33 direct startup works;
- Level 32→33 progression works;
- Level 33 uses canonical Level 1 presentation;
- cycle-2 host palette translation is implemented;
- no Spikers or starting Spikes exist;
- Pulsar max is 3;
- Fuseball max is 2;
- Tanker cargo is homogeneous Flipper pair or homogeneous Fuseball pair only;
- Pulsar cargo does not occur;
- typed cargo species survives ledger/re-entry/reconstruction;
- Fuseball cargo materializes existing Fuseball actors;
- no Level-33-specific Fuseball behavior is added;
- Fuseball Tanker marker rendering is implemented;
- Flipper/Tanker speed is 3.09375;
- projectile speed remains 5;
- positive projectile lead is protected;
- existing seven-unit project envelope is reused;
- Level 33 selector owns real production admission;
- LevelPolicyValidator accepts the new production chain and reports Level 33 correctly;
- Levels 1–32 remain unchanged except Level 32 progression to Level 33;
- protected deterministic assets remain exact;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- manual acceptance remains pending;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-LEVEL33-IMPLEMENTATION-20261203