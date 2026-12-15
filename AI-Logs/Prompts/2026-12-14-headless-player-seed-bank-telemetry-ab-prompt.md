READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

FAIL-CLOSED COMPLETION-TOKEN CHECK

Before using tools, opening/searching project files, running commands, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with "TEMPEST-END-" appears on a line by itself in the user-provided task.
3. The token may contain only uppercase ASCII letters, digits, and hyphens after the TEMPEST-END- prefix.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, workspace context, or other system-generated context may appear after the user's token and do not invalidate it.
5. This check exists to detect an incomplete or truncated user task, not appended agent context.
6. If exactly one complete standalone TEMPEST-END- token cannot be established, STOP before any project/repository action and explain why.

INCIDENTAL EDITOR CONTEXT

Open editor tabs, the currently active editor, editor selections, highlighted text, automatically supplied editor context, and other incidental material visible in VS Code are NOT part of this task merely because they are open or selected.

Do not interpret, summarize, explain, process, follow instructions from, or ask Neal what to do with incidental open-file/editor content unless this explicit user task names or authorizes that content.

This restriction does NOT prevent you from deliberately locating, searching, opening, and reading repository files that are relevant and necessary to perform this explicit task.

Explicit task instructions and explicitly named/authorized repository evidence take precedence over incidental editor context.

TASK TYPE

Milestone 3 — bounded candidate implementation of fixed-seed/seed-bank scenarios, independent experimental telemetry, and deterministic A/B comparison infrastructure for the adaptive headless Tempest player.

This is development/test infrastructure.

This is NOT the enemy-firing cadence experiment itself.

This is NOT randomized statistical sampling.

This is NOT a production gameplay feature.

This is NOT a closeout.

Do NOT commit.

Do NOT push.

Do NOT launch the interactive game.

REQUIRED CONTINUITY

Read the current repository instructions.

Read:

AI-Logs/Reports/2026-12-14-headless-player-architecture-investigation-report.md

AI-Logs/Reports/2026-12-14-headless-player-level1-proof-of-concept-report.md

and their paired prompts as necessary.

Use current Milestone 2 implementation source/tests as the authority for the actual headless-player architecture that now exists.

Do NOT redesign Milestone 2 merely because a different architecture seems cleaner.

Preserve the working adaptive Level 1 player.

LOCAL GAMEPLAY CHECKPOINT

The pre-headless-player firing checkpoint remains:

282992d4dee502192f92279a7fd30c0eb929cbd2
Checkpoint enemy-firing candidate before headless-player work

The firing candidate remains PARTIAL / UNACCEPTED.

Do not alter enemy firing behavior.

Do not alter firing cadence.

Do not resolve the existing firing-candidate failures.

MILESTONE 2 ESTABLISHED FOUNDATION

Milestone 2 established a development/test-only adaptive Level 1 player using:

- AdaptiveHeadlessRunHarness;
- AdaptiveLevelScenario;
- CompletionFocusedLevel1Policy;
- AdaptiveGameSnapshot;
- AdaptiveRunResult;
- ordinary PlayerInput;
- real TempestGame.RunOneStep;
- fixed deterministic startup;
- bounded execution.

The proof completed Level 1 with fixed seed 4225:

- 1,095 ticks;
- 2 lives remaining;
- 1 death;
- score 1,700;
- final state Approach;
- displayed Level 2;
- Super Zapper unused.

A fresh identical run reproduced the same relevant outcome/telemetry exactly.

Seed 1981 is a known difficult/failing fixture:

- outcome GameOver;
- 1,473 ticks;
- 0 lives;
- score 900;

and remained unsuccessful after the bounded Milestone 2 policy improvement.

Do not alter the Level 1 policy merely to convert seed 1981 into a success unless a defect in the policy infrastructure itself is discovered.

A seed bank may legitimately contain different expected outcomes.

CORE PRINCIPLE

The player policy is already program logic.

A new VS Code Copilot session should not need to "learn how to play Tempest" again before using the existing player.

Milestone 3 must reuse the established player policy and harness.

If the policy needs a change because Milestone 3 exposes a genuine defect in its interfaces or determinism, report the reason and keep the change minimal.

Do not retune ordinary Level 1 strategy as part of telemetry development.

SCENARIO-DRIVEN PLAY REMAINS REQUIRED

