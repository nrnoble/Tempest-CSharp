READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

Before using tools, opening files, running commands, changing files, staging, committing, pushing, switching branches, or modifying worktrees:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete standalone token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code or agent-generated reminders, tagged-file information, attachment metadata, and other automatically appended context after the user’s token do not invalidate it.
4. This check exists only to detect an incomplete or truncated user task.
5. If exactly one complete token cannot be verified, STOP before any project or repository action and explain why.

# Tempest Level 35 Final Closeout and Production Push

## Task type

FINAL CLOSEOUT OF MANUALLY ACCEPTED LEVEL

## Manual acceptance

Neal reports:

`LEVEL 35 MANUAL GAMEPLAY ACCEPTANCE — PASS`

Neal observed:

- no new bugs;
- no regressions;
- Level 35 gameplay passed manual testing.

This acceptance applies to the complete candidate documented in:

`AI-Logs/Reports/2026-12-05-level35-bounded-production-implementation-report.md`

Do not require another manual gameplay run solely for closeout.

The objective is to document, validate, stage, commit, push, and independently verify the coherent accepted Level 35 production milestone.

Do not implement Level 36.

Do not perform new gameplay, ROM, arcade, MAME, speed, cargo, or presentation investigation.

Do not launch the interactive game.

Do not alter accepted gameplay during closeout.

## Active workspace and required instructions

The active production workspace must be:

`C:\Users\nrnob\source\repos\Tempest`

Before doing anything else, physically open and read the complete current repository file:

`.github/copilot-instructions.md`

Do not rely only on instructions supplied automatically in agent context.

Follow the repository instructions throughout this closeout.

Do not use `Tempest-bak`, preservation directories, stale historical worktrees, sibling repositories, or Neal’s private scratchpad as production authority.

## Required authority

Read completely:

- `AI-Logs/Reports/2026-12-05-level35-bounded-production-implementation-report.md`
- `AI-Logs/Prompts/2026-12-05-level35-bounded-production-implementation-prompt.md`
- `AI-Logs/Reports/2026-12-05-level34-final-closeout-report.md`
- current `TEMPEST-BEHAVIOR-SPEC.md`
- current `TEMPEST-DEVELOPMENT-NOTES.md`
- current extension-safety and architecture documentation relevant to the supported-level boundary;
- current Level 35 configuration, selector, progression, validator, typed-cargo, actor, presentation, palette, and test source.

Use current production source and superseding evidence.

Historical reports remain historical records. Do not rewrite them merely because later evidence superseded a conclusion.

Do not repeat Level 35 configuration extraction.

## Level 34 report-synchronization lesson

The Level 34 closeout created a report-only synchronization loop by repeatedly committing updates to a report’s embedded “current HEAD” SHA.

Do not repeat that mistake.

The Level 35 closeout may use:

1. one coherent production commit; and
2. at most one separately identifiable documentary follow-up commit, only if needed to record the production commit and push results.

The final report may record the immutable Level 35 production commit SHA.

The final report must not attempt to record:

- the SHA of the commit that contains the report itself;
- a permanently current repository HEAD;
- its own documentary follow-up commit SHA as a value that must be updated inside that same report.

Do not make another commit merely because committing the report changed HEAD.

After the one permitted documentary follow-up commit, stop committing.

The final chat response may report the actual final HEAD obtained after all commits and pushes, but that value must not trigger another report edit or commit.

## Repository preflight

Before documentation edits, validation, staging, or Git history changes:

1. Verify the workspace path.
2. Inspect:
- branch;
- HEAD;
- upstream;
- ahead/behind;
- complete tracked worktree diff;
- untracked files;
- staging/index state.
3. Perform a non-destructive fetch of remote refs if needed.
4. Verify local `master` and `origin/master`.
5. Confirm current production contains accepted Level 34.
6. Confirm the Level 35 candidate is based on the current production baseline.
7. Identify the exact Level 35 candidate source, tests, and related prompt/report files.
8. Identify all unrelated pre-existing local changes.

Known unrelated or separately scoped material may include:

- the pre-existing `.gitignore` modification;
- `.cursor/mcp.json`;
- workspace-normalization records;
- unrelated editor files;
- unrelated AI logs.

Preserve unrelated work exactly.

Do not:

