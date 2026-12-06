READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, opening files, running commands, changing files, staging, committing, pushing, switching branches, or modifying worktrees:

1. Locate the completion token near the end of this user-provided task.
2. Verify exactly one complete standalone completion token beginning with `TEMPEST-END-`.
3. Automatically appended VS Code/agent context after the token does not invalidate it.
4. This check detects an incomplete/truncated user task, not appended agent context.
5. If exactly one valid token cannot be found, STOP before any project or repository action.

# Tempest Levels 36–38 Final Closeout and Production Push

## Task type

FINAL CLOSEOUT OF MANUALLY ACCEPTED LEVELS

## Manual acceptance

Neal reports:

`LEVEL 36 MANUAL GAMEPLAY ACCEPTANCE — PASS`

`LEVEL 37 MANUAL GAMEPLAY ACCEPTANCE — PASS`

`LEVEL 38 MANUAL GAMEPLAY ACCEPTANCE — PASS`

All three candidate levels passed Neal's manual gameplay testing.

The accepted candidate includes the shared typed Pulsar Tanker-cargo extension and the completed Levels 36–38 production implementation documented in:

`AI-Logs/Reports/2026-12-05-level36-38-pulsar-cargo-resume-implementation-report.md`

The earlier blocked report remains historical evidence:

`AI-Logs/Reports/2026-12-05-level36-38-bounded-production-implementation-report.md`

Do not require another manual gameplay run solely for closeout.

The objective is to document, validate, stage, commit, push, and independently verify the coherent accepted Levels 36–38 production milestone.

Do not implement Level 39.

Do not perform new gameplay, ROM, arcade, MAME, cargo-rarity, speed, or presentation investigation.

Do not launch the interactive game.

## Active workspace and project instructions

The active production workspace must be:

`C:\Users\nrnob\source\repos\Tempest`

Before doing anything else, physically open and read the complete current repository file:

`.github/copilot-instructions.md`

Do not rely only on automatically supplied instruction context.

Then follow those repository instructions throughout this task.

Do not use `Tempest-bak`, preservation directories, stale historical worktrees, sibling repositories, or Neal's private scratchpad as production authority.

## Required authority

Read completely:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- current relevant extension-safety and architecture documentation
- `AI-Logs/Reports/2026-12-05-level35-final-closeout-report.md`
- `AI-Logs/Reports/2026-12-05-level36-38-bounded-production-implementation-report.md`
- `AI-Logs/Reports/2026-12-05-level36-38-pulsar-cargo-resume-implementation-report.md`
- paired Levels 36–38 implementation prompts
- current production source and tests changed by the candidate.

Use current production source and the latest superseding evidence for each issue.

The initial blocked report remains historical evidence of why implementation stopped before Pulsar cargo was authorized.

Do not rewrite that report.

Do not repeat the completed Levels 36–38 configuration extraction.

## Repository preflight

Before documentation changes, validation, staging, or Git history changes:

1. Verify the workspace.
2. Inspect:
- branch;
- HEAD;
- upstream;
- ahead/behind;
- tracked changes;
- untracked files;
- index/staging state.
3. Perform a non-destructive fetch if needed.
4. Verify local `master` and `origin/master`.
5. Confirm current production contains accepted Levels 1–35.
6. Confirm the Levels 36–38 candidate is based on the intended accepted Level 35 production baseline.
7. Identify every intended candidate file.
8. Identify all unrelated/pre-existing local material.

Preserve unrelated work exactly.

Known unrelated material may include:

- pre-existing `.gitignore` modification;
- `.cursor/mcp.json`;
- workspace-normalization prompt/reports;
- unrelated editor or AI files.

Do not:

- reset;
- clean;
- stash;
- discard;
- overwrite;
- force-push;
- rewrite history;
- rebase;
- repair historical report-only commits;
- blindly invoke Sync Changes;
- create another clone or linked worktree;
- absorb unrelated files.

If local and remote production history have substantively diverged, STOP and report the exact relationship.

If candidate provenance cannot be isolated cleanly, STOP rather than committing mixed work.

## Final accepted production checkpoint

After successful closeout:

