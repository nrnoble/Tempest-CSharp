# Tempest Level 29 Bounded Configuration and Implementation

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, edits, tests, builds, or repository actions:

1. Locate the completion token near the end of this task.
2. Verify exactly one complete standalone token beginning with `TEMPEST-END-`.
3. VS Code/agent-generated reminders, tagged-file context, attachments, or other system/agent content appearing after the user's token do not invalidate it.
4. This check exists only to detect an incomplete/truncated user task.
5. If exactly one complete token cannot be verified, STOP before project/repository action.

---

# Task

Implement displayed Level 29 only.

Starting accepted checkpoint:

```
Accepted production: Levels 1–28
Terminal supported level: Level 28
Current candidate: none
Level 29+: unsupported
```

Levels 1–28 are frozen.

Level 29 is the sole candidate.

Level 30+ remains unsupported.

Use the established one-level workflow:

```
extract genuinely Level-29-specific configuration
→ implement
→ validate
→ manual handoff
→ STOP
```

Do not implement Level 30.

Do not perform broad architecture work.

Do not perform MAME runtime debugging.

Do not re-investigate behavior already accepted for the corresponding repeated tube.

---

# Current authority first

Read completely the current Level 28 final closeout report and current relevant sections of:

`TEMPEST-BEHAVIOR-SPEC.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

Use current durable authority before historical reports.

Do not use stale information.

Do not reintroduce methods already proven ineffective.

Historical reports may supply provenance only where current durable authority does not already answer the question.

---

# Levels 27–32 development strategy

Neal's controlling project strategy is:

> Fundamental enemy behavior is assumed stable unless manual gameplay demonstrates a concrete discrepancy.

For Levels 27–32:

- reuse accepted enemy fundamentals;
- Flipper behavior repeats corresponding Levels 11–16 behavior;
- presentation repeats the corresponding canonical first-cycle tube;
- manual gameplay is the final acceptance authority;
- investigate only concrete discrepancies actually observed.

Do not proactively search for new behavioral modes.

Do not attempt to prove whole-game invariance from ROM.

---

# Level 29 Flipper behavior is already decided

For Level 29:

```
Level 29 Flipper behavior
→ accepted Level 13 Flipper behavior
```

Neal has already verified this repeating pattern relationship.

Do not:

- research Level 29 Flipper movement in ROM;
- decode Level 29 Flipper movement P-code;
- reinterpret selector data;
- run MAME to study Flipper movement;
- create a Level-29-specific Flipper strategy;
- reopen accepted Level 13 behavior.

Use the existing accepted Level 13 semantic Flipper behavior.

If some current data source appears to conflict:

STOP and report the conflict.

Do not silently override Neal's verified repeated behavior.

---

# Level 29 presentation

Use:

```
Displayed Level 29
→ canonical presentation owner Level 13
```

Reuse the existing canonical presentation architecture.

Do not add Level-29-specific:

- geometry;
- projection;
- perspective;
- scale;
- vertical placement;
- model frame;
- calibration;
- ExitZoom correction.

Do not inspect or tune presentation through screenshots unless manual testing later identifies a concrete Level 29 discrepancy.

---

# Configuration-only investigation

Investigate only the Level-29-specific data required to instantiate the level in the existing architecture.

Where applicable determine:

- displayed/effective/internal level mapping;
- progression index;
- wave supply;
- physical enemy record envelope;
- ordinary-species eligibility;
- species minima/maxima;
- Tanker cargo composition;
- starting Spike state;
- Flipper/Tanker speed data;
- Spiker parameters;
- Pulsar parameters;
- Fuseball bounds/parameters;
- firing holdoff;
- enemy-shot capacity;
- palette/cycle;
- any other existing configuration field required by production.

Use project-local ROM/disassembly/data tables only as necessary for these configuration values.

Do not investigate new fundamental behavior.

---

# Manual evidence outranks stale Level 29 table interpretation

Level 28 established an important workflow precedent:

A configuration value derived earlier from table interpretation may still be corrected by Neal's direct MAME/manual verification.

Therefore:

- treat extracted Level 29 values as implementation evidence;
- do not treat them as immune to later manual correction;
- do not over-investigate a discrepancy solely to defend an earlier table interpretation.

If manual testing later finds one concrete value wrong, correct that value narrowly.

---

# Configuration sheet

Before production edits create a concise Level 29 configuration sheet in the implementation report:

```
Field
Level 29 value
Authority/source
Existing C# representation
Evidence classification
```

Use:

```
ROM-BACKED DATA
ACCEPTED REPEATED BEHAVIOR
PROJECT TRANSLATION
PROJECT DECISION
```

A changed numeric value does not imply new behavior.

If a genuinely required configuration field remains unknown:

STOP before implementation.

Do not guess.

Flipper behavior is not unknown.

---

# Existing actor behavior reuse

Reuse accepted behavior for:

- Flippers;
- Tankers;
- Tanker cargo;
- Spikers;
- Spikes;
- Pulsars;
- Fuseballs;
- Eggs/admission;
- firing;
- enemy projectile movement;
- collision;
- identity/ledger;
- Blaster death/reconstruction;
- completion;
- Super Zapper;
- rim lifecycle;
- rendering/presentation;
- Approach/ExitZoom;
- deterministic playback;
- global `--invincible`.

If a Level 29 configuration cannot be represented by existing accepted semantics:

STOP.

Do not invent a behavior class.

---

# Tanker/projectile translation

Preserve:

```
Effective Levels 1–20:
enemy projectile movement = 3