- reset;
- clean;
- stash;
- discard;
- overwrite;
- force-push;
- rewrite history;
- rebase;
- squash previous Level 34 report-only commits;
- blindly invoke VS Code Sync Changes;
- stage unrelated files;
- create another clone, branch, or linked worktree without a verified safety requirement.

If local `master` and `origin/master` have diverged or substantive remote production work has appeared, STOP and report the exact relationship.

If the Level 35 candidate cannot be isolated cleanly, STOP rather than committing mixed provenance.

## Accepted production checkpoint

After successful closeout, record:

- accepted production: Levels 1–35;
- terminal supported level: Level 35;
- unsupported levels: Level 36+;
- Level 34 naturally progresses to Level 35;
- direct Level 35 startup is supported;
- Level 35 manual gameplay acceptance: PASS;
- no new bugs or regressions were observed manually.

Levels 1–34 remain frozen except for the already authorized Level 34 terminal-to-Level 35 progression boundary.

## Final Level 35 configuration

Verify the current candidate source and durably record:

- displayed level: 35;
- progression index: 34;
- effective gameplay parameter: 35 / `$23`;
- ordinary original supply: 27;
- physical/project envelope: 7;
- canonical presentation owner: Level 3;
- shape row: 2;
- board identity: 2;
- palette cycle: 2;
- starting Spikes: none;
- Spikers: none;
- Flippers: minimum 0, maximum 5;
- Tankers: minimum 1, maximum 2;
- Pulsars: minimum 1, maximum 3;
- Fuseballs: minimum 1, maximum 5;
- ordinary direct Flipper selection: disabled, if that remains the implemented Level 35 policy;
- Flipper movement: shared `EightAdvanceTurn` / `$0B`;
- Tanker cargo: exactly two homogeneous Flippers or exactly two homogeneous Fuseballs;
- Pulsar cargo: none;
- mixed cargo: none;
- practical Flipper/Tanker speed: 3.09375;
- enemy projectile speed: 5;
- positive Tanker projectile lead;
- shot holdoff: 20 ticks / raw `$14`;
- active enemy-shot slots: 3;
- Level 35 terminal;
- Level 36+ unsupported.

Use current candidate source for any additional accepted Level 35 values.

Do not redo interpretation or extraction during closeout.

## Evidence classifications

Record evidence accurately.

ARCADE-OBSERVED / SUPPLIED BY NEAL:

- maximum Tankers 2;
- no starting Spikes;
- no Spikers;
- maximum Fuseballs 5;
- maximum Pulsars 3;
- practical enemy speed equivalent to accepted Level 34;
- no manually detectable new fundamental gameplay difference from Level 34;
- Level 35 manual gameplay acceptance;
- no new bugs or regressions observed.

ROM-BACKED DATA:

- effective Level identity `$23`;
- ordinary supply 27;
- shape mapping;
- applicable Level 35 parameter and cargo rows established during bounded implementation.

ACCEPTED REPEATED BEHAVIOR:

- canonical Level 3 presentation;
- Level 3/19/35 repeated-shape ownership;
- shared `EightAdvanceTurn` / `$0B` Flipper semantics;
- existing enemy fundamentals.

PROJECT TRANSLATION:

- seven-unit physical/project envelope;
- practical Flipper/Tanker speed 3.09375;
- projectile speed 5;
- typed cargo lifecycle;
- canonical presentation reuse;
- cycle-2 palette.

PROJECT DECISION:

- variable admission is not represented as a brittle fixed whole-wave sequence;
- exact random weighting remains intentionally unspecified where not established.

Keep these categories distinct.

## Canonical presentation, palette, and Flipper behavior

Preserve:

- canonical Level 3 geometry and presentation;
- existing Level 3 projection, calibration, lane geometry, entity registration, and ExitZoom behavior;
- Level 3/19/35 repeated-shape ownership;
- cycle-2 palette ownership for Levels 33–48;
- shared `EightAdvanceTurn` / `$0B` Flipper movement and rim handoff;
- independence of presentation owner, palette cycle, gameplay policy, and cargo policy.

Do not add or tune Level-35-specific presentation constants.

Do not change accepted Level 3 or Level 19 behavior.

Do not inspect screenshots, images, videos, or frames.

Do not recover raw palette bytes.

## Typed Tanker cargo

Preserve the accepted shared typed-cargo architecture.

Valid Level 35 Tanker cargo:

- Flipper + Flipper; or
- Fuseball + Fuseball.