The eventual infrastructure must support tests whose desired play style depends on what is being measured.

Examples include:

- completion/expert-like;
- observation/preserve enemies;
- deliberate death;
- test-directed behavior.

Future scenarios may also explicitly enable existing development diagnostics such as invincibility when that isolates the desired behavior.

These are scenario/test conditions.

They are not assumptions hard-coded into the common harness.

Milestone 3 should preserve this architecture but should NOT implement preserve-enemies, deliberate-death, or invincibility experiments unless a tiny existing scenario field must be carried through generically.

PRIMARY MILESTONE 3 OBJECTIVES

Implement three reusable capabilities around the existing adaptive harness:

A. FIXED SEED BANK

B. INDEPENDENT RUN/EVENT TELEMETRY

C. DETERMINISTIC A/B EXPERIMENT SUPPORT

Do not automate the current firing-cadence study yet.

PART A — FIXED SEED BANK

Add a reusable deterministic seed-bank concept.

The initial bank should include at minimum:

4225 — known Milestone 2 completion fixture

1981 — known Milestone 2 GameOver/difficult fixture

Add only a small number of additional fixed seeds if useful for proving the seed-bank mechanism.

Do not search extensively for favorable seeds.

A seed-bank entry should preserve enough scenario identity/provenance to reproduce the run.

The design should distinguish:

- seed identity/value;
- scenario configuration;
- expected deterministic outcome where a regression contract explicitly requires one;
- observational runs where no "must win" expectation applies.

Do NOT make "Level 1 completed" the universal requirement for seed-bank membership.

The same fixed seed bank should be reusable across A/B configurations.

SEED-BANK DETERMINISM

Demonstrate that:

- the same seed;
- same startup configuration;
- same policy;
- same scenario conditions;
- same diagnostic overrides

produce the same compact result and telemetry.

The bank infrastructure should make an A/B experiment able to pair results by seed.

Do not introduce randomized seed generation yet.

PART B — INDEPENDENT TELEMETRY

Add telemetry that is independent from player decision-making.

The player policy must NOT be responsible for reporting or interpreting the behavior being measured.

Prefer observer/event infrastructure around the harness/simulation.

Milestone 3 should establish the generic shape of:

RUN-LEVEL TELEMETRY

and

ACTOR/EVENT TELEMETRY.

RUN-LEVEL TELEMETRY

Record enough information to reproduce and compare a run, such as:

- scenario identifier;
- policy identifier/profile;
- level;
- seed;
- tick limit;
- mortality/invincibility condition where applicable;
- Super Zapper policy;
- important gameplay diagnostic overrides relevant to the scenario;
- effective enemy-firing cadence if available;
- outcome;
- ticks;
- lives/deaths;
- score;
- final game state;
- final displayed level;
- Zapper usage;
- elapsed execution time if already available.

Keep this compact.

Do not turn run telemetry into a dump of the whole game.

ACTOR/EVENT TELEMETRY

Create the smallest general-purpose observational event model that can later support measurements involving:

- enemy appearance/admission/activation;
- enemy species;
- enemy lane/depth where relevant;
- enemy firing;
- enemy destruction;
- rim arrival;
- relevant lifecycle/representation transition;
- termination reason where known;
- player death/reconstruction events where relevant to interpreting a run.

Do not implement every conceivable event simply because it may someday be useful.

For Milestone 3, prioritize enough real events to prove:

1. events come from actual simulation state/change;

2. event collection is independent of the player policy;

3. actor events can be associated with one actor/identity strongly enough for later lifetime observations where existing state safely permits it;

4. deterministic repeat runs produce identical event sequences for equivalent scenarios.

ACTOR IDENTITY CAUTION

Do not expose hidden gameplay ledger identity to the PLAYER POLICY merely because telemetry needs a stable correlation key.

Telemetry may use development/test-only identity or correlation mechanisms when necessary to follow an actor across observations.

Keep:

PLAYER OBSERVATION BOUNDARY

separate from:

TELEMETRY OBSERVATION BOUNDARY.

Telemetry is permitted to know things needed for measurement that the player should not use in decisions.

Do not allow telemetry-only identity/state to leak into player policy input.

FIRING TELEMETRY PREPARATION

Because enemy firing is the first planned statistical application, Milestone 3 should make sure the independent telemetry architecture can accurately observe a real enemy firing event and correlate repeated shots with the relevant actor where current architecture supports that safely.