Effective Levels 21–32:
enemy projectile movement = 5
```

Level 29 automatically uses the accepted higher-level translation.

Do not:

- investigate Tanker/projectile runtime;
- run MAME debugger;
- revisit Level 20/21 evidence;
- tune Level 29 projectile speed;
- introduce per-level projectile values.

---

# Pulsar boundary

The broader Pulsar gameplay issue remains deferred until after Level 32 unless Neal explicitly reopens it.

Do not investigate Pulsar fundamentals.

Configure existing Level 29 Pulsar parameters only.

---

# Shared Level 11/27 visual discrepancy

Do not investigate the deferred Level 11/27 rim Flipper/Pulsar rendering issue.

Neal determined it is isolated to Levels 11 and 27 and is non-blocking.

Do not change entity rendering or presentation during Level 29.

If a similar issue is actually observed manually on Level 29 later, report it rather than preemptively changing rendering.

---

# `--invincible`

Preserve global:

`--invincible`

as DEVELOPMENT-ONLY.

Level 29 should inherit it automatically through supported-level handling.

No Level-29-specific implementation.

---

# Progression

Implement:

```
Level 28
→ ExitZoom
→ Level 29 Approach
→ Level 29 Playing
```

Advance only:

```
Level 28 no longer terminal
Level 29 terminal
Level 30+ unsupported
```

Do not otherwise alter accepted Level 28 behavior.

Support direct Level 29 startup through existing CLI mechanisms.

---

# Repository preflight

Before edits inspect:

- branch;
- HEAD;
- upstream;
- worktree;
- index/staging;
- relevant untracked project artifacts.

Confirm accepted Level 28 is the production baseline.

Be aware that prior Level 28 closeout left an intentionally excluded pre-existing `.github/copilot-instructions.md` modification.

Do not absorb unrelated pre-existing work into Level 29.

If provenance is ambiguous:

STOP.

---

# No architecture cleanup

Use existing production seams.

Do not:

- refactor actor-routing architecture;
- reorganize level configuration broadly;
- consolidate speed policies;
- redesign admissions;
- begin the post-Level-32 architecture experiment.

If Level 29 exposes technical debt, document it.

Do not solve unrelated architecture.

---

# Implementation

Implement only the configuration, support-boundary, progression, and tests required for Level 29.

Prefer the same production structure used successfully by Levels 27/28.

Do not add speculative abstractions for Levels 30–32.

---

# Early gates

Before broad validation prove:

- direct Level 29 startup;
- natural Level 28→29 progression;
- Level 29 terminal;
- Level 30 unsupported;
- canonical Level 13↔29 presentation reuse;
- accepted Level 13 Flipper behavior reuse;
- exact Level 29 supply;
- physical envelope;
- species eligibility and limits;
- Tanker cargo;
- starting Spike state;
- configured actor speeds;
- Spiker configuration;
- Pulsar configuration;
- Fuseball configuration;
- firing configuration;
- shared higher-level projectile speed;
- global `--invincible` support;
- completion/reconstruction compatibility.

---

# Flipper reuse test

Add focused coverage:

```
Level 29
→ accepted Level 13 Flipper semantic behavior
```

Do not add new P-code or movement-program research/tests.

The purpose is to lock the reused behavior, not prove it again.

---

# Presentation reuse test

Use the existing canonical presentation safeguard:

```
Level 13 ↔ Level 29
```

Do not adjust accepted Level 13 presentation.

---

# Frozen-level boundary

Levels 1–28 remain frozen.

The only authorized behavioral boundary change to Level 28 is:

```
terminal Level 28
→ natural progression to Level 29
```

Do not change Level 28:

- Fuseball 1–1 bounds;
- Flipper behavior;
- presentation;
- projectile translation;
- actor configuration;
- reconstruction;
- scoring/lives.

Any unrelated change is a regression.

---

# Fail-fast

STOP if:

- Level 29 requires genuinely new enemy behavior;
- required configuration data cannot be established;
- frozen levels regress;
- canonical presentation fails;
- integration requires broad architecture changes.

Do not automatically launch:

- Flipper ROM research;
- MAME runtime debugging;
- speed investigation;
- broad renderer investigation.

Report the blocker.

---

# Validation

Run:

1. Level 29 focused configuration/production tests;
2. Level 13→29 Flipper reuse;
3. Level 13↔29 canonical presentation;
4. Level 28→29 progression;
5. Level 29 terminal / Level 30 unsupported;
6. Tanker/projectile shared translation regression;
7. global `--invincible` Level 29 support;
8. relevant actor/completion/reconstruction regression;
9. frozen Levels 1–28 contracts;
10. Levels 1–16 campaign profile;
11. Level 17-origin protected recording;
12. full suite with bounded hang timeout;
13. fresh non-incremental Release build;
14. `git diff --check`.

Do not regenerate protected profile/recording assets.

Do not launch MAME.

Do not launch the game.

---

# Manual handoff

If automated validation passes provide:

```
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10
```

Natural transition:

```
dotnet run --project src\Tempest.Game -- --start-level 28 --lives 10
```

Observation mode:

```
dotnet run --project src\Tempest.Game -- --start-level 29 --lives 10 --invincible
```

Manual acceptance focus:

- canonical Level 13 presentation;
- correct Level 29 configuration;
- Level 28→29 transition;
- Level 13 Flipper behavior;
- natural Tanker cargo;
- existing Spiker/Pulsar/Fuseball fundamentals;
- Tanker shots lead Tankers;
- wave completes;
- Level 29 terminal;
- no regression Levels 1–28.

Manual acceptance remains pending.

---

# Process Audit

Create:

`AI-Logs/Process Audits/2026-12-02-level29-implementation-process-audit.md`

or actual execution date.

Keep the audit concise.

Answer:

```
Flipper ROM behavior re-investigated?
YES / NO