Preserve:

- exactly two cargo identities per Tanker;
- owning original/Tanker identity;
- child ordinal;
- cargo species;
- lifecycle state;
- latent ownership;
- release;
- pending activation;
- active materialization;
- destruction;
- Super Zapper and stillborn handling;
- death reconstruction;
- re-entry;
- terminal resolution.

Flipper cargo uses the existing Flipper actor.

Fuseball cargo uses the existing Fuseball actor.

Preserve cargo participation in existing species-availability accounting.

Preserve the existing Fuseball-carrying Tanker center marker through typed-cargo presentation.

Do not introduce:

- Pulsar cargo;
- mixed cargo;
- new cargo species;
- Level-35-specific Fuseball behavior;
- Level-35-specific reconstruction;
- a separate Tanker gameplay actor.

Do not expand cargo architecture during closeout.

## Progression and validator

Preserve:

`Level 34 → ExitZoom → Level 35 Approach → Level 35 Playing`

After closeout:

- Levels 1–35 are accepted production;
- Level 35 is terminal;
- Level 36+ remains unsupported.

Preserve direct Level 35 startup through established production mechanisms.

Preserve `LevelPolicyValidator` integration so it reports or derives:

- displayed/effective identity;
- progression index;
- Level 35 wave policy;
- supply 27;
- physical envelope;
- species bounds;
- no Spikes or Spikers;
- typed Flipper/Fuseball cargo;
- canonical Level 3 presentation owner;
- shape row 2;
- palette cycle 2;
- shared Flipper program;
- firing and shot capacity;
- practical speed;
- projectile speed and positive lead;
- reconstruction capability;
- terminal Level 35;
- unsupported Level 36.

Do not redesign the validator.

## Durable documentation

Update current durable authorities concisely.

### `TEMPEST-DEVELOPMENT-NOTES.md`

Record:

- Levels 1–35 accepted production;
- Level 35 manual acceptance;
- no new bugs or regressions observed;
- ordinary supply 27;
- canonical Level 3 presentation reuse;
- cycle-2 palette;
- no Spikes or Spikers;
- Tanker/Pulsar/Fuseball maxima 2/3/5;
- shared `EightAdvanceTurn` Flipper behavior;
- homogeneous typed Flipper/Fuseball Tanker cargo;
- practical speed 3.09375;
- projectile speed 5 and positive lead;
- Level 34-to-Level 35 progression;
- Level 35 terminal;
- Level 36+ unsupported.

### `TEMPEST-BEHAVIOR-SPEC.md`

Record the durable accepted Level 35 behavior and evidence classifications.

Keep implementation chronology out of the behavior specification.

Do not rewrite historical reports.

Update extension-safety documentation only where the future unsupported boundary must move from Level 35+ to Level 36+. Keep that change narrow.

## Final validation

Run a fresh bounded closeout ladder against the complete accepted Level 35 candidate.

At minimum run:

1. Level 35 production/configuration tests.
2. Level 35 selector ownership and admission tests.
3. supply 27 and physical-envelope checks.
4. no-Spike and no-Spiker checks.
5. Tanker/Pulsar/Fuseball bounds.
6. homogeneous typed Flipper/Fuseball cargo tests.
7. no Pulsar or mixed cargo tests.
8. typed cargo identity, release, materialization, reconstruction, re-entry, destruction, and Super Zapper regressions.
9. species-availability accounting.
10. Fuseball Tanker marker presentation contract.
11. canonical Level 3/19/35 presentation reuse.
12. shared repeated `EightAdvanceTurn` Flipper behavior.
13. cycle-2 palette resolution.
14. practical speed, projectile speed, and positive Tanker lead.
15. firing holdoff and enemy-shot capacity.
16. Level 34-to-Level 35 progression.
17. direct Level 35 startup forms.
18. Level 35 terminal and Level 36 unsupported.
19. `LevelPolicyValidatorTests`.
20. relevant accepted Levels 1–34 selector, cargo, lifecycle, progression, presentation, and reconstruction regressions.
21. protected Levels 1–16 campaign profile.
22. protected Level 17-origin playback through the established bounded headless route.
23. complete solution suite with bounded hang timeout.
24. fresh clean non-incremental Release build.
25. `git diff --check`.
26. complete pre-staging status and diff review.

Do not regenerate or modify protected profiles or recordings.

Do not inspect recording contents visually.

