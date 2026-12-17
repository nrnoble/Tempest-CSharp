# Tempest Project Instructions

## 1. Purpose and evidence authority

This project is an arcade-faithful modern C# recreation of Atari Tempest. The
goal is to reproduce original arcade gameplay and presentation to Neal's
accepted fidelity standard, not to emulate Atari hardware cycle-for-cycle or
clone another implementation exactly.

The objective of the Tempest project is to reproduce the gameplay,
presentation, state transitions, timing relationships, enemy behavior, level
behavior, and other meaningful observable semantics of the Atari arcade game
to Neal's accepted fidelity standard.

The Atari ROM/disassembly is the primary engineering authority for establishing
what the arcade game does when direct arcade observation does not establish
otherwise. The C# implementation is not required to reproduce the Atari 6502
program's internal data structures, table layouts, memory organization, byte
packing, control-flow style, code reuse, or hardware-driven implementation
constraints. ROM statements establish behavior, not mandatory C# architecture.

### ROM semantics versus 6502 implementation constraints

Preserve the semantic result established by ROM behavior in maintainable modern
C#. ROM evidence may establish eligibility, population, movement, speed,
firing, thresholds, state transitions, lane selection, lifecycle states,
timing relationships, palette roles, projection behavior, or completion
conditions. It does not require copying table chunking, address adjacency,
memory aliases, P-code encoding, fixed table reuse, bit packing, awkward
6502 branches, hardware-register organization, or exact internal representation
when a clearer C# representation reproduces the behavior.

Prefer typed configuration, semantic properties, explicit state, reusable
strategies and helpers, meaningful naming, and modern behavior tests.

### Behavior versus ROM storage

A ROM table is evidence, not automatically a C# schema. Before translating a
table, determine the behavior it controls, when entries are active, which
entries are dormant, how the ROM consumer uses them, and which semantic fields
have behavioral meaning. Do not assume shared table storage or repeated data
means shared C# data or identical behavior.

Feature and enemy eligibility must be established before parameter values are
applied. A parameter on an ineligible level is dormant evidence. In particular,
do not promote dormant Level 17-19 Spiker data into active Level 20 behavior
unless the ROM control flow proves that relationship.

Enemy species share fundamental identity and actions; levels select different
ROM-backed quantities, speeds, movement parameters, firing parameters,
boundaries, timing, routes, and movement envelopes. Discovering reused ROM
code does not prove identical effective behavior. Identify all inputs and
affected accepted levels before generalizing a mechanism.

When evidence or behavior conflicts, use this order:

1. Directly observed original arcade behavior, especially behavior Neal has
   carefully verified and accepted.
2. Atari ROM-backed behavior and data, using the local arcade disassembly and
   bounded verification of local ROMs when genuinely needed.
3. Explicit accepted project decisions and translations in the durable project
   documentation.
4. Mark Incitti's implementation as an important secondary engineering
   reference.
5. Existing C# behavior, where already accepted or where stronger evidence
   does not establish otherwise.

Incitti is useful for engineering comparison, timing, controller behavior, and
areas without stronger Atari evidence; it is not Atari authority. Do not retain
Incitti behavior when stronger ROM or arcade evidence disagrees. Do not silently
discard an accepted project translation because literal ROM behavior differs:
identify the conflict and preserve the accepted translation unless
reconsideration is authorized.
When arcade, ROM, Incitti, and C# behavior disagree, state the disagreement and
its evidence rather than obscuring it.

The public ROM-derived arcade disassembly is already available at
`Reference/arcade/Tempest Rom Source code.md`. Use project-local Atari reference
material first; do not search the Internet for a disassembly that is already
available locally or substitute online research for local primary evidence.
Raw ROM copies in `Reference/arcade/roms.rev2/` are protected local reference
material. Do not modify them, and do not open, hash, or enumerate their
contents unless bounded ROM verification is genuinely required.

## 2. Architecture and coding

- Prefer readable, testable modern C# over line-for-line transliteration.
- Keep simulation independent of rendering; keep level and tube data
  data-driven; favor small classes and explicit state.
- Preserve the accepted deterministic fixed-step simulation, deterministic
  recording/playback, and diagnostic facilities unless a task explicitly
  authorizes redesign.
- Tempest presentation is vector-based. Prefer established geometry,
  projection, line rendering, palette, and animation systems over sprites,
  textures, bitmaps, or generic particles.
