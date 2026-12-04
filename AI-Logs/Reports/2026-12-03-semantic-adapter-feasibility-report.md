# Tempest Semantic-Adapter Feasibility Experiment Report

Date: 2026-12-03

## Executive summary

**STOP AT VALIDATOR.** A semantic wave-policy facade could theoretically delegate to existing level selectors, but the current source-level evidence does not justify a prototype or migration. The current compatibility graph is too heterogeneous: primary selection, cargo admission, cargo movement, development baselines, species admission, terminal conversion, and repeated-presentation behavior are separate decisions and are intentionally combined in several levels.

The existing concrete selector flags are more auditable than a semantic adapter that would require broad capability schemas or compatibility exceptions. No implementation was authorized. No production, test, configuration, rendering, recording, or authority document was changed.

## Starting Git state

- Starting branch: `experiment/architecture-redesign`
- Starting HEAD: `0d76e904faabd72630d50e52a42420903ca81020`
- Remote upstream: `origin/experiment/architecture-redesign`
- `origin/master`: `0d76e904faabd72630d50e52a42420903ca81020`
- Fetch: `git fetch --prune --tags` passed.
- Synchronization:
  - `HEAD...origin/experiment/architecture-redesign`: 0 ahead / 0 behind
  - `origin/master...origin/experiment/architecture-redesign`: 0 ahead / 0 behind
- Starting worktree: pre-existing tracked edits remained in `.github/copilot-instructions.md` and Level 30/31 closeout reports. Extensive unrelated untracked AI-Logs, process-audit, session-thought, reference, scratch, and protected-user assets remained untouched.
- No merge, rebase, pull, reset, clean, stash, file overwrite, stage, commit, or push was performed.

## Authority and freshness

The task was preflighted with exactly one valid standalone completion token:
`TEMPEST-END-SEMANTIC-ADAPTER-FEASIBILITY-20261203`.