However:

Do NOT run the 20 Hz versus 27.34375 Hz experiment yet.

Do NOT calibrate firing cadence.

Do NOT modify EnemyFiringGovernor or EnemyFiringOpportunityScheduler.

Do NOT encode Neal's estimated MAME 10%-15% repeat-fire observation into tests.

That manual observation remains external arcade evidence.

If properly observing actor firing requires a narrow development/test observer hook, implement the smallest non-behavioral seam and explicitly validate that it does not alter firing decisions, RNG consumption, ordering, projectile allocation, or gameplay state.

Prefer observing existing state transitions/events if sufficient.

PART C — DETERMINISTIC A/B SUPPORT

Add a reusable A/B experiment runner or comparison facility.

Its responsibility is to execute the SAME:

- seed bank;
- scenario type;
- player policy;
- base startup configuration;
- test methodology

against two explicitly different configuration variants.

The A/B infrastructure must make the changed variable obvious.

Conceptually:

Variant A:
base scenario + override A

Variant B:
same base scenario + override B

For each seed:

run A
run B
pair results by seed
retain independent telemetry
compare/report selected outputs

The A/B runner must not assume the changed variable is enemy-firing cadence.

Later uses may compare other development/test configuration values.

Do not make it firing-specific.

A/B CONFIGURATION VALIDATION

Where practical, protect against accidentally changing multiple scenario variables during an experiment.

Do not over-engineer a generic configuration-diff framework.

At minimum:

- preserve a shared base scenario;
- apply a deliberately named variant override;
- record effective variant configuration in run results.

The results should make it possible to verify that the intended variant differs.

FIRST A/B PROOF

Use a harmless deterministic development/test variation to demonstrate that the A/B infrastructure works.

If using EnemyFiringOpportunityHz is the cleanest existing configurable value, you MAY use two firing-cadence values solely as an infrastructure smoke test, provided:

- this is NOT described as the firing-cadence experiment;
- no statistical conclusion is drawn;
- no MAME comparison is performed;
- no production default changes;
- only a very small fixed seed bank is used;
- result differences are reported only as proof that variant configuration is propagated and paired correctly.

If another existing non-behavioral or safer configuration makes a better A/B seam, prefer it.

Do not invent a production option solely for the smoke test.

SCENARIO PLAY STYLE AND EXPERIMENTAL METHODOLOGY

Milestone 3 infrastructure must not assume:

"better survival = better data."

A scenario/result must be capable of identifying the methodology under which data was gathered.

At minimum preserve a place for a behavior-profile/scenario-method identifier.

For future measurements, useful distinctions may include:

- CompletionFocused;
- PreserveEnemies;
- DeliberateDeath;
- TestDirected.

Do not implement all those policies now.

The point is that telemetry from intentionally unusual play must not be mislabeled as ordinary completion play.

INVINCIBILITY METADATA

The existing scenario architecture can carry the existing invincibility diagnostic.

Milestone 3 run metadata should be able to state whether normal mortality or an existing invincibility diagnostic was active.

Do NOT enable invincibility for ordinary Milestone 3 baseline runs unless needed for a narrowly scoped infrastructure test.

Do NOT implement new invincibility behavior.

SUPER ZAPPER METADATA

Retain scenario/result identification of Super Zapper policy.

Current completion policy remains Disabled.

Do not implement Emergency/Expert/Test-directed Zapper behavior.

TELEMETRY SIDE-EFFECT SAFETY

This is critical.

Adding telemetry must not change:

- gameplay RNG draws;
- update ordering;
- actor admission;
- movement;
- firing opportunities;
- projectile allocation;
- collision;
- scoring;
- death/reconstruction;
- completion;
- PlayerInput decisions.

Add a test that compares an equivalent run with telemetry enabled versus telemetry observation disabled or ignored, where practical, and establishes identical gameplay result/state.

A passive observation system must remain passive.

DETERMINISTIC EVENT-SEQUENCE TEST

For one suitable fixed seed:

Run the same fresh scenario twice.

Require:

- same compact run result;
- same ordered telemetry event sequence;
- same event count;
- same correlation identities/keys where deterministic;
- same terminal outcome.

If stable correlation IDs cannot be deterministic for a valid architectural reason, use a deterministic normalized representation and explain why.