- accepted production: Levels 1–38;
- Level 35 progresses naturally to Level 36;
- Level 36 progresses naturally to Level 37;
- Level 37 progresses naturally to Level 38;
- Level 38 is terminal;
- Level 39+ remains unsupported.

Levels 1–35 remain frozen except for Level 35's authorized terminal-to-Level 36 progression boundary.

## Final shared Levels 36–38 accepted configuration

Verify against current candidate source and record the final configuration accurately.

For each of Levels 36, 37, and 38 preserve:

- ordinary original supply: 31;
- physical/project envelope: 7;
- palette cycle: 2;
- starting Spike height: 20 host height units, representing 5% of maximum depth/Spike height 400;
- one starting Spike per applicable lane;
- Flippers minimum 0, maximum 3;
- Tankers minimum 1, maximum 2;
- Spikers minimum 0, maximum 0;
- Pulsars minimum 1, maximum 3;
- Fuseballs minimum 1, maximum 5;
- practical Flipper/Tanker host speed: 3.09375;
- enemy projectile translation: 5 where established by current higher-level policy;
- positive Tanker projectile lead;
- Tanker cargo vector `[0x01, 0x01, 0x02, 0x03]`;
- valid Tanker cargo species: Flipper, Pulsar, Fuseball;
- Tanker cargo remains a homogeneous two-identity pair;
- no mixed Tanker cargo.

Preserve level-specific identity and canonical owners:

### Level 36

- displayed/progression/effective: 36 / 35 / `$24`;
- canonical presentation: Level 4;
- shape row: 3;
- board: 3;
- repeated movement family: Level 4/20.

### Level 37

- displayed/progression/effective: 37 / 36 / `$25`;
- canonical presentation: Level 5;
- shape row: 4;
- board: 4;
- repeated movement family: Level 5/21.

### Level 38

- displayed/progression/effective: 38 / 37 / `$26`;
- canonical presentation: Level 6;
- shape row: 5;
- board: 5;
- repeated movement family: Level 6/22;
- terminal supported level.

Use current candidate source for additional accepted parameter values.

Do not redo configuration extraction.

## Starting Spikes

Durably record Neal's accepted observed behavior:

- Levels 36–38 begin with short starting Spikes at 5% of maximum Spike height.
- Current host representation maps that accepted starting height to 20 relative to maximum depth/height 400.
- There are no Spikers on Levels 36–38.
- Therefore no Spiker-driven Spike growth occurs during normal play.

Preserve this as configuration through the existing Spike architecture.

Do not create a special static-Spike actor or behavior mode.

Do not claim autonomous growth suppression beyond the established absence of Spikers.

## Shared typed Pulsar Tanker cargo

Durably record Neal's approved project translation:

The shared typed Tanker-cargo model now supports:

- Flipper;
- Pulsar;
- Fuseball.

Each Tanker owns exactly two typed cargo identities of one homogeneous species.

For each cargo identity preserve:

- Tanker/original owner;
- child ordinal;
- cargo species;
- lifecycle state.

Pulsar cargo materializes the existing Pulsar actor.

Flipper cargo materializes the existing Flipper actor.

Fuseball cargo materializes the existing Fuseball actor.

Preserve species and identity through:

- latent Tanker ownership;
- release;
- delayed/pending activation;
- active representation;
- destruction;
- Super Zapper/stillborn handling;
- player-death reconstruction;
- re-entry;
- all-rim/completion resolution;
- terminal resolution.

Pulsar cargo release uses established Tanker cargo release geometry rather than ordinary Pulsar bottom-entry coordinates.

Unresolved Pulsar cargo participates in Pulsar maximum accounting.

Release does not allocate a new ordinary Pulsar identity.

Do not add any new cargo architecture during closeout.

## Pulsar cargo evidence and rarity

Preserve the evidence distinction:

- Pulsar Tanker cargo on Levels 36–38 is ROM-backed from the cargo vector.
- Neal has not directly observed Pulsar Tanker cargo before Level 41.
- Neal has observed ordinary Pulsars entering normally from the bottom.
- Pulsar-cargo rarity on Levels 36–38 remains UNKNOWN.

Neal's earlier explanation involving Tanker occupancy and cargo opportunity is an unproven hypothesis.

Do not encode or document it as established gameplay behavior.

Do not add artificial cargo rarity, weighting, occupancy overrides, or forced Pulsar cargo.