Required authority documents and reports were reviewed for this experiment:

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-POST-LEVEL32-ARCHITECTURE-EXPERIMENT-PLAN.md`
- `TEMPEST-ARCHITECTURE-ASSESSMENT.md`
- `AI-Logs/Reports/2026-12-03-architecture-validator-experiment-report.md`
- `AI-Logs/Reports/2026-12-03-level32-final-closeout-report.md`

Current authority establishes:

- accepted production Levels 1-32;
- Level 32 as terminal;
- Levels 33+ unsupported;
- frozen earlier-level behavior;
- the validator/capability experiment as a successful narrow first experiment;
- semantic-adapter migration as deferred and not yet established as beneficial.

One historical stale checkpoint remains in `.github/copilot-instructions.md`: it states Levels 1-23 accepted and Level 24+ unsupported. It conflicts with the later durable development notes and closeout. This experiment did not edit it because stale correction was outside scope.

The plan and assessment contain the Level 32 architecture hypothesis and recommend a bounded semantic adapter experiment, but they do not themselves authorize a migration or override accepted behavior.

Protected files and visual assets were not inspected. `TEMP/myNotes.md` was not read.

## Source-level consumer inventory

### Primary wave-policy configuration

`LevelConfiguration` exposes 24 public `UsesLevelNRomWavePolicy` properties, plus development-baseline, cargo-reuse, reconstruction, presentation, tuning, and movement properties ([LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs)).

The existing selector properties are deliberate compatibility evidence:

- Level 28 sets both `UsesLevel27RomWavePolicy` and `UsesLevel28RomWavePolicy`; it is not an accidental dual-selector case ([LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs)).
- Level 31 combines `UsesLevel11ParameterDevelopmentBaseline` with `UsesLevel31RomWavePolicy` ([LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs)).
- Level 32 combines `UsesLevel11ParameterDevelopmentBaseline`, `UsesLevel32RomWavePolicy`, and `UsesLevel16FlipperCargoReuse` ([LevelConfiguration.cs](../../src/Tempest.Game/Levels/LevelConfiguration.cs)).
- Level 15 uses the Level 11 parameter baseline without the Level 11 ROM wave policy.

The validator inventory currently reflects these distinctions but does not erase them ([LevelPolicyValidator.cs](../../src/Tempest.Game/Levels/LevelPolicyValidator.cs)).

### Main selection consumer

`TempestGame` contains the largest policy-dispatch surface. Its production enemy construction path separately dispatches:

- original enemy species selection;
- cargo-Flipper admission;
- ordinary species admission;
- minimum and maximum species counts;
- physical and active enemy-envelope limits;
- Tanker cargo identities;
- Tanker cargo movement programs;
- baseline policy reuse;
- reconstruction and terminal conversion;
- Level 27/28 compatibility pairing.

Representative code is concentrated in `TrySelectLevel3...`, the cargo hatch/admission path, maximum-count resolution, and cargo release/materialization logic ([TempestGame.cs](../../src/Tempest.Game/TempestGame.cs)).

The selection switch must retain the exact selector that owns the effective algorithm. Passing a generic random callback and species counts through one interface could reduce a single call site, but those calls have materially different state signatures and policy semantics. A wrapper would therefore need either a large operation surface or hidden delegation.

### Cargo movement consumers

`Tanker.GetCargoMovementProgram` performs explicit policy-family resolution across 25-state and straight-07, repeated-24, Flipper-cargo reuse, player-relative, and height-dependent routes ([Tanker.cs](../../src/Tempest.Game/Gameplay/Tanker.cs)).

Cargo movement is not reducible to the primary ROM wave-policy alone:

- Level 16 cargo reuse is an independent policy flag.
- Level 27/28 pair into repeated-24 behavior.
- Level 31 repeats Level 15 movement behavior.
- Level 32 repeats Level 16 movement behavior while using its own ROM selector.
- Several later levels share straight-07 but are legally separate policies.

### Existing selector authority

The `LevelNWaveSelection` classes remain the authoritative per-level source for supply, species minima/maxima, envelope, cargo, minimum-satisfaction behavior, and deterministic random selection signatures.

Existing static selector behavior is already explicit and mechanically auditable. A semantic adapter would initially be a delegate/facade over these classes, while every compatibility combination would still need provenance metadata.

## Representative levels

The representative set was selected from actual source coverage:

- **Level 1:** simple baseline and accepted deterministic first-cycle behavior.
- **Level 7:** ROM policy, Tanker cargo, and ordinary-Flipper exclusion.
- **Level 11/27:** repeated-shape/compatibility behavior and development-baseline reuse.
- **Level 28:** intentional Level 27/28 pair; it is a deliberately combined compatibility policy.
- **Level 31:** development baseline combined with a distinct Level 31 ROM selector and Level 15 tuning/presentation reuse.
- **Level 32:** Level 32 ROM selector combined with Level 11 baseline, Level 16 cargo reuse, repeated shape, terminal behavior, and lane-angle metadata.

No other level was needed to establish the abstraction decision because these cases cover the major combinations and dispatch families.

## Semantic information actually required

Consumers need at least:

- primary ROM policy identity;
- Level 11 development baseline capability;
- ordinary and cargo species admission;
- physical and active enemy envelope;
- required minima and maxima;
- current active counts;
- cargo identity and cargo movement strategy;
- cargo capacity and hatch admission;
- generic death reconstruction;
- terminal Spiker conversion;
- explicit per-level provenance for tests and diagnostics.

This is not one single Boolean or enum. It is a graph of independent capabilities and policy authorities.

## Dispatch/complexity comparison

Using targeted source searches:

- `TempestGame.cs`: 316 textual references to `UsesLevelNRomWavePolicy` or nearby level policy identities in policy/selection context.
- `LevelConfiguration.cs`: 86 textual policy/property references.
- `Tanker.cs`: 13 policy-branch references.
- `LevelPolicyValidator.cs`: 2 policy-dispatch references, used only for validation.

These counts are source inventories rather than a claim that every match is an independent runtime branch. They demonstrate substantial concrete-policy orchestration.

A semantic adapter could remove only a few dispatch sites by returning an already selected static selector interface. It would not remove:

- the need to distinguish Level 28's paired policy;
- the need to distinguish Level 31's baseline-plus-31 combination;
- the need to distinguish Level 32's baseline-plus-32-plus-cargo combination;
- the need for cargo movement, reconstruction, presentation, and tuning policies;
- the exact static-selector class used as the provenance authority.

Most proposed `IWavePolicy` operations would therefore return to a dispatcher:

```text
LevelConfiguration
  -> current compatibility flags
  -> static selector selected
  -> generic semantic operation
