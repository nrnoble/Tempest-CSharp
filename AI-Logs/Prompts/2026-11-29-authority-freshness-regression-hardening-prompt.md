# Tempest Authority, Freshness, Accepted-Behavior Firewall, and Regression-Prevention Hardening Milestone

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, staging, commits, pushes, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the `TEMPEST-END-` prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, or other system-generated context after the user's completion token do not invalidate it.
5. This check exists only to detect an incomplete or truncated user task.
6. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

The unique completion token is the final standalone line below.

---

# Task

Perform a bounded **documentation/process hardening milestone** for the Tempest project.

The objective is to reduce repeated regressions caused by:

- stale historical information;
- superseded candidate assumptions;
- dormant ROM data being treated as active behavior;
- newly discovered ROM mechanisms being generalized too broadly;
- accepted earlier behavior being silently reinterpreted;
- candidate tests being allowed to redefine accepted contracts;
- obsolete prompt conventions being reused;
- shared-code changes escaping into already accepted levels;
- historical AI-Logs being mistaken for current authority;
- new-level work rewriting earlier accepted behavior without explicit authorization.

This milestone must strengthen the durable project rules before Level 20 maximum-height work resumes.

This is primarily a documentation/process task.

Do not change gameplay or presentation behavior.

Do not resume the Level 20 Spiker maximum-height implementation.

Do not implement Level 21+.

Do not stage, commit, or push in this task unless explicitly stated otherwise below.

---

# Immediate project state

The rejected broad Spiker lifecycle candidate has been successfully rolled back.

Read completely:

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

Current expected state:

- accepted Levels 1–19 behavior restored;
- exact Levels 1–16 recording result restored;
- Level 20 remains an uncommitted candidate;
- Level 20 Spiker eligibility is corrected;
- Level 20 Spiker `$D0` active speed interpretation is corrected;
- Level 20 host speed remains `1.5f`;
- Level 20 Spikers move and are normally destroyable;
- rejected global maximum-height/hop lifecycle has been removed;
- Level 20 maximum-height/retreat issue remains deliberately unresolved;
- Level 21+ remains unsupported.

Do not alter that behavior.

---

# Required durable authorities

Read completely:

`.github/copilot-instructions.md`

`TEMPEST-DEVELOPMENT-NOTES.md`

`TEMPEST-BEHAVIOR-SPEC.md`

Read recent reports necessary to understand why this milestone exists:

`AI-Logs/Reports/2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`

`AI-Logs/Reports/2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`

`AI-Logs/Reports/2026-11-28-level20-generic-spiker-correction-report.md`

`AI-Logs/Reports/2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`

Also review the accepted Level 19/18/17 closeouts and earlier architecture-audit conclusions as needed.

Do not reopen their implementation work.

---

# Fundamental project objective

Add durable guidance clearly stating:

> The objective of the Tempest project is to reproduce the gameplay, presentation, state transitions, timing relationships, enemy behavior, level behavior, and other meaningful observable semantics of the Atari arcade game to Neal's accepted fidelity standard.

The Atari ROM/disassembly is the primary engineering authority for establishing what the arcade game does when direct arcade observation does not establish otherwise.

However:

> The C# implementation is not required to reproduce the Atari 6502 program's internal data structures, table layouts, memory organization, byte packing, control-flow style, code reuse, or hardware-driven implementation constraints.

The original game was implemented for an 8-bit 6502-era architecture with severe memory, storage, CPU, and hardware constraints.

Those implementation choices are evidence for understanding behavior, not mandatory C# architecture.

---

# ROM semantic authority versus implementation architecture

Add a durable principle equivalent to:

## Preserve ROM semantics, not unnecessary 6502 implementation constraints

When ROM analysis establishes behavior, translate the **semantic result** into maintainable modern C#.

Examples:

ROM may reveal:

- feature eligibility;
- species population;
- movement program;
- speed relationship;
- firing rule;
- threshold;
- state transition;
- lane selection;
- lifecycle state;
- timing relation;
- palette role;
- projection behavior;
- completion condition.