Preserve existing selector/availability behavior.

Exact ROM selection equivalence and final species totals remain non-blocking unresolved fidelity questions.

Do not investigate them during closeout.

## Tanker presentation

Preserve:

- existing normal Tanker appearance for Flipper cargo;
- accepted Fuseball-cargo center marker;
- no Pulsar-specific center marker unless current candidate already has source-backed evidence requiring one.

Do not invent new presentation during closeout.

## Canonical presentation and repeated movement

Preserve:

- Level 36 → canonical Level 4;
- Level 37 → canonical Level 5;
- Level 38 → canonical Level 6;
- cycle-2 palette;
- accepted Level 4/20, 5/21, and 6/22 repeated Flipper movement ownership.

Do not duplicate geometry or recalibrate presentation.

Do not change accepted Levels 4–6 or 20–22.

Do not perform visual investigation.

## Progression and terminal boundary

Preserve:

`Level 35 → ExitZoom → Level 36 Approach → Level 36 Playing`

`Level 36 → ExitZoom → Level 37 Approach → Level 37 Playing`

`Level 37 → ExitZoom → Level 38 Approach → Level 38 Playing`

After closeout:

- Levels 1–38 accepted;
- Level 38 terminal;
- Level 39+ unsupported.

Preserve direct startup for Levels 36, 37, and 38.

## LevelPolicyValidator

Preserve candidate integration so the capability inventory can report or derive for all three levels:

- displayed/effective identity;
- progression index;
- wave policy;
- supply;
- seven-unit envelope;
- species bounds;
- starting Spikes;
- no Spikers;
- Flipper/Pulsar/Fuseball cargo capability;
- canonical presentation owner;
- shape row;
- palette cycle;
- repeated Flipper program;
- speed/projectile configuration;
- reconstruction support;
- progression/terminal status.

Do not redesign the validator during closeout.

## Durable documentation

Update the durable authorities concisely.

### `TEMPEST-DEVELOPMENT-NOTES.md`

Record:

- Levels 1–38 accepted production;
- Levels 36–38 manual gameplay acceptance;
- supply 31;
- seven-unit envelope;
- starting 5% Spikes / host height 20;
- no Spikers and therefore no Spiker-driven Spike growth;
- Flipper/Tanker/Pulsar/Fuseball maxima 3/2/3/5;
- shared typed Pulsar cargo extension;
- homogeneous Flipper/Pulsar/Fuseball Tanker cargo;
- Pulsar cargo rarity remains unknown;
- canonical Level 4/5/6 presentation reuse;
- repeated Flipper movement reuse;
- cycle-2 palette;
- speed 3.09375;
- projectile translation/lead;
- progression through Level 38;
- Level 38 terminal;
- Level 39+ unsupported.

### `TEMPEST-BEHAVIOR-SPEC.md`

Record only durable accepted behavior and evidence classifications.

Keep implementation chronology out of the behavior specification.

Distinguish:

- ARCADE-OBSERVED / SUPPLIED BY NEAL;
- ROM-BACKED DATA;
- ACCEPTED REPEATED BEHAVIOR;
- PROJECT TRANSLATION;
- PROJECT DECISION;
- unresolved/non-blocking fidelity questions.

Do not rewrite historical reports.

Update extension-safety documentation only where the unsupported boundary or shared typed-cargo capability is now factually stale.

## Final validation

Run a fresh bounded closeout ladder against the complete manually accepted candidate.

At minimum:

1. shared Flipper/Pulsar/Fuseball typed-cargo tests;
2. Pulsar cargo identity and lifecycle tests;
3. Pulsar release geometry;
4. Pulsar maximum accounting;
5. Flipper/Fuseball cargo regressions;
6. Level 36 production/configuration tests;
7. Level 37 production/configuration tests;
8. Level 38 production/configuration tests;
9. production selector/Egg dispatch for all three;
10. starting-Spike configuration;
11. no-Spiker contracts;
12. species bounds;
13. repeated movement ownership;
14. canonical repeated presentation;
15. cycle-2 palette;
16. speed/projectile lead;
17. progression 35→36→37→38;
18. direct startup for all three;
19. Level 38 terminal / Level 39 unsupported;
20. `LevelPolicyValidatorTests`;
21. global `--invincible`;
22. relevant accepted Levels 1–35 actor/cargo/completion/reconstruction regressions;
23. protected Levels 1–16 campaign/profile;
24. protected Level 17-origin playback through the established bounded route;
25. complete solution suite with bounded hang timeout;
26. fresh clean non-incremental Release build;
27. `git diff --check`;
28. full pre-staging status and diff review.