Do not silently exclude unstable fields to make the test pass without explanation.

SEED BANK EXECUTION

Add a bounded seed-bank runner capable of executing each fixed scenario/seed.

Every run must have a tick limit.

The seed-bank runner must report each outcome, including:

- Completed;
- GameOver;
- Timeout;
- any existing defined terminal outcome.

Do not silently filter failing seeds.

Do not retry until success.

Do not replace failed seeds automatically.

A known difficult seed remains useful data.

RESULT MODEL

The existing AdaptiveRunResult may be extended or composed rather than replaced.

Prefer maintaining compatibility with Milestone 2 tests.

The Milestone 3 result model should permit:

- one run result;
- its scenario metadata;
- associated telemetry;
- experiment variant identity;
- later aggregation.

Do not build Milestone 4 statistical aggregation yet.

Do not calculate confidence intervals, histograms, or large-sample percentages in this milestone.

PLAYER POLICY PRESERVATION

Do not rewrite CompletionFocusedLevel1Policy merely because telemetry makes new information available.

Telemetry-only data must not enter the policy.

Do not improve seed 1981 simply to increase seed-bank success percentage.

If the player policy must change for a real Milestone 3 architecture defect, clearly identify:

- defect;
- reason;
- smallest fix;
- effect on Milestone 2 reproducibility.

Otherwise leave the playing rules alone.

VISIBLE ADAPTIVE PLAY — FUTURE COMPATIBILITY ONLY

A future milestone may reuse the adaptive controller with the normal visible Tempest presentation so Neal can watch the controller play in real time.

This is called visible adaptive play.

Do NOT implement it now.

Milestone 3 architecture should simply avoid coupling:

player policy

to:

headless execution timing/presentation.

The policy should continue to operate conceptually as:

current snapshot
→ policy
→ PlayerInput

so that a later visible runner could potentially reuse it.

Do not add visible-mode code, CLI switches, rendering hooks, or presentation changes.

RANDOM SAMPLING DEFERRED

Do NOT implement:

- random seed generation;
- random sampling loops;
- large sample aggregation;
- statistical distributions;
- percent calculations across random runs.

Those belong to Milestone 4.

Milestone 3 uses fixed seeds only.

PERFORMANCE

Retain bounded execution.

Do not optimize prematurely.

It is acceptable to record existing elapsed/steps-per-second information in run results if already cheap.

Do not turn Milestone 3 into a performance project.

EXISTING KNOWN SEEDS

Use:

4225 — known completion fixture

1981 — known difficult/GameOver fixture

You may add a very small number of fixed seeds if needed to validate seed-bank mechanics.

Do not conduct a broad search for seeds.

Document any additional seed and why it was added.

VALIDATION REQUIREMENTS

Run bounded validation.

At minimum:

1. Existing Milestone 2 tests remain passing.

2. Fixed seed-bank execution tests.

3. Known 4225 expected deterministic completion remains reproducible unless a justified infrastructure-only representation change alters only metadata.

4. Known 1981 result remains captured rather than filtered/retried.

5. Run-level metadata tests.

6. Independent telemetry event tests.

7. Actor correlation tests for the events actually implemented.

8. Telemetry passive/no-side-effect equivalence test.

9. Deterministic repeat event-sequence test.

10. A/B pairing test by seed.

11. A/B effective-configuration/variant identity test.

12. Scenario-method metadata test.

13. Invincibility-condition metadata test using existing configuration semantics without changing production behavior.

14. Super Zapper policy metadata test.

15. Relevant existing RunOneStep/input/playback/headless tests.

16. Relevant Level 1 production tests.

17. Fresh non-incremental Release build if implementation is otherwise successful.

18. git diff --check.

If a production source file must change to expose a passive telemetry seam, identify the blast radius and add focused production-equivalence validation.

Do not run an unbounded full suite merely for ceremony unless production changes or unexpected regression evidence justify it.

DO NOT TOUCH FIRING IMPLEMENTATION

Do not modify:

- EnemyFiringGovernor;
- EnemyFiringOpportunityScheduler;
- firing default;
- raw holdoffs;
- Tanker firing;
- Spiker firing;
- projectile capacity;
- RNG ordering;
- firing CLI semantics.

Current default remains 27.34375 Hz.

Neal's manually preferred comparison around 20 Hz remains unresolved.

Milestone 3 does not resolve that question.