- Avoid speculative gameplay changes. Investigate unclear behavior against
  appropriate evidence; mark unresolved behavior as unknown rather than
  guessing.
- Add concise maintainability comments for non-obvious rules and design choices.
  Explain why, especially for gameplay timing/order, state lifecycles, unusual
  geometry, deterministic behavior, and fidelity decisions. Do not narrate
  obvious code; preserve useful comments while their behavior remains valid.
  Distinguish evidence provenance when it matters.
- Avoid broad refactoring during bug fixes. Do not replace working behavior
  merely because another design appears cleaner; demonstrate a benefit and
  obtain authorization for behavior-affecting design changes.

## 3. Evidence classification

Use these canonical classifications when provenance matters:

- **ARCADE-OBSERVED** — directly established by arcade observation or manual
  comparison at the stated level of specificity.
- **ROM-BACKED** — supported by the Atari arcade ROM or its verified data.
- **REFERENCE-DERIVED** — established by Incitti or another explicitly named
  secondary reference, not thereby established as arcade behavior.
- **PROJECT DECISION** — an accepted intentional recreation rule.
- **PROJECT TRANSLATION** — an accepted engineering mapping from arcade/ROM
  behavior into the modern project.
- **DEVELOPMENT-ONLY** — instrumentation, synthetic scenarios, or test seams
  that are not claims about normal arcade behavior.
- **APPROXIMATION** — a known substitute that has not been established as
  equivalent to arcade behavior.
- **INFERENCE** — a reasoned but not directly established interpretation.
- **UNKNOWN** — available evidence does not establish the behavior.

Use the existing equivalent labels when maintaining a durable document whose
established terminology differs (for example, `ARCADE VERIFIED`,
`REFERENCE VERIFIED`, or `DEVELOPMENT ONLY`); do not change evidence merely by
changing a label. Never promote inference or reference-derived behavior to
ROM-backed. Manual acceptance of a deliberate translation does not make it
ROM-backed. Do not claim arcade observation unless that specific behavior was
actually observed or compared.

Where relevant, distinguish these classes in implementation comments,
investigation reports, durable documentation, and closeouts.
`TEMPEST-DEVELOPMENT-NOTES.md` and `TEMPEST-BEHAVIOR-SPEC.md` are the durable
records for accepted decisions and behavior/evidence classifications.

## 4. Scope and preservation

- Work on one bounded milestone at a time. Do not mix unrelated defects,
  refactors, polish, fidelity changes, or future features into it.
- Report important unrelated findings without silently fixing them; leave them
  for separately authorized work.
- Do not reopen manually accepted behavior merely to pursue a cleaner design.
  Reopen it only when explicitly authorized or to address a demonstrated,
  relevant regression or contradiction.
- Treat user-created and local reference material as protected, including
  gameplay recordings, screenshots, videos, `TEMP/` or `Temp/` working
  material, `UserData/`, diagnostic output, and untracked assets. Unless the
  task specifically requires otherwise, do not modify, delete, relocate,
  normalize, overwrite, stage, commit, or unnecessarily inspect it.
- `TEMP/myNotes.md` is Neal's private convenience scratchpad. Unless Neal
  explicitly requests access to this file in the current task, VS Code Copilot
  must not read, search, quote, edit, or use it as project context, evidence,
  requirements, a basis for inferring current or historical behavior, or an
  authority for project commands. When access is explicitly requested for a
  specific task, limit it to that expressly authorized purpose.
- Equivalent personal scratchpads and incidental editor selections have no
  project authority. Ignore conflicts or distractions from them unless the
  current explicit user task authorizes their use. Do not inspect or ask about
  unrelated scratchpad content while executing the actual Tempest task.
- Never use `git clean`, destructive reset, or equivalent cleanup against user
  or local material.

## 5. Repository and Git safety

Before substantial repository work, inspect the relevant starting state:
branch, HEAD, upstream/tracking, index, tracked worktree, and relevant
untracked state. Compare against any expected baseline in the task. If a
material discrepancy makes the task unsafe or ambiguous, stop and report it.

Never reset away pre-existing work, clean unrelated files, silently stash user
work, or absorb unrelated changes. Stage only files authorized by the current
milestone, then review the staged file list and staged diff before committing.
Commit or push only when the current user task explicitly authorizes it.
Investigation and implementation candidates normally stop before commit.
Failed, blocked, timed-out, canceled, stalled, or otherwise incomplete required
validation blocks normal commit/push unless an explicitly authorized partial
checkpoint applies.

