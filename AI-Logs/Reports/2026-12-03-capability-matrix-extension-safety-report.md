# Tempest Capability Matrix and Level 33+ Extension-Safety Report

Date: 2026-12-03

## Executive summary

PASS for a bounded capability-matrix expansion and Level 33+ extension-safety
documentation milestone.

The successful `LevelPolicyValidator` experiment remains intact. Its inventory
now exposes more source-derived dimensions, including independent ROM-policy,
tuning, enemy-envelope, cargo, canonical-presentation, palette, movement,
lane-angle, reconstruction, and terminal relationships. The existing
per-level wave selectors remain authoritative.

The semantic-adapter negative conclusion remains preserved: no universal wave
policy, `IWavePolicy`, equivalent dispatcher, or per-level selector migration
was implemented.

The stale project-instruction checkpoint was corrected from Levels 1-23/
Level 24+ unsupported to Levels 1-32/Level 33+ unsupported.

No gameplay behavior or deterministic assets changed.

## Starting Git state and synchronization

- Starting branch: `experiment/architecture-redesign`.
- Starting HEAD: `0d76e904faabd72630d50e52a42420903ca81020`.
- Normal `git fetch --prune --tags` passed.
- Experiment upstream remained aligned:
  - HEAD versus `origin/experiment/architecture-redesign`: 0 ahead / 0 behind.
  - HEAD versus `origin/master`: 0 ahead / 0 behind.
- Pre-existing tracked modifications remained in
  `.github/copilot-instructions.md` and the Level 30/31 closeout reports.
- Extensive unrelated untracked prompts, reports, Process Audits, Session
  Thoughts, reference files, and protected local/user assets remained untouched.
- No merge, rebase, pull, reset, clean, stash, switch, stage, commit, or push
  was performed.
- The substantive prompt was preserved at
  `AI-Logs/Prompts/2026-12-03-capability-matrix-extension-safety-prompt.md`.

## Authority and first/second experiment conclusions

The task preflight found exactly one valid standalone completion token:
`TEMPEST-END-CAPABILITY-MATRIX-EXTENSION-SAFETY-20261203`.

Read required authority, experiment plans, reports, and the current source
surface. The accepted checkpoint is Levels 1-32, Level 32 terminal, and
Level 33+ unsupported.

Preserved conclusions:

- First experiment: `LevelPolicyValidator`, capability inventory, focused tests,
  and construction invariants are useful and source-backed.
- Second experiment: a universal semantic wave-policy adapter would relocate
  compatibility branching and obscure genuine heterogeneous decisions.
- Existing per-level `LevelNWaveSelection` classes and explicit compatibility
  flags remain authoritative.

No visual or protected gameplay evidence was inspected.

## Existing capability-inventory findings

The original inventory recorded:

- displayed/effective gameplay parameter level;
- primary exact ROM wave policy;
- Flipper pivot geometry;
- lane-angle metadata presence/count;
- Level 11 parameter baseline;
- terminal status.

It did not expose enough dimensions to answer source-backed review questions
about complete supply/envelopes, species bounds, cargo, tuning, canonical
presentation, palette, independent reconstruction policy, or combined policy
responsibilities.

The inventory is generated at runtime from current `LevelConfiguration`,
reflection over public exact `UsesLevelN...RomWavePolicy` properties, and
reflection over public static wave-selection constants. It is not a second
hand-maintained level database.

It also retains important distinctions:

- Level 28 reports the paired 27/28 policy and effective wave-selection level
  28.
- Level 31 reports its Level 31 policy together with the independent Level 11
  parameter baseline.
- Level 32 reports the Level 32 policy, Level 11 baseline, and independent
  Level 16 cargo reuse.
- Level 15 reports the Level 11 parameter baseline without the Level 11 ROM
  wave policy.
- repeated shape and second-cycle palette remain independent from gameplay
  policy reuse.

Dimensions left unresolved or documented only are Egg/reserve timing nuances,
cargo identity weighting, lifecycle identity semantics, and exact variable
whole-wave sequences. These belong to source-backed tests and existing
per-level selectors rather than a speculative universal matrix.

## Implementation

Expanded `LevelPolicyCapability` with:

- exact primary policy list and effective wave-selection level;
- ordinary supply;
- physical/active envelope constants;
- species minimum/maximum constants;
- Tanker cargo types;
- below-rim program;
- lane-angle metadata;
- Level 11 baseline;
- Level 16 cargo reuse;
- generic reconstruction;
- canonical presentation owner, shape row, and palette cycle;
- holdoff, enemy-shot capacity, and enemy-bullet speed.

No game loop, actor, RNG, configuration construction, recording, rendering,
or progression behavior was changed.

Added [TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md](../../TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md).

Corrected the stale checkpoint in
[copilot-instructions.md](../../.github/copilot-instructions.md) and updated the
future-composition reminder to Level 33+.