C# should reproduce those semantics faithfully.

C# does not need to reproduce:

- ROM table chunking;
- address adjacency;
- byte overlay tricks;
- implicit memory aliases;
- 6502 instruction sequence;
- P-code encoding;
- fixed table reuse caused only by ROM size;
- bit packing that has no behavioral meaning;
- awkward branching caused by assembly constraints;
- modulo/table tricks used only to save memory;
- hardware-register organization;
- exact internal representation when a clearer C# representation is behaviorally equivalent.

Prefer:

- typed configuration;
- enums;
- semantic properties;
- reusable strategy objects/logic;
- clear actor state;
- maintainable collections;
- pure translation helpers;
- explicit lifecycle transitions;
- modern tests.

Do not impose artificial Atari hardware limitations on C#.

---

# Behavior versus storage representation

Add a durable rule:

> A ROM table is evidence, not automatically a C# schema.

Before translating a ROM table into production C#:

1. determine what behavior the table controls;
2. determine when its entry is active;
3. distinguish active values from dormant values;
4. trace the ROM consumer;
5. identify meaningful semantic fields;
6. represent those semantics cleanly in C#.

Do not copy a ROM table simply because it exists.

Do not assume two ROM values sharing table storage mean they should share one C# abstraction.

Do not assume repeated ROM data indicates identical behavior without tracing the consumer.

---

# Eligibility before parameters — strengthen

Preserve and strengthen the existing rule:

1. establish feature/enemy eligibility;
2. only then inspect active parameter values;
3. trace how the ROM consumes them;
4. translate the resulting semantics into C#.

A parameter found on an ineligible level is **dormant evidence**.

Dormant evidence must not be used to infer active gameplay on another level unless the ROM control flow proves that relationship.

Record the Level 17→20 Spiker-speed mistake as the motivating example without rewriting historical reports.

---

# Shared fundamental behavior versus level-specific configuration

Add a durable rule reflecting Neal's clarification:

> Enemy species share their fundamental identity and actions, while individual levels may select different ROM-backed quantities, speeds, movement parameters, firing parameters, boundaries, timing, routes, and other behavior configuration.

Examples:

- Flippers fundamentally flip.
- Pulsars fundamentally pulse.
- Spikers fundamentally travel along the tube and interact with Spike lanes.
- Tankers fundamentally carry/release cargo where configured.

But:

- every level need not have identical Flipper route;
- every level need not have identical Spiker maximum;
- every level need not have identical speed;
- every level need not have identical firing;
- every level need not have identical counts;
- every level need not have identical movement envelope.

A shared actor implementation must not be mistaken for a globally identical effective configuration.

Use configuration/strategies to preserve legitimate level differences.

---

# Atari mechanism does not imply globally identical C# behavior

Add:

> Discovering that multiple arcade levels use the same ROM routine does not prove those levels have identical effective behavior.

The routine may consume:

- different table values;
- different state;
- different starting geometry;
- different difficulty;
- different eligibility;
- different counters;
- different prior state;
- different movement programs.

Before applying a newly understood ROM mechanism globally:

1. identify all inputs affecting its result;
2. identify every accepted level using the candidate shared C# path;
3. determine whether effective output would change;
4. treat any change to accepted behavior as a compatibility conflict.

Do not generalize from one level merely because the ROM reuses code.

---

# Accepted-behavior compatibility firewall

Add a strong durable rule:

> Manually accepted earlier-level behavior is frozen compatibility behavior unless the current task explicitly authorizes changing that specific behavior.

For a task implementing/fixing Level N:

```
Levels 1 through N-1
= FROZEN COMPATIBILITY ZONE
```

unless the task explicitly names an earlier behavior as authorized scope.

Shared code may be modified, but its effective behavior inside the frozen zone must remain unchanged.

If a proposed shared change alters observable or deterministic behavior in an accepted earlier level:

STOP.

Do not reinterpret the earlier acceptance as stale.