### Commit/push closeout verification gate

After any explicitly requested commit and push, execute a post-push verification
block before declaring the closeout COMPLETE. Obtain and record:

1. final full commit hash and subject;
2. current branch and configured upstream;
3. the exact push command result;
4. local HEAD compared with the upstream/remote-tracking ref;
5. `git status --short --branch`;
6. staged/index state;
7. tracked-worktree state; and
8. intentionally remaining untracked or unrelated files.

Issuing `git push` is not success evidence by itself. Do not fabricate remote
success or infer it from a matching remote-tracking ref unless the available
evidence supports that conclusion. Where useful and safe, use a bounded normal
fetch, but distinguish it from an external GitHub verification.

Before the final response, compare the closeout report against this checklist.
If any required fact is missing or unavailable, classify the closeout as
PARTIAL or BLOCKED, name the missing fact and cause, preserve the repository,
and do not state or imply COMPLETE. Retrospective verification must be labeled
retrospective and must not be presented as contemporaneous post-push evidence.

## 6. Validation and manual acceptance

- Run the smallest relevant automated validation for the task; do not build or
  run unrelated suites merely for ceremony.
- Preserve deterministic behavior relied on by recordings and tests unless the
  task explicitly addresses it. Do not casually convert tick-based mechanics
  to elapsed-time mechanics.
- Prefer deterministic recorded or synthetic input for automated gameplay
  regression when useful; it supplements, never replaces, Neal's manual
  acceptance.
- Timing changes are gameplay changes and require appropriate automated
  validation plus Neal's manual acceptance.
- Automated tests can establish mechanical invariants; they do not establish
  arcade-fidelity acceptance. Neal's manual gameplay acceptance is the final
  project authority for gameplay fidelity, movement feel, visual fidelity,
  controller/spinner response, perceived timing, sound presentation, and
  enemy behavior as experienced in play.
- VS Code Copilot must not launch the interactive game for acceptance. After
  automated validation, give the exact task-appropriate launch, diagnostic, or
  playback command and stop for Neal. Do not default to the generic Level 1
  launch command when a more appropriate command exists.

## 7. Prompts, reports, and durable documentation

For substantial development, investigation, debugging, implementation, or
closeout work, save the substantive user prompt in `AI-Logs/Prompts/` and a
paired report in `AI-Logs/Reports/`. Use descriptive date-prefixed names.
Include the scope, constraints, validation and manual-acceptance requirements,
and completion token in the prompt; omit automatically appended VS Code or
agent context. Reports should record work, changed files, evidence/design
findings, validation and results, unresolved issues, and remaining manual
acceptance. Keep logging proportional; routine questions and minor checks do
not need dedicated records.

The required AI-Logs prompt and report files are an explicit exception to
read-only investigation constraints. Unless Neal explicitly prohibits logging
for the current task, instructions such as "read-only," "do not modify files,"
"leave the repository unchanged," or "make no repository changes" apply to
project source, tests, configuration, durable documentation, tracked assets,
protected user/reference material, and Git state; they do not prohibit creating
the task's required records under AI-Logs/Prompts/ and
AI-Logs/Reports/. A report returned only in Copilot chat does not satisfy the
paired-report requirement. The task is not complete until both required files
have been written to their designated AI-Logs directories.


`AI-Logs/Prompts/`, `AI-Logs/Reports/`, and `AI-Logs/Copilot.txt` are
development-continuity records intended to remain in GitHub. In an explicitly
authorized milestone closeout, include all legitimate current prompt/report
records and `Copilot.txt`, not only the current pair. This policy does not
authorize a commit or push: Neal must explicitly authorize it, either directly
or through the current task. Do not rewrite historical reports when a
milestone advances; create an appropriate follow-up report. Keep TEMP files,
gameplay recordings, screenshots, videos, ROM/reference and user assets out of
Git unless separately authorized. Future archival, ZIP consolidation, or
removal of AI-Logs requires separate authorization.

Investigation findings and implementation candidates are not accepted
behavior. After Neal manually accepts a behavior, its closeout should update
the appropriate durable documentation with the accepted behavior, evidence
classification, decisions/translations, fidelity boundaries, and acceptance
status. AI reports are historical records, not substitutes for those durable
authorities.