The implementation report did not demonstrate the separate Level 17-origin playback requested by the original implementation prompt.

During this closeout, run the established playback route if it is available from current project instructions, prior successful closeouts, tests, or reports.

Do not invent a command.

If no established route can be located after a narrow review, record:

`LEVEL 17-ORIGIN PLAYBACK — NOT RUN`

with the exact evidence checked.

Do not falsely claim it passed.

A missing standalone playback route does not by itself authorize gameplay changes.

Do not regenerate or modify protected recordings/profiles.

Canceled, timed-out, stalled, hung, security-blocked, invalid, or incomplete work is not a pass.

If a genuine accepted-gameplay regression appears, STOP.

Do not patch gameplay during closeout.

## No interactive launch

Do not launch the game or MAME.

Neal has already manually accepted Levels 36, 37, and 38.

## AI continuity artifacts

Preserve this prompt as:

`AI-Logs/Prompts/2026-12-05-level36-38-final-closeout-prompt.md`

Create:

`AI-Logs/Reports/2026-12-05-level36-38-final-closeout-report.md`

If actual execution date differs, use it consistently.

The report must record:

- objective;
- starting Git state;
- authorities read;
- three manual acceptance results;
- final per-level configurations;
- starting-Spike behavior;
- typed Pulsar cargo design;
- evidence classification and unknown rarity;
- presentation/movement reuse;
- progression;
- validator;
- documentation updates;
- final validation;
- Level 17 playback result or explicit NOT RUN;
- staged inventory;
- excluded unrelated files;
- immutable production commit SHA/message;
- production push result;
- independent remote verification;
- remaining local exclusions;
- Level 39 unsupported.

Do not create Process Audit or Session Thoughts unless current project instructions explicitly require them.

## Prevent report synchronization loops

Apply the corrected Level 35 closeout discipline.

The final report may record the immutable production commit SHA.

It must not attempt to record:

- the SHA of the commit containing the report itself;
- a permanently current HEAD that must be updated every time the report is committed;
- its own follow-up documentary commit SHA inside itself if that requires another edit.

This task permits:

1. one coherent production commit; and
2. at most one separately identifiable documentary follow-up commit.

After the one documentary follow-up commit, do not edit and commit the report again merely because HEAD changed.

The final chat response is the correct place to report the terminal HEAD.

No third report-sync commit.

## Intended coherent production set

Determine exact paths from the actual candidate diff.

Include only legitimate milestone material such as:

- Pulsar typed-cargo generalization;
- Levels 36–38 selectors/configuration;
- Level 35→38 progression;
- terminal Level 38 / unsupported Level 39 boundary;
- Spike initialization/configuration;
- validator integration;
- relevant focused/regression tests;
- durable documentation;
- Levels 36–38 implementation prompts/reports including the historical blocked pair and authorized resume pair where required by current continuity policy;
- this closeout prompt;
- final closeout report in its appropriate pre-commit state.

Do not include unrelated:

- `.gitignore` modification unless independently justified and explicitly authorized;
- `.cursor/mcp.json`;
- workspace-normalization files;
- private scratchpad;
- ROM/MAME assets;
- screenshots/videos;
- TEMP/UserData;
- protected recording files;
- build output;
- caches;
- unrelated editor files;
- unrelated AI records.

If provenance is uncertain, exclude the file.

## Staged review

Before commit:

1. show every staged path;
2. review the staged diff;
3. verify coherent Levels 36–38 production provenance;
4. verify no unrelated files are staged;
5. run staged whitespace checks;
6. prove protected recordings/profiles remain unchanged.

Verify staged production contains:

- Levels 36–38;
- supply 31;
- seven-unit envelope;
- starting Spike height 20 / 5%;
- no Spikers;
- maxima Flippers/Tankers/Pulsars/Fuseballs = 3/2/3/5;
- homogeneous Flipper/Pulsar/Fuseball cargo;
- no mixed cargo;
- generic typed Pulsar identity/lifecycle;
- Tanker release geometry for Pulsar cargo;
- Pulsar maximum accounting;
- canonical Levels 4/5/6 presentation;
- repeated Flipper movement;
- cycle-2 palette;
- speed 3.09375;
- projectile speed/positive lead;
- progression through 38;
- Level 38 terminal;
- Level 39 unsupported.

If staging is ambiguous, STOP.

## Git authorization

This task explicitly authorizes:

- staging the coherent manually accepted Levels 36–38 milestone;
- one production closeout commit on `master`;
- pushing `master` to `origin/master`;
- independent read-only remote verification;
- at most one documentary follow-up commit.

Do not force-push.

Do not rewrite history.

Do not rebase or squash prior production history.

Do not create another production branch/worktree unless an unexpected verified safety condition makes current `master` unsafe and current project policy explicitly permits it.

If `master` is not safe, STOP rather than beginning another workspace restructuring exercise.

## Production commit

Suggested commit message:

`Complete accepted Levels 36-38 production`

Use one coherent production commit where practical.

After production commit:

1. capture immutable production commit SHA;
2. push to `origin/master`;
3. verify push;
4. independently verify remote production;
5. update final report once with:
- immutable production SHA/message;
- push result;
- remote verification result;
- remaining exclusions.

Then create at most one documentary follow-up commit.

Suggested message:

`Record Levels 36-38 final closeout`

Push once.

Do not edit and recommit the report afterward merely to record the documentary commit SHA or final HEAD.

## Independent remote verification

After production push, verify through available read-only GitHub/remote retrieval:

- production commit exists remotely;
- production SHA/message match;
- Levels 36–38 configurations/selectors exist;
- typed Pulsar cargo exists;
- Flipper/Fuseball cargo remains;
- homogeneous cargo only;
- Pulsar release/lifecycle implementation exists;
- supply 31;
- starting Spikes;
- no Spikers;
- maxima 3/2/3/5;
- canonical Level 4/5/6 presentation;
- repeated Flipper movement;
- cycle-2 palette;
- speed 3.09375;
- projectile speed/lead;
- progression 35→36→37→38;
- Level 38 terminal;
- Level 39 unsupported;
- durable documentation records Levels 1–38 accepted.

After the one documentary follow-up push, verify only that the documentary commit/report exists remotely.

Do not update the report again to record that second verification.

If GitHub retrieval is unavailable, state that accurately.

Do not substitute fetched `origin/master` for independent GitHub verification while calling it independent.

## Final local state

Report in the final chat response:

- branch;
- final local HEAD;
- fetched `origin/master`;
- ahead/behind;
- index state;
- tracked worktree;
- intentional excluded local material;
- production commit SHA;
- documentary commit SHA if used;
- push status.

The final chat response, not another commit, records terminal HEAD.

Do not falsely claim a fully clean workspace if unrelated existing files remain.

## Completion criteria

Complete only when:

- Level 36 manual acceptance is recorded;
- Level 37 manual acceptance is recorded;
- Level 38 manual acceptance is recorded;
- Levels 1–38 are accepted production;
- shared typed Pulsar cargo is durably recorded;
- Pulsar rarity remains correctly classified as unknown;
- supply 31 is preserved for 36–38;
- starting Spikes are preserved;
- no Spikers exist;
- maxima remain 3/2/3/5;
- canonical presentation owners are correct;
- repeated Flipper behavior is preserved;
- speed/projectile lead are preserved;
- progression reaches 38;
- Level 38 terminal;
- Level 39 unsupported;
- durable documentation is current;
- fresh final validation passes;
- protected assets remain unchanged;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- staging is coherent;
- production commit succeeds;
- production push succeeds;
- remote verification succeeds or is accurately reported unavailable;
- no more than one documentary follow-up commit is created;
- no self-referential report synchronization loop occurs;
- final repository state is reported in chat;
- unrelated local work remains preserved.

Then STOP.

Successful disposition:

`LEVELS 36–38 CLOSED — ACCEPTED PRODUCTION LEVELS 1–38`

TEMPEST-END-LEVEL36-38-FINAL-CLOSEOUT-20261205