Canceled, timed-out, stalled, hung, security-blocked, invalid, or incomplete work is not a pass.

If an accepted gameplay gate fails, STOP.

Do not patch gameplay during closeout.

## No interactive launch

Do not launch the interactive game.

Neal has already manually accepted Level 35.

Do not launch MAME.

If final validation reveals a new gameplay defect, stop and report it rather than correcting gameplay in this closeout task.

## AI continuity artifacts

Preserve this closeout prompt as:

`AI-Logs/Prompts/2026-12-05-level35-final-closeout-prompt.md`

Create and maintain:

`AI-Logs/Reports/2026-12-05-level35-final-closeout-report.md`

If the actual execution date differs, use that date consistently and report both paths.

The report must include:

- task classification and objective;
- starting repository and Git state;
- authorities read;
- Level 35 manual acceptance;
- no-new-bug/no-regression result;
- final configuration;
- evidence classifications;
- canonical presentation and palette reuse;
- repeated Flipper behavior;
- typed cargo;
- progression;
- validator integration;
- durable documentation changes;
- final validation;
- staged inventory;
- excluded unrelated files;
- immutable Level 35 production commit SHA and message once known;
- production push result;
- independent remote verification result;
- Level 36 unsupported;
- remaining intentional local changes.

The report must not attempt to identify the SHA of the commit containing the report itself.

The report must not contain a “current final HEAD” field that requires another commit whenever HEAD changes.

Do not create a Process Audit or Session Thoughts unless the current repository instructions explicitly require one.

## Intended coherent production set

Determine the exact inventory from the actual diff, but expect the Level 35 milestone to include as applicable:

- Level 35 production configuration;
- Level 35 selector;
- Level 34-to-Level 35 progression;
- Level 35 terminal and Level 36 unsupported boundary;
- narrow shared runtime dispatch changes;
- `LevelPolicyValidator` update;
- Level 35 tests;
- updated existing boundary/regression tests;
- durable behavior and development documentation;
- narrow extension-safety boundary update;
- Level 35 implementation prompt/report pair;
- this final-closeout prompt.

The final closeout report may be included in the production commit in its pre-commit factual state, then updated once in the one permitted documentary follow-up commit.

Do not include unrelated workspace-normalization material.

Do not include:

- `.cursor/mcp.json`;
- private scratchpad material;
- ROM or MAME assets;
- screenshots;
- videos;
- TEMP or UserData content;
- protected recordings;
- build output;
- caches;
- unrelated editor files;
- backup material;
- unrelated AI records;
- Level 34 report-only synchronization corrections beyond their existing committed history.

Handle the pre-existing `.gitignore` modification by provenance:

- include it only if independently justified, explicitly reviewed, and authorized by current repository policy;
- otherwise preserve it unstaged and report it as unrelated local work.

If provenance is uncertain, exclude it.

## Staged review

Before committing:

1. Show every staged path.
2. Review the staged diff.
3. Verify that staged content represents one coherent Level 35 milestone.
4. Verify that no unrelated path is staged.
5. Run staged whitespace checks where applicable.
6. Confirm protected recordings and profiles remain unchanged.
7. Confirm no ROM, MAME, TEMP, UserData, editor configuration, private, backup, or cache material is staged.

The staged candidate must preserve:

- supply 27;
- no Spikes;
- no Spikers;
- Tanker maximum 2;
- Pulsar maximum 3;
- Fuseball maximum 5;
- homogeneous Flipper/Fuseball cargo only;
- no Pulsar cargo;
- no mixed cargo;
- shared typed-cargo lifecycle;
- canonical Level 3 presentation;
- cycle-2 palette;
- `EightAdvanceTurn` Flipper behavior;
- speed 3.09375;
- projectile speed 5;
- positive Tanker lead;
- Level 34-to-Level 35 progression;
- Level 35 terminal;
- Level 36 unsupported.

If staged inventory or provenance is uncertain, STOP.

## Git authorization

This task explicitly authorizes:

- staging the coherent accepted Level 35 milestone;
- one production closeout commit on `master`;
- pushing `master` to `origin/master`;
- independent read-only remote verification;
- at most one separately identifiable documentary follow-up commit.

Do not stage, commit, or push unrelated work.

Do not force-push.

Do not rewrite history.

Do not rebase or squash the existing Level 34 report-only commits.