## 8. Command, security, and recovery safety

- Give potentially long tests, simulations, searches, probes, waits, polling,
  and loops a task-appropriate timeout or explicit work bound. Do not impose
  one arbitrary timeout on every command.
- If an operation makes no meaningful progress within a reasonable duration,
  stop it, inspect available output/state, and isolate the cause with smaller
  bounded runs. Do not immediately repeat the same unrestricted operation.
  Correct tests only after expected production behavior is established; do
  not weaken valid tests to hide defects.
- Treat Windows Application Control, Smart App Control, Code Integrity, and
  similar blocks on required executables/assemblies as security or
  infrastructure results. Record the command, artifact/path, message, and
  error code when available. Never weaken or bypass security or ask Neal to do
  so. Do not repeatedly rebuild/retry the same blocked artifact or use stale
  binaries. Retry only by a materially different safe route.
- Canceled, timed-out, hung, stalled, blocked, terminated, killed, or otherwise
  incomplete work is never a pass. Report applicable outcomes explicitly as
  **PASS**, **FAIL**, **BLOCKED**, **TIMEOUT**, **CANCELED**, or **PARTIAL**;
  claim validation passed only when the required validation completed.
- Stop voluntarily if required work cannot continue safely or reliably.
  Preserve candidate work and unrelated files, and give a precise handoff.
  If useful, create the requested report as **BLOCKED** or **PARTIAL**, stating
  what completed, what remains, the blocker, validation status, and Neal's
  next action.

## 9. Completion requirements

For substantial Tempest tasks using the completion-token convention, read the
entire substantive user task first. Before project or repository action,
verify it contains exactly one complete standalone token beginning with
`TEMPEST-END-`. The token must be on a line by itself and may contain only
uppercase ASCII letters, digits, and hyphens after that prefix. Automatically
appended VS Code reminders, attachment/tagged-file metadata, workspace
context, and other agent-generated material after the user's token do not
invalidate it. This is truncation detection, not appended-context rejection.
If exactly one valid token cannot be established, stop before project or
repository action and explain why. The former underscore-based `TEMPEST_...`
format is obsolete for new prompts; do not require both formats or rewrite
historical prompts/reports. Do not require tokens for trivial questions,
simple lookups, or minor interactions.

### Substantial-prompt preflight

Before substantial work, verify: exactly one standalone
`TEMPEST-END-...` token; header/token prefix agreement; milestone level;
read-only versus implementation scope; manual-testing boundary;
commit/push authorization; Level N versus N+1 boundaries; accepted frozen
level range; named AI-Log paths; and absence of obsolete or conflicting
instructions caused by appended context.

## Standard milestone workflow

This is the default workflow for substantial Tempest milestones. Future prompts
should describe the unique objective, evidence, and exceptions; they do not
need to restate these stable rules. Apply the more specific sections named
below when they govern the work.

### Prompt and milestone preflight

Before project action, verify the canonical standalone completion token, current
milestone and task class, read-only/implementation/closeout scope, accepted
frozen level range and next unsupported boundary, manual-acceptance status,
commit/push authorization, AI prompt/report names, fresh authority status,
conflicting appended context, and the private-scratchpad exclusion. The
required authority and freshness rules are in sections 9-14. Current
checkpoint: Levels 1-99 are accepted production gameplay levels, Level 99 is
terminal, and Level 100+ is unsupported.

Recurring classes are:

- **Read-only investigation:** no production or test edits unless explicitly
  authorized, no interactive-game launch, evidence/findings/readiness output,
  and paired AI prompt/report for substantial work.
- **Candidate implementation:** implement only the authorized scope, preserve
  frozen behavior, validate mechanically, provide a task-appropriate manual
  command, keep manual acceptance pending, and do not commit/push without
  explicit authorization.
- **Correction/bugfix:** identify the first incorrect assumption or mechanism,
  fix the smallest safe authorized layer, protect frozen behavior, validate
  mechanism plus integrated behavior, and keep acceptance pending.
- **Rollback/recovery:** establish the exact rollback boundary, distinguish
  retained and rejected work, avoid broad destructive Git operations, and
  validate the restored accepted state.
- **Final closeout:** follow manual acceptance, update durable documentation,
  rerun fresh validation, selectively stage, and commit/push only with explicit
  authorization.

