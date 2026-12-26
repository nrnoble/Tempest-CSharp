# Tempest C# - Headless Test Performance and Deterministic Level Reproduction Investigation

## Mandatory Task Integrity

Read the entire user-provided task before taking any action.

Before using tools, reading files, executing commands, or performing repository operations:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete standalone token begins with `TEMPEST-END-`.
3. The suffix must contain only uppercase ASCII letters, digits, and hyphens.
4. Automatically appended VS Code context, tagged files, reminders, or attachment metadata may follow the user's completion token without invalidating it.
5. This check detects truncated or incomplete user tasks, not appended agent context.

If the token is missing, malformed, duplicated, or incomplete, stop before any project or repository action.

Follow `.github/copilot-instructions.md` and established Tempest project conventions.

Ignore unrelated open editor files and do not interpret their contents as task instructions.

## Objective

Perform one bounded, read-only investigation covering four related questions:

1. Why does VS Code Copilot sometimes spend approximately 10 minutes preparing before running the first headless Test Player test?
2. Why did a previously observed approximately 3-second campaign execution increase to approximately 50–60 seconds?
3. Which game, random-generator, and Test Player states carry across levels and influence subsequent behavior?
4. What is the smallest reliable way to reproduce a failure at a specific level without replaying the entire preceding campaign?

Example:

A headless Test Player campaign starts at Level 1 using seed 1235.

The Test Player dies on Level 87.

Neal wants to launch the visible Test Player directly at Level 87 and reproduce the same behavior, preferably using the original seed and inherited state.

The goal is a reliable, maintainable development workflow.

**Investigation only. Do not implement changes.**

## 1. Scope and evidence requirements

Use the current active Tempest C# source.

Inspect relevant existing:

- Headless Test Player entry points.
- Command-line options.
- Campaign execution paths.
- Adaptive controller implementation.
- Random-number generation.
- Level initialization and transitions.
- Player and controller state.
- Existing deterministic recording/playback infrastructure.
- Existing diagnostic and regression-testing infrastructure.
- Relevant historical reports and available execution logs.

Avoid broad repository exploration.

Do not assume the original 3-second and newer 50–60-second runs were equivalent.

Distinguish:

- Directly measured facts.
- Current-source findings.
- Historical observations.
- Plausible explanations.
- Unverified hypotheses.

Do not modify production code, tests, configuration, Git history, or existing recordings.

## 2. Headless test setup and execution workflow

Determine exactly how the existing headless Test Player is launched.

Identify:

1. The relevant project or executable.
2. The normal command-line arguments.
3. How the starting level is selected.
4. How the ending level is selected.
5. How the random seed is supplied.
6. How the adaptive controller is activated.
7. How starting lives and other relevant options are configured.
8. How execution limits are applied.
9. Where results and diagnostic output are written.
10. Whether a build is required before each run.

Document one canonical command using the current implementation.

Do not invent command-line options.

### Copilot preparation overhead

Neal previously observed approximately 10 minutes of preparation before the first headless test began.

Investigate whether existing logs establish how that time was spent.

Potential contributors include:

- Repeated discovery of the test entry point.
- Repeated investigation of command-line options.
- Unnecessary builds.
- Test harness preparation.
- Temporary diagnostic programs.
- Repeated preliminary validation.
- Broad source searches.
- Excessive report preparation.
- Tool startup or command delays.

These are hypotheses, not established causes.

Determine whether the repository already contains sufficient documentation for a fresh VS Code Copilot session to run headless tests directly.

If preparation time cannot be reconstructed from available evidence, say so.

Do not fabricate a timing breakdown.

Recommend the smallest practical improvement to the documented testing workflow.

Do not implement that improvement during this investigation.

## 3. Headless execution performance

Investigate the reported change from approximately 3 seconds to 50–60 seconds for a campaign through all 99 levels.

Determine whether the historical measurements represent comparable workloads.

Inspect relevant differences in:

- Debug versus Release execution.
- Direct executable versus `dotnet run`.
- Build-inclusive versus execution-only timing.
- Headless versus visible execution.
- Diagnostic logging and telemetry.
- Controller decision complexity.
- Enemy/projectile prediction calculations.
- Simulation tick counts.
- Campaign completion behavior.
- Test harness overhead.
- Seed selection.
- Execution limits.
- Any other source-supported factor.

### Measurement

Prefer existing benchmark results and logs.

If necessary, perform a small number of bounded, non-mutating headless measurements using the existing executable and supported options.

Do not create new benchmark infrastructure.

Do not run a broad seed sweep.

Do not repeatedly build the solution.

Separate:

1. Build/startup time.
2. Actual simulation execution time.
3. Total simulated ticks.
4. Logging/reporting overhead where measurable.

If practical, report simulation throughput as ticks per second.

Do not compare runs with different simulated workloads as though they were equivalent.

If the original 3-second configuration cannot be reconstructed, explicitly state that the historical slowdown cannot be conclusively attributed.

Avoid speculative performance optimization recommendations.

## 4. Random seed behavior

Trace the current random-number generator implementation.

Determine:

- Where the seed is applied.
- Whether one RNG instance is shared across the campaign.
- Whether RNG state persists between levels.
- Whether levels reseed independently.
- Which gameplay operations consume random values.
- Whether controller decisions consume randomness.
- Whether starting directly at a higher level changes the random sequence.
- Whether the RNG exposes sufficient state for deterministic restoration.

Explain why the same seed may produce different behavior when:

A. Starting at Level 1 and progressing naturally to Level 87.

B. Starting directly at Level 87 using the same seed.

Identify the actual current-source cause.

Do not assume RNG state is the only difference.

## 5. Cross-level inherited state

Trace the normal level-completion and next-level initialization paths.

Determine which state is:

- Preserved.
- Reset.
- Recomputed.
- Randomized.
- Dependent on the preceding level.

Examine at least:

### Player state

- Blaster lane.
- Blaster position.
- Remaining lives.
- Score.
- Extra-life thresholds or awards.
- Super Zapper availability.
- Input state.
- Any relevant movement or firing state.

### Game state

- RNG state.
- Simulation counters.
- Enemy-generation state.
- Level-transition state.
- Persistent timers.
- Other campaign state that can affect subsequent gameplay.

### Adaptive Test Player state

- Current target.
- Offensive/defensive decision state.
- Movement commitments.
- Threat predictions.
- Internal timers or cooldowns.
- Any other state retained across levels.

For each relevant variable, identify its owner and the source location responsible for preserving or resetting it.

Do not infer persistence merely because a field exists.

### Blaster starting lane

Answer explicitly:

1. Does the Blaster begin each level in a fixed lane?
2. Does its lane carry over from the previous level?
3. Can the preceding exit/approach sequence determine the next starting lane?
4. Does direct-level initialization differ from natural campaign progression?
5. Can a different starting lane change adaptive controller decisions and subsequent gameplay?

Distinguish demonstrated implementation behavior from plausible gameplay consequences.

## 6. Deterministic reproduction requirements

Evaluate how to reproduce this scenario:

- Campaign starts at Level 1.
- Seed is 1235.
- A death occurs on Level 87.
- Neal wants to start directly at Level 87 and observe the same death using the visible Test Player.

Determine the minimum state required to reproduce the original Level 87 behavior.

Consider:

### Option A: RNG-state restoration

Restore the RNG state recorded at Level 87 entry.

Determine whether that is sufficient or whether other inherited state prevents exact reproduction.

### Option B: Level-entry checkpoint

Capture and restore the necessary simulation and controller state at a level boundary.

Determine:

- What must be serialized.
- What can be reconstructed.
- Which existing components could be reused.
- How to preserve deterministic continuation.
- How to avoid coupling checkpoint data to unrelated rendering systems.

### Option C: Recorded-input playback