Do not create a separate Level 35 branch or linked worktree unless an unexpected verified safety condition makes direct `master` closeout impossible and current repository policy explicitly permits it.

If current `master` is not a safe production base, STOP rather than beginning another workspace restructuring exercise.

## Production commit

Suggested production commit message:

`Complete accepted Level 35 production`

Use one coherent production commit for the accepted Level 35 source, tests, durable documentation, and legitimate AI continuity artifacts.

After the production commit:

1. capture its immutable SHA;
2. push `master` to `origin/master`;
3. verify the push;
4. perform independent read-only remote verification;
5. update the final report once with:
- the immutable production commit SHA;
- production commit message;
- push result;
- remote verification result;
- any remaining local exclusions.

Then create at most one documentary follow-up commit.

Suggested documentary follow-up message:

`Record Level 35 final closeout`

Push that documentary commit once.

Do not edit the report again merely to record the documentary commit’s SHA or the new final HEAD.

Do not create a third commit.

## Push

Push:

`master → origin/master`

Do not overwrite remote history.

If the production push fails, STOP and report the exact command and failure.

If the documentary follow-up push fails, STOP and report the exact command and failure.

Do not claim remote success based only on a local commit.

## Independent remote verification

After the production push, verify through an available read-only GitHub or direct remote path:

- remote `master` contains the Level 35 production commit;
- production SHA and message match;
- Level 35 configuration exists remotely;
- Level 35 selector exists remotely;
- supply is 27;
- no Spikes or Spikers;
- Tanker/Pulsar/Fuseball maxima are 2/3/5;
- homogeneous Flipper/Fuseball cargo is configured;
- no Pulsar or mixed cargo exists;
- canonical Level 3 presentation reuse exists;
- cycle-2 palette support includes Level 35;
- shared `EightAdvanceTurn` movement is selected;
- speed 3.09375 is preserved;
- projectile speed 5 and positive lead are protected;
- Level 34 progresses to Level 35;
- Level 35 is terminal;
- Level 36 is unsupported;
- durable documentation records accepted Levels 1–35.

After the single documentary follow-up push, verify only that the documentary commit and report exist remotely.

Do not update and recommit the report to record that verification.

If independent GitHub verification is unavailable, state the exact limitation. Do not substitute a claim of independent verification based only on fetched `origin/master`.

## Final local state

After all permitted commits and pushes, capture for the final chat response:

- branch;
- actual final local HEAD;
- actual fetched `origin/master`;
- ahead/behind;
- index/staging state;
- tracked worktree status;
- remaining intentional modified/untracked files;
- exact excluded files;
- production commit SHA;
- documentary follow-up commit SHA, if one was used;
- push status.

Do not put the documentary commit SHA or final HEAD into the committed report if doing so would require another report edit.

The final chat response, not another commit, is the correct place to state the terminal repository HEAD.

Do not falsely claim the workspace is entirely clean if unrelated normalization or editor files remain.

## Completion criteria

Complete only when:

- Level 35 manual acceptance is durably recorded;
- no new bugs or regressions are recorded;
- Levels 1–35 are accepted production;
- supply 27 is preserved;
- no Spikes or Spikers exist;
- Tanker/Pulsar/Fuseball maxima remain 2/3/5;
- canonical Level 3 presentation is preserved;
- cycle-2 palette is preserved;
- shared `EightAdvanceTurn` Flipper behavior is preserved;
- homogeneous Flipper/Fuseball Tanker cargo is preserved;
- no Pulsar or mixed cargo exists;
- typed cargo identity and lifecycle remain correct;
- speed 3.09375 is preserved;
- projectile speed 5 and positive Tanker lead are preserved;
- Level 34-to-Level 35 progression works;
- Level 35 is terminal;
- Level 36+ remains unsupported;
- durable authorities are current;
- fresh closeout validation passes;
- protected assets remain unchanged;
- the full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- staged inventory is coherent;
- production commit succeeds;
- production push succeeds;
- remote production verification succeeds or is accurately reported unavailable;
- no more than one documentary follow-up commit is created;
- no report synchronization loop occurs;
- final local and remote state is reported in chat;
- unrelated local work remains preserved.

Then STOP.

Successful final disposition:

`LEVEL 35 CLOSED — ACCEPTED PRODUCTION LEVELS 1–35`

TEMPEST-END-LEVEL35-FINAL-CLOSEOUT-20261205