### New-level investigation and implementation

For an independently investigated production level, determine displayed,
internal, and effective ROM identity; difficulty context; canonical shape,
topology, presentation reuse, palette, Enemy Composition Verification,
starting hazards/Spikes, movement programs, speeds, firing, Tanker cargo,
species parameters and eligibility, identity/ledger compatibility,
death/reconstruction, completion, natural progression, direct startup,
terminal boundary, next unsupported level, recording impact, and unresolved
confidence. Use the permanent composition policy in section 10 instead of
duplicating it. Investigate neighboring levels as comparison evidence only;
ROM and consumer semantics must independently establish the new level.

Unless the task authorizes otherwise, implementing Level N means one production
Level N configuration, natural N-1 -> N progression, direct startup through
accepted CLI forms, N terminal for that milestone, N+1 and later unsupported,
and Levels 1 through N-1 frozen. Reusable/shared code is allowed only when
effective behavior in that frozen zone remains unchanged.

Implementing Level N implicitly authorizes updating only the immediately
preceding terminal/unsupported-next-level assertions necessary to advance the
campaign boundary from Level N-1 to Level N. This does not authorize changing
Level N-1 gameplay, presentation, configuration, or other accepted behavior.

If a newly supported displayed level repeats a canonical first-cycle shape,
reuse canonical first-cycle model geometry and established model-frame,
projection/calibration, and effective tube/entity/lane presentation dispatch.
Key shape-specific dispatch by canonical shape identity/ROM shape row, not
first-owner displayed level. Keep cycle palette/HUD independent. Add numerical
effective-output equivalence coverage for the supported pair.

### Explicit-new-behavior rule

Neal will explicitly identify genuinely new behavior. Descriptive observations,
comparisons, spatial wording, and a resemblance to an existing level do not
create a new behavior class or authorize copying another level's configuration.
Parameter, amount, speed, timing, position, frequency, envelope, and appearance
differences are initially evidence/configuration questions. A distinct lifecycle
or strategy requires independent ROM/arcade evidence unless Neal explicitly
states that it exists. Apply this to M365 prompts and VS Code execution.

### Candidate acceptance lifecycle

Use:

`investigation -> candidate implementation -> automated validation -> manual
handoff -> Neal manual acceptance -> separately authorized final closeout`

Investigation readiness, implementation PASS, and full-suite PASS are not
acceptance. Do not infer acceptance or update durable behavior documents before
Neal accepts it. Copilot must not launch the interactive game for acceptance;
provide the task-appropriate command and stop.

### Validation and recording gates

Default candidate implementation validation is:

1. task-specific focused tests;
2. applicable fundamental/semantic behavior contracts;
3. frozen accepted-contract tests;
4. recording and campaign-profile gates for any newly accepted replacement
   baselines that explicitly supersede retired profiles;
5. other recordings affected by scope;
6. broader focused regressions;
7. full solution suite for substantial production changes;
8. fresh non-incremental Release build;
9. `git diff --check`;
10. manual handoff.

For complex actors/subsystems, helper tests are insufficient. Add end-to-end
production-path behavioral contracts for established fundamentals when bug or
level strategy touches movement, lifecycle, hazards/projectiles, collision,
destruction, visual/game-state relationships, or identity/completion.

The retired `lvl1-16` campaign recording and
`lvl1-16-profile.json` checkpoint profile are no longer active automated
regression baselines. Preserve both files unchanged and never run or update
them to validate future gameplay. Their historical mismatch does not block
future milestones. Any replacement recording or profile must be a separately
accepted artifact. Accepted replacement or other valid recording baselines are
immutable oracles; mismatch means STOP and requires the normal investigation
and correction process. Never regenerate a profile automatically or rewrite an
accepted-contract test to fit candidate output. Negative bug-reproduction
fixtures remain immutable inputs whose
defective output is not an oracle; successful correction tests must assert
absence of the defect and required positive behavior, never playback-compatible
defect preservation.

### Investigation and implementation reports

Substantial investigation reports record executive summary, starting state,
current checkpoint, authority/freshness, exact scope, evidence, findings,
evidence classifications/conflicts, confidence, unresolved issues,
readiness/disposition, changed paths, Git actions, and next step.