## Tests changed

Added capability assertions to `LevelPolicyValidatorTests` for:

- independent Level 15 baseline/policy separation;
- Level 28 paired-policy/presentation/palette relationships;
- Level 31 baseline/presentation separation;
- Level 32 baseline/cargo/presentation/lane-angle relationships;
- 32-level completeness and resolved tuning/presentation dimensions.

Existing historical Level 28, 31, and 32 production tests remain unchanged.

## Test-coverage mapping

The existing test suite remains milestone-oriented and is intentionally
preserved. The guide maps future work to:

- `LevelPolicyValidatorTests`;
- `LevelConfigurationTests`;
- representative Level 28/31/32 production tests;
- `CampaignProfileTests`;
- canonical presentation/repeated-shape tests;
- existing Level1-16 recording/profile gates.

This is documentation/test ownership mapping, not reflection-based brittle test
name coupling.

## Level 33+ guide summary

The guide requires independent identity, evidence, composition, cargo,
movement, tuning, lifecycle, presentation, metadata, deterministic, and manual
acceptance decisions. It explicitly prohibits:

- using neighboring levels as proof;
- flattening independent compatibility responsibilities;
- universal wave-policy abstraction;
- preconfiguration of Level 33.

## Stale project-instruction correction

Verified discrepancy:

- stale: Levels 1-23 accepted, Level 23 terminal, Level 24+ unsupported;
- accepted durable notes and Level 32 closeout: Levels 1-32 accepted,
  Level 32 terminal, Level 33+ unsupported;
- current production source/progression and tests enforce the Level 32 boundary.

Updated only the checkpoint and directly dependent future-Level 33 composition
wording.

## Production-catalog separation decision gate

Findings:

1. A catalog could clarify ownership, but it would duplicate or move the same
   static level constructions rather than introduce a proven semantic source.
2. Level construction contains static-reference chains and compatibility
   inheritance. Moving it requires equivalence tests before initialization
   order or source-time object identity is considered safe.
3. A catalog would provide a clearer registration/retrieval point, but
   `LevelProgression` would remain another explicit chain unless migrated too.
4. The benefit is modest compared with the validation and review value of the
   capability inventory.
5. Conversion helpers and compatibility flags would need a separate, deliberate
   home; moving them without clear ownership would increase complexity.
6. The move is mechanically plausible only after equivalence tests cover object
   identity, static initialization order, progression, and all 32 definitions.

Recommendation for the next architecture milestone:
**CAPABILITY SAFETY ONLY**.

The capability inventory and validator are useful, but catalog separation offers
insufficient demonstrated benefit and exposes avoidable migration risk before
further equivalence protection is added.

## Validation

- Focused validator tests: PASS, 7/7.
- Configuration and representative 28/31/32/campaign gate: PASS, 47/47.
- Full solution suite: PASS, 2,273/2,273.
- Fresh non-incremental Release build: PASS, 0 warnings and 0 errors.
- `git diff --check`: PASS.
- `git diff`/status review: intended source, test, instruction, guide, prompt,
  and report paths remain distinguishable from pre-existing unrelated work.
- Interactive game: NOT RUN.
- Visual assets/recordings: NOT MODIFIED OR INSPECTED.

## Deterministic compatibility

No simulation, actor, rendering, RNG, recording, or progression source changed.
The focused campaign/profile gate and full suite pass. No accepted recording or
profile was regenerated or rewritten.

## Files changed

- `src/Tempest.Game/Levels/LevelPolicyValidator.cs`
- `tests/Tempest.Game.Tests/LevelPolicyValidatorTests.cs`
- `.github/copilot-instructions.md`
- `TEMPEST-LEVEL33-EXTENSION-SAFETY-GUIDE.md`
- `AI-Logs/Prompts/2026-12-03-capability-matrix-extension-safety-prompt.md`
- this report

## Final Git state

- Branch: `experiment/architecture-redesign`.
- HEAD: `0d76e904faabd72630d50e52a42420903ca81020` (unchanged).
- Upstream remains 0 ahead / 0 behind.
- No index/staging changes were created by this milestone.
- Pre-existing tracked modifications and untracked unrelated files remain
  untouched.
- No commit or push was performed.

## Unresolved issues

- Exact whole-wave variable species sequences remain owned by existing
  per-level selectors.
- Egg/pending-cargo and lifecycle identity semantics remain source/runtime
  domains rather than matrix fields.
- Manual gameplay acceptance is not claimed.
- Catalog separation remains deferred.

## Required final recommendation

**CAPABILITY SAFETY ONLY**

The matrix, validator, tests, stale-instruction correction, and Level 33+
guide improve clarity and extension review without increasing runtime
complexity. Catalog separation should not be attempted in the next milestone
unless a separate, concrete ownership problem demonstrates enough benefit to
justify static-construction equivalence risk.