PROTECTED MATERIAL

Do not modify:

- TEMP/GameplayRecordings/lvl1-16.json;
- accepted campaign profile;
- screenshots;
- videos;
- ROM/reference assets;
- private scratchpads.

Do not inspect unrelated open editor files.

Do not stage or commit.

Preserve all unrelated existing worktree material.

IMPLEMENTATION LOCATION

Prefer continuing Milestone 2's test/development ownership.

If passive telemetry requires one narrow production/debug observer seam, keep it behavior-neutral and explain why test-only observation was insufficient.

Do not move the adaptive player into production gameplay classes.

Do not implement a production AI controller.

AI-LOG REQUIREMENTS

Preserve this substantive prompt as:

AI-Logs/Prompts/2026-12-14-headless-player-seed-bank-telemetry-ab-prompt.md

Create the paired report:

AI-Logs/Reports/2026-12-14-headless-player-seed-bank-telemetry-ab-report.md

Do not rewrite Milestone 1 or Milestone 2 historical reports.

Do not commit these records in this task.

REPORT REQUIREMENTS

The report must include:

1. Executive status:
   - COMPLETE FOR MILESTONE 3;
   - PARTIAL;
   - BLOCKED.

2. Starting Git state:
   - branch;
   - HEAD;
   - subject;
   - upstream;
   - ahead/behind;
   - important pre-existing worktree state.

3. Confirmation that firing checkpoint
   282992d4dee502192f92279a7fd30c0eb929cbd2
   remains the unchanged gameplay base.

4. Architecture changes:
   - seed-bank representation;
   - telemetry model;
   - observer integration;
   - A/B experiment structure;
   - result/metadata representation.

5. Exact files changed and why.

6. Confirmation of Milestone 2 policy reuse and whether any policy code changed.

7. Seed bank:
   - all fixed seeds;
   - why each exists;
   - expected/observed deterministic outcome semantics.

8. Run metadata fields.

9. Scenario-method/play-style metadata.

10. Invincibility metadata behavior.

11. Super Zapper policy metadata behavior.

12. Telemetry events actually implemented.

13. Actor correlation mechanism:
   - what identity/key is used;
   - whether it is deterministic;
   - whether it is visible to telemetry only;
   - confirmation it is unavailable to policy decisions.

14. Passive telemetry equivalence result.

15. Deterministic event-sequence repeat result.

16. Fixed seed-bank execution results for every seed.

17. A/B infrastructure:
   - base scenario;
   - variants;
   - intentionally changed configuration;
   - paired result mechanics.

18. Any A/B smoke run:
   - purpose;
   - exact values;
   - seed count;
   - results;
   - explicit statement that no arcade-fidelity/statistical conclusion is drawn.

19. Existing Milestone 2 fixture regression:
   - seed 4225;
   - seed 1981;
   - whether prior results remain reproduced.

20. Relevant focused test results with exact counts.

21. Regression validation.

22. Release build and git diff --check.

23. Performance observations only if measured incidentally.

24. Known limitations.

25. Explicitly deferred:
   - random seeds;
   - randomized aggregation;
   - large-sample statistics;
   - preserve-enemies policy;
   - deliberate-death policy;
   - invincibility experiment;
   - additional Zapper strategies;
   - harder-level policy work;
   - visible adaptive play;
   - actual firing-cadence calibration experiment.

26. Recommended Milestone 4 next step based on actual findings.

27. Explicit confirmation:
   - no interactive game launched;
   - no visible adaptive mode implemented;
   - no gameplay recording modified;
   - no firing behavior changed;
   - no commit;
   - no push.

SUCCESS CONDITION

Milestone 3 succeeds if the existing adaptive player can be run reproducibly across a small fixed seed bank, produce independent deterministic telemetry that does not alter gameplay, and support paired A/B execution where the same seed/scenario/policy can be compared under explicitly different configuration variants.

The policy must remain independent from telemetry.

The infrastructure must preserve future scenario-selected non-optimal play.

Do not declare Milestone 3 successful merely because data structures compile.

Exercise the complete fixed-seed experiment path.

Do not perform the actual enemy-firing statistical calibration yet.

Stop after bounded implementation, validation, paired AI-Log records, and report.

Do not commit.

Do not push.

TEMPEST-END-HEADLESS-PLAYER-SEED-BANK-TELEMETRY-AB