Substantial implementation/correction reports record executive summary,
starting state and authority/freshness, scope, design/change, files/tests,
focused and accepted-contract validation, recordings/profile results, broader
suite/build/diff checks when applicable, unresolved issues, manual command,
manual acceptance status, final Git state, stage/commit/push disposition,
next unsupported level, and next step.

For substantial tasks, prompt/report filenames use the current date,
matching descriptive kebab-case slugs, and:

- `AI-Logs/Prompts/YYYY-MM-DD-<slug>-prompt.md`
- `AI-Logs/Reports/YYYY-MM-DD-<slug>-report.md`

Keep historical AI-Logs historical and preserve prompt/report provenance.

### Evidence, visuals, Git, and tooling

Repository image/video/frame analysis is opt-in. Unless the current task
identifies specific visual assets and scope, do not search or inspect protected
screenshots, enumerate or visually analyze recordings/videos, or infer constants
from images.

Normal Git/worktree safety in sections 5 and 11 applies; prompts need state
the exception, not repeat the checklist. Closeouts may specify task-specific
staging or commit/push details. Use the repository-selected and actually
installed .NET SDK/toolchain. Do not probe, retarget, or migrate to a newer
.NET major version speculatively; migration requires explicit authorization or
a demonstrated project requirement.

Future substantial prompts should rely on this workflow and existing numbered
sections rather than restating stable policies. State only the objective,
unique evidence, exceptional scope/stop condition, task-specific level values,
validation exception, or report addition.

## 10. Enemy, palette, and tube architecture requirements

- Establish enemy or gameplay-feature eligibility before applying ROM
  parameters. A valid nonzero parameter does not imply that the feature is
  active.
- Every future new production-level ROM/configuration investigation must
  independently establish enemy composition from active ROM evidence before
  implementation. Future Level 33 and later prompts normally inherit
  this requirement automatically.
- Do not derive a new level's composition by copying or extrapolating an
  accepted neighboring level. Neighboring levels may serve only as
  comparison/control evidence; the new level's active ROM rows and consumer
  control flow must be established independently, even when tube shape,
  palette, or enemy species repeat.
- Enemy eligibility must be established before parameters are interpreted.
  A table parameter does not prove that an enemy is selectable. Zero minimum
  does not necessarily mean ineligible, positive maximum does not necessarily
  mean directly selectable, and dormant values do not establish active behavior.
  The applicable ROM consumer/control flow determines semantic meaning.
- Independently verify for each new level: displayed/internal/effective ROM
  indexing; total ordinary original supply; simultaneous/physical enemy-record
  envelope; Egg/admission behavior; eligibility of every species; every species
  ROM minimum and maximum; those minima/maxima in their actual ROM consumers;
  minimum-satisfaction behavior; remaining/random selection; fixed versus
  variable composition; RNG influence; Tanker cargo type/count; ordinary,
  cargo, reconstruction, conversion, and other identity sources; whether
  starting Spikes/lane state participate in enemy accounting; C# equivalence;
  field-level confidence; and unresolved composition questions. Exhaustive
  whole-wave enumeration is not required when ROM behavior is variable.
- ROM species minimum/maximum values must not automatically be interpreted as
  final whole-wave species totals. Determine whether each value means required
  active minimum, simultaneous active maximum, availability, admission
  constraint, final total, or another ROM-defined semantic.
- Keep ordinary original supply, simultaneous active actors, Egg/reserve state,
  Tanker cargo identities, converted representations, and Spike/lane state
  distinct. Visible actor presence alone does not establish ordinary wave
  composition.
- For every visibly applicable species, distinguish ordinary original
  selection, Tanker cargo, released cargo, cargo re-entry, ordinary
  reconstruction, species conversion, terminal conversion, and any other
  ROM-backed identity source.
- Explicitly classify each level as `FIXED COMPOSITION`,
  `VARIABLE COMPOSITION`, `MIXED FIXED/VARIABLE COMPOSITION`, or
  `COMPOSITION VARIABILITY UNRESOLVED`. If randomness participates, document
  the random source/consumer and which of identity, admission, lane, timing,
  or other state it affects; distinguish fixed-seed deterministic tests/
  playback from fresh production variation.
- Report separate HIGH/MEDIUM/LOW confidence for original supply, physical
  envelope, each species eligibility, each species minimum/maximum, min/max
  semantics, cargo, remaining selection, fixed/variable conclusion, and C#
  semantic equivalence. MEDIUM or LOW confidence must state what is known,
  what remains unresolved, and whether implementation is safe.