```

That moves the existing selector ladder into adapter resolution and leaves the compatibility exceptions visible but obscured behind one interface.

## Feasibility gate

### A. Can the abstraction be semantic?

**NO for a universal wave policy as a small clean interface.**

Consumers require policy-specific admission, supply, envelope, cargo, and species-selection operations. A narrow interface can represent one operation family, but no universal semantic interface was identified that would remove the need for most concrete level knowledge.

### B. Can provenance remain explicit?

**YES at a technical level.** Existing `LevelNWaveSelection` classes could remain named delegates and be recorded in adapter metadata.

However, explicit provenance for every consumer would require retaining all 24 primary policy identities plus combined baseline/cargo/presentation policies. This is evidence that provenance adds value but would not necessarily simplify the configuration.

### C. Can compatibility remain explicit?

**YES only through compatibility metadata or an exception set.**

The Level 27/28 pair, Level 31 combination, and Level 32 combination could be represented explicitly, but that would preserve the existing compatibility shape rather than remove it.

### D. Does consumer complexity decrease?

**NO.** No representative consumer migration is justified. The adapter would have to encode or delegate through the same selector combinations, and the existing direct static calls are easier to audit. The concrete source has no clear small semantic operation that all 32 levels consume without compatibility special cases.

### E. Can deterministic behavior remain untouched?

**YES technically,** because a delegating adapter could preserve existing static methods and RNG call order. It was not implemented, so no deterministic behavior changed. No accepted recording or profile was run or regenerated.

## Prototype authorization

**NOT AUTHORIZED.** The feasibility gate is not clean:

- A: materially uncertain;
- B: possible;
- C: possible only with explicit compatibility metadata;
- D: negative;
- E: possible without implementation.

The anti-success-bias rule applies: adapter implementation would likely merely relocate level/selector branching or introduce opaque flags.

No prototype, test, or representative consumer migration was attempted.

## Tests and validation

No implementation occurred, so no source/test changes or focused test run were required.

Validation status:

- focused adapter tests: **NOT RUN** — no prototype
- `LevelPolicyValidatorTests`: **NOT RUN** — no implementation
- relevant wave/configuration tests: **NOT RUN** — no implementation
- Level 28/31/32 contracts: **NOT RUN** — no implementation
- accepted deterministic campaign/profile: **NOT RUN** — no implementation
- full solution suite: **NOT RUN** — no implementation
- Release build: **NOT RUN** — no implementation
- `git diff --check`: repository has no implementation diff; not run

This is a read-only feasibility result, not a production or validation PASS.

## Deterministic equivalence

No behavior changed, so deterministic equivalence was preserved by non-action. This does not establish that a future adapter would preserve determinism. A prototype remains blocked until the feasibility gate A/D is resolved.

## Unresolved questions

- Which semantic operation can be shared across a meaningful set of consumers without recreating per-level dispatch?
- Can the 24 policy identities be expressed as immutable capability data without duplicating their static selector behavior?
- Is a narrow façade for only original-type selection materially easier than direct static selector calls?
- Would an adapter remove any concrete level knowledge from the main hatch/admission consumer, or simply centralize it?
- Is a separate capability matrix more valuable than adapter migration?

## Final Git state

- Branch: `experiment/architecture-redesign`
- HEAD: `0d76e904faabd72630d50e52a42420903ca81020`
- Upstream tracking remains synchronized.
- No stage or commit was performed.
- Existing pre-existing tracked and untracked work remains untouched.
- Added this report and the paired prompt as untracked AI-Log files.
- No production or test files changed.

## Recommended architecture decision

**STOP AT VALIDATOR**

The validator and capability inventory are valuable. Semantic adapters mostly relocate concrete selector and compatibility branching, require a large capability surface, and provide no demonstrated consumer-complexity benefit.

Recommended next action:

- retain `LevelPolicyValidator` and its capability inventory;
- retain the existing per-level `LevelNWaveSelection` classes and explicit compatibility flags;
- do not migrate a production catalog or wave-policy abstraction;
- return to the Level 33 planning gate after any separately authorized closeout decisions.

No interactive-game command was provided because manual gameplay was neither necessary nor authorized.