Do not rewrite tests to accommodate the change.

Report:

- affected level;
- accepted behavior;
- proposed new behavior;
- evidence causing the conflict;
- whether ROM evidence suggests an older defect;
- required user authorization before reopening it.

---

# ROM conflict with accepted C# behavior

Clarify authority carefully:

The ROM remains primary authority for arcade behavior.

However:

> New ROM evidence does not itself grant permission to rewrite previously manually accepted C# behavior during a later-level task.

If new ROM evidence indicates an accepted earlier implementation may be inaccurate:

1. report the discrepancy;
2. classify it as a possible earlier-level fidelity defect;
3. preserve existing accepted behavior;
4. STOP if the proposed current task requires changing it;
5. wait for Neal to authorize reopening that earlier behavior as a separate milestone.

This protects development scope without demoting ROM authority.

---

# Current authority hierarchy

Add/update a durable authority hierarchy.

For current project state/process:

1. explicit current user task authorization;
2. current production source/worktree at task start;
3. current `.github/copilot-instructions.md`;
4. `TEMPEST-BEHAVIOR-SPEC.md`;
5. `TEMPEST-DEVELOPMENT-NOTES.md`;
6. latest accepted/manual closeout for the affected milestone;
7. later corrective reports explicitly superseding earlier findings;
8. earlier AI reports/prompts as historical provenance;
9. secondary reference implementation where permitted.

For determining arcade behavior:

1. direct accepted arcade/MAME observation from Neal where established;
2. Atari ROM/disassembly evidence, subject to explicit conflict handling;
3. accepted project translations where exact arcade implementation cannot map directly;
4. secondary reference implementations only where allowed.

If durable documents disagree with current source or a later corrective report, identify the disagreement rather than silently choosing stale information.

Preserve the existing project-specific authority model where it already states ROM versus direct arcade observation precedence; reconcile wording rather than creating contradictory hierarchies.

---

# Historical AI-Logs are provenance

Add:

> `AI-Logs/Prompts` and `AI-Logs/Reports` are historical/provenance artifacts, not automatically current project authority.

Before reusing a conclusion from a historical AI-Log:

1. identify its milestone/date;
2. determine whether it describes investigation, candidate, rejected candidate, accepted implementation, or closeout;
3. search for later corrective reports;
4. check current source;
5. check durable documents;
6. classify the finding:
- CURRENT;
- SUPERSEDED;
- REJECTED;
- DORMANT;
- DEFERRED;
- HISTORICAL ONLY;
- UNRESOLVED.

If classification is unclear and the finding affects production behavior:

STOP rather than reuse it.

---

# Rejected candidate rule

Add:

> A rejected candidate must never become future implementation authority merely because its report remains in AI-Logs.

Rejected reports remain historical evidence of what was tried and why it failed.

Future tasks may use them to avoid repeating mistakes, but must not copy rejected:

- constants;
- lifecycle decisions;
- level policies;
- presentation branches;
- tests;
- token conventions;
- architecture assumptions.

Use the rollback/corrective report as the current authority.

---

# Supersedes metadata convention

Define a convention for future corrective reports.

Corrective reports should include near the top:

```
Supersedes:
- <report>
  - <specific finding only>

Does not supersede:
- <other findings still valid>
```

Do not edit historical reports solely to retrofit this.

Apply the convention prospectively.

A correction may supersede one conclusion without invalidating an entire earlier investigation.

---

# Current accepted/candidate checkpoint

Add a concise maintained section near the top of:

`TEMPEST-DEVELOPMENT-NOTES.md`

Use a clear title such as:

`CURRENT PROJECT CHECKPOINT`

Keep it short.

It should record current state only, not historical narrative.

At this milestone, it should state approximately:

- accepted production foundation: Levels 1–19;
- current candidate: Level 20;
- Level 20 presentation/configuration: candidate;
- Level 20 Spiker eligibility: corrected;
- Level 20 Spiker active speed: `$D0` / project translation `1.5f`;
- Level 20 ordinary Spiker destroyability: corrected;
- Level 20 maximum-height/retreat behavior: unresolved;
- rejected broad shared maximum-height lifecycle: rolled back;
- Levels 1–16 recording exact accepted result restored;
- Level 20 manual acceptance: pending;
- Level 21+: unsupported;
- canonical completion-token prefix: `TEMPEST-END-`.

Do not turn this section into another diary.

Future closeouts/corrections must maintain it.

---

# Accepted-contract tests

Introduce a durable test-authority concept:

## Accepted-contract tests

Tests protecting manually accepted earlier behavior are **frozen by default**.

During a new-level task:

- do not rewrite an accepted-contract test merely because a new implementation disagrees with it;
- treat the disagreement as a regression/conflict;
- STOP unless the current task explicitly authorizes changing that earlier accepted behavior.

## ROM-mechanics tests

Tests establishing ROM mechanics may evolve when evidence improves.

They do not automatically authorize production behavior changes in accepted levels.

## Candidate tests

Tests for the currently unaccepted milestone may evolve freely within scope.

Document this classification concept.

Do not require immediate renaming of the entire existing test suite.

Apply the rule semantically and prospectively.

---

# Test-rewrite safety rule

Add:

> When changing shared production code for a new level, an existing earlier-level test failure is evidence of a possible regression, not an instruction to update the test.

Before modifying such a test:

1. identify whether it protects accepted behavior;
2. determine whether current scope authorizes changing that behavior;
3. if not, preserve the test and STOP;
4. if the test itself is proven stale, document evidence and obtain explicit authorization where manual acceptance is involved.

Do not make the implementation and tests self-consistent by rewriting both sides without independent evidence.

---

# Regression gates earlier in the workflow

Add:

For changes to shared actor lifecycles, identity, movement, firing, presentation, progression, collision, or other cross-level systems:

1. make the smallest change;
2. run focused affected tests;
3. run deterministic earlier-level regression probes;
4. run the appropriate accepted gameplay recording early;
5. only then continue broad implementation/full-suite work.

Do not wait until the end to discover that a shared change broke the accepted campaign.

For changes affecting Levels 1–16 gameplay:

`TEMP/GameplayRecordings/lvl1-16.json`

is a high-priority early gate.

Recording files remain local/protected and are not committed unless explicitly authorized.

---

# Deterministic recording authority

Clarify:

> A deterministic recording is an independent regression oracle for the behavior it actually exercises.

Do not automatically rewrite expected recording outcomes when a candidate changes simulation behavior.

First classify the divergence:

- expected progression change;
- explicitly authorized behavior correction;
- unintended regression;
- unresolved.

If an accepted earlier-level recording changes during a later-level task without explicit authorization:

STOP.

Do not create playback-only compatibility hacks.

---

# Fundamental-cause regression rule

Add:

> A correction is incomplete if it only patches the newly observed level while leaving the same generic failure mechanism active elsewhere.

For every bug:

1. identify the first incorrect assumption or decision;
2. determine whether it is:
- level-specific data/configuration;
- project translation;
- generic architecture defect;
- stale evidence;
- test-oracle defect;
3. fix the highest safe layer authorized by scope;
4. preserve frozen accepted behavior;
5. add a test for the failure mechanism;
6. do not generalize farther than evidence permits.

A generic defect does not imply identical constants/behavior across every level.

---

# Contradiction-is-signal rule

Add:

> When ROM interpretation, current implementation, accepted manual behavior, tests, or recordings contradict one another, treat the contradiction as evidence requiring resolution.

Do not assume the oldest source is stale.

Do not assume the newest interpretation is automatically superior.

Do not “clean up” the contradiction by rewriting accepted tests or code.

Classify the conflict and STOP when required.

---

# Prompt mechanical preflight

Add a standard preflight requirement for substantial Tempest prompts.

Before acting on a substantial prompt, verify:

- exactly one complete standalone `TEMPEST-END-...` token;
- header/token prefix agreement;
- current task level/milestone;
- read-only versus implementation scope;
- manual-testing boundary;
- commit/push authorization;
- Level N versus N+1 boundary;
- accepted frozen-level range;
- named AI-Log prompt/report paths;
- no obsolete token convention;
- no conflicting instructions caused by appended context.

This is in addition to the existing fail-closed token check.

Do not create a second incompatible token rule.

Canonical token prefix is:

`TEMPEST-END-`

---

# Irrelevant context / personal scratchpad protection

Strengthen the existing rule for:

`TEMP/myNotes.md`

and equivalent personal scratchpads.

They are not project authority.

If an editor selection or attached context contains personal scratchpad material that conflicts with or distracts from an explicit Tempest task:

- ignore the scratchpad unless the current user task explicitly authorizes its use;
- do not ask what to do with the scratchpad selection instead of executing the actual task;
- explicit user task instructions take precedence.

Do not inspect unrelated scratchpad content proactively.

---

# Freshness preflight before implementation

Before substantial production implementation:

1. record current HEAD/worktree;
2. read current instructions;
3. read current checkpoint;
4. read behavior spec relevant to the subsystem;
5. identify latest accepted closeout;
6. identify later corrective/rejected reports;
7. inspect current production source;
8. identify historical findings intended for reuse;
9. classify each as current/superseded/rejected/dormant/deferred/unresolved;
10. list frozen accepted levels potentially affected by shared changes.

If authority cannot be established:

STOP.

Do not implement from uncertain historical evidence.

---

# Shared-code blast-radius preflight

Before changing a shared actor/lifecycle:

1. identify every currently supported level using the code;
2. identify accepted-contract tests;
3. identify recordings exercising it;
4. identify legitimate level-specific inputs;
5. predict whether effective behavior changes for frozen levels.

If effective behavior should change anywhere outside authorized scope:

STOP before editing.

Do not rely on full-suite tests alone.

---

# Scope principle for new levels

For implementation of Level N:

- Level N is authorized candidate scope.
- Levels 1 through N-1 are frozen unless expressly reopened.
- Level N+1 and later remain unsupported unless explicitly included.
- Generic source changes are allowed only when frozen-level effective behavior remains compatible.

This rule should appear prominently in development instructions.

---

# Validation philosophy

Add durable guidance:

Automated tests prove implementation properties.

ROM analysis proves source behavior and parameter semantics.

Deterministic recordings prove repeatable integrated simulation behavior.

Neal's manual gameplay remains final authority for perceptual arcade fidelity and playability.

None substitutes completely for another.

A full green test suite does not override a failed accepted recording or failed manual gameplay test.

---

# Maintainability and modern C# architecture

Add durable guidance:

> Prefer maintainable C# abstractions over literal 6502 structural imitation.

When behavior can be reproduced equivalently, prefer:

- semantic configuration;
- typed values;
- explicit state;
- clear strategies;
- reusable helpers;
- meaningful naming;
- centralized validation;
- maintainable collections;
- tests tied to behavior.

Do not preserve Atari internal structure merely for historical resemblance.

Do preserve behaviorally meaningful distinctions.

Avoid over-generalization.

A cleaner C# design is preferred when it reproduces the arcade behavior and remains understandable years later.

---

# Documentation changes only

This milestone may modify:

- `.github/copilot-instructions.md`;
- `TEMPEST-DEVELOPMENT-NOTES.md`;
- `TEMPEST-BEHAVIOR-SPEC.md` only where the clarified fidelity/translation authority belongs there;
- paired AI prompt/report artifacts.

Do not modify:

- production source;
- tests;
- project configuration;
- recordings;
- gameplay assets;
- ROM/reference content.

If a proposed rule would require source/test changes to enforce, document it now and defer enforcement to a later explicitly authorized task.

---

# Required review after editing

After documentation changes:

1. reread each modified document completely;
2. check for duplicate/contradictory authority rules;
3. reconcile with existing ROM versus arcade observation precedence;
4. verify completion-token rules are singular and consistent;
5. verify AI-Log policy remains consistent;
6. verify manual-acceptance authority remains intact;
7. verify modern-C# versus ROM-semantics wording is unambiguous;
8. verify the current checkpoint accurately reflects post-rollback state;
9. ensure no Level 20 acceptance claim was introduced;
10. ensure no Level 21 implementation authority was introduced.

---

# Validation

Because this is documentation/process only:

Run:

- `git diff --check`;
- targeted textual consistency searches;
- any existing documentation/instruction validation if present.

Do not run full gameplay tests/build merely for ceremony unless an existing project rule requires them for these documents.

Confirm production source and tests are unchanged by this milestone.

---

# No commit/push in this task

Do not stage.

Do not commit.

Do not push.

This hardening milestone will remain an uncommitted candidate until reviewed by Neal or included in a later authorized closeout.

Do not alter the current Level 20 production candidate.

---

# Required AI artifacts

Save this prompt as:

`AI-Logs/Prompts/2026-11-29-authority-freshness-regression-hardening-prompt.md`

Create:

`AI-Logs/Reports/2026-11-29-authority-freshness-regression-hardening-report.md`

Do not stage, commit, or push.

---

# Required report contents

1. Executive summary
2. Starting Git/worktree state
3. motivation/recent regression
4. fundamental project objective
5. ROM semantic authority clarification
6. modern C# architecture clarification
7. behavior-versus-storage rule
8. eligibility-before-parameters strengthening
9. shared fundamentals versus level-specific configuration
10. ROM reuse versus effective behavior
11. accepted-behavior compatibility firewall
12. ROM conflict handling
13. authority hierarchy
14. historical AI-Logs policy
15. rejected candidate rule
16. Supersedes metadata convention
17. current project checkpoint
18. accepted-contract test concept
19. ROM-mechanics/candidate test distinction
20. test-rewrite safety rule
21. early regression gates
22. recording authority
23. fundamental-cause regression rule
24. contradiction-is-signal rule
25. prompt mechanical preflight
26. scratchpad/context protection
27. freshness preflight
28. shared-code blast-radius preflight
29. Level N frozen-zone rule
30. validation philosophy
31. modern C# maintainability guidance
32. files changed
33. consistency review result
34. `git diff --check`
35. production source changed: no
36. tests changed: no
37. project configuration changed: no
38. recordings changed: no
39. stage/commit/push: none
40. current Level 20 acceptance status
41. recommended next step

Do not abbreviate because this is documentation-only.

---

# Stop conditions

STOP rather than guessing if:

- existing authority rules materially conflict and cannot be reconciled without Neal's choice;
- ROM versus MAME/arcade precedence is ambiguous after reading current durable docs;
- existing completion-token policy conflicts with the requested canonical `TEMPEST-END-` convention;
- documentation changes would accidentally authorize changing accepted gameplay;
- current Level 20 candidate state cannot be stated confidently;
- unrelated tracked changes make document ownership unsafe.

Do not resolve policy conflict by silently deleting older durable rules.

---

# Completion criteria

Complete only when:

- project objective is explicitly behavioral/presentational fidelity, not 6502 structural imitation;
- ROM semantics versus C# architecture are clearly separated;
- stale/historical evidence has explicit authority rules;
- rejected candidates cannot silently become authority;
- accepted earlier levels form a compatibility firewall;
- shared actor fundamentals are separated from level-specific parameters;
- accepted-contract tests are frozen by default;
- recordings become early regression gates for risky shared changes;
- contradictions trigger investigation/STOP rather than automatic cleanup;
- substantial prompts have mechanical preflight;
- the canonical completion-token convention is singular;
- current checkpoint clearly describes Levels 1–19 accepted and Level 20 pending;
- no production source/tests/recordings changed;
- documentation is internally consistent;
- `git diff --check` passes;
- nothing is staged/committed/pushed.

Then STOP.

TEMPEST-END-AUTHORITY-FRESHNESS-REGRESSION-HARDENING-COMPLETE