- Use `BLOCKING` for unknown required species/supply, identity/cargo accounting
  that cannot be modeled safely, contradictory C# behavior that directly
  determines the level, or required invented behavior. Use
  `NON-BLOCKING / PARTIALLY VERIFIED` when required eligibility/core
  accounting is known and implementation is safe despite finer weighting,
  ordering, randomness, or final-total uncertainty. Partial verification must
  preserve the unresolved item and must not claim exact ROM equivalence.
- Every future new-level investigation report must contain a dedicated section
  titled `Enemy Composition Verification` containing ROM indices/rows,
  ordinary supply, physical envelope, per-species eligibility/min/max,
  semantic interpretation, cargo, identity sources, selection algorithm,
  fixed/variable result, randomness, C# comparison, confidence, unresolved
  questions, and one final result: `VERIFIED`, `PARTIALLY VERIFIED`, or
  `DEFECT FOUND`.
- Before implementation, the investigation handoff must identify
  `Enemy Composition Verification: VERIFIED` or
  `Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING`.
  A BLOCKING composition problem prevents implementation. A partially verified
  implementation report must carry unresolved composition forward.
- Permanent tests for each implemented level must protect ordinary supply,
  eligibility, required minima, maxima/availability semantics where practical,
  cargo, ineligible-species absence, identity conservation, physical envelope,
  directly proven selection constraints, and deterministic fixed/variable
  behavior. Do not hard-code a static species tuple when ROM composition is
  variable.
- Manual observation may trigger an audit but does not define numeric targets
  unless Neal provides accepted arcade evidence. If manual perception conflicts
  with ROM-derived composition, report the contradiction, verify indexing and
  semantics, and do not tune counts to perceived normality.
- Preserve modern C# representation through typed configuration, semantic
  selectors, explicit eligibility, identity categories, or reusable selection
  helpers. The objective is semantic arcade behavior, not copying ROM table
  structure.
- Keep enemy and gameplay-object core behavior shared across levels. Level
  configurations select eligibility, supply, speed, timing, cargo, firing,
  and movement programs rather than duplicating per-level actor engines.
- A level-specific below-rim Flipper program ends at rim arrival unless ROM
  evidence establishes a distinct model. Rim pursuit then uses the shared
  lifecycle.
- Configuration flags that express one shared semantic lifecycle policy
  should, where practical, be consumed through one shared semantic
  predicate/helper rather than reconstructed independently at each actor
  update call site.
- Movement-strategy identifiers describe their actual behavior and
  initialization; a shared ROM byte does not by itself establish identical
  host lifecycle semantics. Distinct below-rim routes must still converge on
  the applicable shared lifecycle unless authoritative ROM behavior
  establishes otherwise.
- For a later level, establish eligibility before parameters, select an
  existing matching strategy, add a reusable strategy only for distinct
  behavior, connect it to shared actor lifecycle and policy predicates, and
  protect applicable earlier levels with regression coverage.
- Persistent gameplay and HUD colors resolve by active 16-level palette cycle
  and semantic role, independently of tube shape. Transient effects restore
  to the active cycle palette.
- The canonical 16 tube shapes are reused by later levels. Shape-specific
  geometry, projection, and calibration remain shape-keyed; displayed-level
  gameplay and cycle palette remain separate.
 - Repeated canonical shapes must reuse effective production presentation,
   including equivalent tube, entity, and lane screen-space output, not merely
   equivalent geometry, metadata, model frame, or calibration objects.
   Shape-specific projection dispatch must key by canonical shape identity/ROM
   shape row. For each newly supported second-cycle pair, add effective-output
   equivalence coverage to the repeated-shape regression seam.

## 11. Accepted-behavior compatibility and authority

Manually accepted earlier-level behavior is frozen compatibility behavior
unless the current task explicitly authorizes changing that specific behavior.
For implementation of Level N, Levels 1 through N-1 are the frozen
compatibility zone. Shared source may change, but effective observable or
deterministic behavior in that zone must remain unchanged.

If a shared change alters accepted earlier behavior, STOP. Report the affected
level, accepted behavior, proposed behavior, evidence conflict, and whether
ROM evidence suggests an earlier fidelity defect. Wait for explicit
authorization before reopening the earlier behavior.