Evaluate reuse of the existing deterministic recording/playback infrastructure.

Determine whether recorded controller input can reproduce the original event when combined with a suitable starting state.

Distinguish:

- Re-running the adaptive controller from a restored state.
- Replaying the exact recorded inputs from the original run.

Explain the advantages and limitations of each.

## 7. Recommended reproduction workflow

Recommend the smallest maintainable solution that would let Neal:

1. Run a normal headless campaign.
2. Identify a death or runtime failure.
3. Select the affected level.
4. Launch the visible game directly at the relevant state.
5. Observe the Test Player reproducing the behavior.
6. Optionally inspect or replay the same event repeatedly.

Prefer existing C#/.NET infrastructure.

Avoid external binaries, new programming languages, or unrelated frameworks.

Do not introduce seed-specific behavior or special cases for particular levels.

The solution must work generically across campaign levels and seeds.

If full checkpoints are unnecessary because a smaller existing mechanism can reproduce the same state, recommend that smaller mechanism.

Do not assume checkpoint implementation is required before completing the source analysis.

## 8. Bounded validation

This is a read-only investigation.

Permitted:

- Source inspection.
- Existing log/report inspection.
- Small, bounded, non-mutating headless measurements.
- Existing test execution if necessary to answer a specific question.

Not permitted:

- Production modifications.
- Test-source modifications.
- New checkpoint implementation.
- New playback functionality.
- Broad seed sweeps.
- Long campaign stress tests.
- Unrelated performance optimization.
- Git staging, commits, or pushes.
- Interactive game launch.

Use explicit time, tick, iteration, and process bounds.

If a measurement becomes expensive or stalls, stop and report the limitation.

Do not spend substantial time recreating historical benchmarks whose exact configuration is unavailable.

No screenshots, video frames, or image analysis are authorized.

## 9. Deliverable

Save the substantive prompt and a concise investigation report under:

- `AI-Logs/Prompts/`
- `AI-Logs/Reports/`

Use descriptive date-prefixed paired filenames.

The report must contain:

### A. Executive findings

Answer the four investigation questions directly.

### B. Canonical headless command

Provide the actual supported command and explain its arguments.

### C. Preparation overhead

Identify measured or documented causes of setup delays.

Separate established causes from speculation.

### D. Execution performance

Compare available historical and current measurements.

Include build time, simulation time, and simulated ticks where available.

Explain whether the reported slowdown is confirmed under equivalent conditions.

### E. RNG behavior

Explain seed initialization, consumption, and cross-level persistence.

### F. Inherited state inventory

Provide a concise table of relevant player, game, and controller state.

Identify what persists and what resets.

### G. Blaster starting lane

Explicitly answer whether starting lane influences direct-level reproducibility.

### H. Reproduction alternatives

Compare RNG restoration, level-entry checkpoints, and recorded-input playback.

Identify the smallest reliable solution.

### I. Recommended implementation plan

Provide a bounded implementation recommendation with:

- Required components.
- Expected source locations.
- Validation strategy.
- Manual acceptance requirements.
- Main regression risks.

Do not implement the plan.

### J. Unresolved questions

List only uncertainties that materially affect the recommended solution.

## 10. Completion criteria

Finish when:

1. The headless launch workflow is documented.
2. Available evidence concerning the 10-minute preparation delay is evaluated.
3. The 3-second versus 50–60-second execution difference is assessed.
4. RNG initialization and persistence are explained.
5. Relevant cross-level inherited state is identified.
6. Blaster starting-lane behavior is established.
7. Direct-level reproduction limitations are explained.
8. A practical deterministic reproduction approach is recommended.
9. No production or test implementation changes have been made.
10. No commit or push has occurred.

Provide a concise final summary and report path.

**Stop after the investigation. Neal will review the findings before authorizing implementation.**

TEMPEST-END-HEADLESS-PERFORMANCE-STATE-REPRODUCTION-INVESTIGATION