Accepted Level 13 behavior reused?
YES / NO

MAME debugging performed?
YES / NO

Tanker/projectile speed re-investigated?
YES / NO

Shared Level 11/27 rendering issue re-investigated?
YES / NO

New fundamental behavior inferred?
YES / NO

Stale/superseded authority used?
YES / NO

Work limited to Level-29-specific configuration?
YES / NO

Unrelated pre-existing worktree changes absorbed?
YES / NO
```

Classify unnecessary repeated investigations as:

`REDUNDANT REDISCOVERY`

Classify superseded methodology as:

`STALE METHOD REINTRODUCED`

---

# Process Audit summary

End with:

```
Knowledge reuse effectiveness:
GOOD / MIXED / POOR

Redundant rediscovery:
YES / NO

Stale method reintroduced:
YES / NO

Unauthorized behavior inference:
YES / NO

MAME debugging performed:
YES / NO

Scope drift:
YES / NO

Primary objective maintained:
YES / NO
```

Do not create Session Thoughts.

---

# Required artifacts

Use slug:

`bounded-level29-implementation`

Create:

- implementation prompt artifact;
- implementation report;
- Process Audit.

Report:

- starting accepted checkpoint;
- Level 29 configuration sheet;
- evidence classifications;
- Level 13 Flipper reuse;
- Level 13 presentation reuse;
- progression;
- enemy configuration;
- Tanker cargo;
- projectile translation reuse;
- frozen-level validation;
- deterministic validation;
- manual commands;
- `LEVEL 29 STABLE FOR MANUAL TESTING`

or:

- `LEVEL 29 IMPLEMENTATION NOT STABLE ENOUGH FOR MANUAL TESTING`.

Do not stage, commit, or push.

---

# Completion criteria

Complete only when:

- Level 29 production exists;
- Level 30 remains unsupported;
- accepted Level 13 Flipper behavior is reused;
- no Flipper ROM behavior research occurred;
- no new fundamental behavior was invented;
- canonical Level 13 presentation is reused;
- genuine Level-29 configuration is established;
- shared projectile translation is reused;
- Level 28→29 progression works;
- Level 29 terminal boundary works;
- Levels 1–28 remain exact except authorized progression;
- Level 28 Fuseball 1–1 remains exact;
- protected profile remains exact;
- protected recording remains exact;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- Process Audit confirms bounded knowledge reuse;
- manual acceptance remains pending;
- nothing staged/committed/pushed.

Then STOP.

TEMPEST-END-BOUNDED-LEVEL29-IMPLEMENTATION-COMPLETE