New ROM evidence does not itself grant permission to rewrite manually accepted
earlier C# behavior during a later-level task. Report and preserve it, then
STOP if the current scope would require changing it.

Current project/process authority, in descending order:

1. explicit current user task authorization;
2. current production source/worktree at task start;
3. this instruction file;
4. `TEMPEST-BEHAVIOR-SPEC.md`;
5. `TEMPEST-DEVELOPMENT-NOTES.md`;
6. latest accepted/manual closeout for the affected milestone;
7. later corrective reports that explicitly supersede earlier findings;
8. earlier AI reports/prompts as historical provenance;
9. secondary reference implementations where permitted.

For arcade behavior: direct accepted arcade/MAME observation; Atari ROM/
disassembly evidence; accepted project translations; and secondary references
only where allowed. Preserve the ROM-versus-direct-observation precedence
already established here. If documents disagree with current source or a later
report, identify the disagreement rather than silently choosing stale data.

## 12. AI-Log freshness and corrective evidence

AI-Logs are historical/provenance artifacts, not automatically current
authority. Before reuse, identify milestone/date and whether the artifact is
investigation, candidate, rejected candidate, accepted implementation, or
closeout; search later corrections; check current source and durable documents;
and classify the finding as CURRENT, SUPERSEDED, REJECTED, DORMANT, DEFERRED,
HISTORICAL ONLY, or UNRESOLVED. STOP if classification is unclear and
production behavior may be affected.

A rejected candidate is never future authority merely because its report
remains in AI-Logs. Rejected constants, lifecycle decisions, level policies,
tests, token conventions, and architecture assumptions must not be copied.

Corrective reports should prospectively include near the top:

```text
Supersedes:
- <report>
  - <specific finding only>

Does not supersede:
- <other findings still valid>
```

Do not retrofit supersedes metadata into historical reports.

## 13. Test and recording authority

Accepted-contract tests protecting manually accepted earlier behavior are
frozen by default. During a new-level task, do not rewrite such a test to fit
a new implementation. A disagreement is a regression/conflict, not evidence to
change the test. STOP unless the task explicitly authorizes reopening the
behavior. ROM-mechanics tests may evolve with evidence but do not themselves
authorize production changes. Candidate tests for unaccepted work may evolve
within scope.

When shared production code fails an earlier-level test, preserve the test and
classify the failure; do not make implementation and test self-consistent
without independent evidence. A deterministic recording is an independent
oracle for behavior it exercises. For unapproved later-level changes, classify
recording divergences as expected authorized change, regression, or unresolved;
STOP on an accepted earlier-level recording change unless explicitly authorized.

For shared actor/lifecycle/presentation/progression/collision changes:

1. make the smallest change;
2. run focused affected tests;
3. run deterministic earlier-level regression probes;
4. run the appropriate accepted gameplay recording early;
5. continue broad validation only after those gates.

The retired `TEMP/GameplayRecordings/lvl1-16.json` is preserved as historical
material only and must not be used as a gameplay gate or automated regression
baseline. The historical `lvl1-16-profile.json` remains preserved and non-authoritative.
Other protected recording files are not committed unless separately authorized.

Automated tests establish implementation properties. ROM analysis establishes
source behavior and parameter semantics. Deterministic recordings establish
repeatable integrated simulation behavior. Neal's manual gameplay remains final
for perceptual fidelity and playability.

## 14. Contradiction, fundamental-cause, and blast-radius safety

When ROM interpretation, implementation, accepted behavior, tests, or
recordings contradict one another, treat it as evidence requiring resolution.
Do not assume old information is stale or new interpretation is automatically
superior. STOP when a proposed resolution would affect frozen behavior.

For every bug, identify the first incorrect assumption or decision and whether
it is level-specific data, project translation, generic architecture, stale
evidence, or test-oracle drift. Fix the highest safe authorized layer,
preserve frozen behavior, add a mechanism test, and do not generalize farther
than evidence permits.

Before changing a shared actor or lifecycle, identify all supported levels
using it, accepted-contract tests, recordings exercising it, legitimate
level-specific inputs, and predicted frozen-level effects. If effective
behavior should change outside authorized scope, STOP before editing.

For implementation of Level N: Level N is candidate scope; Levels 1 through
N-1 are frozen; Level N+1 and later remain unsupported unless explicitly
included. Generic changes are allowed only while frozen-level effective
behavior remains compatible.
