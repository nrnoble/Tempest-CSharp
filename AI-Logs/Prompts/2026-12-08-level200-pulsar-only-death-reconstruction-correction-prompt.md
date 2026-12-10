# Level 200 Pulsar-Only Death/Reconstruction Isolation Correction

## Task class and scope

Bounded DEVELOPMENT-ONLY correction / bugfix. Correct the Level 200 Pulsar-only
diagnostic so its enemy identity and eligibility remain Pulsar-only through
Blaster death, reconstruction, re-entry, and resumed admission. Do not change
Pulsar behavior or pulse timing, Levels 1-99 production behavior, or the
accepted presentation-owner correction. Do not stage, commit, push, or launch
interactive Tempest. Manual verification remains Neal's responsibility.

## Accepted diagnostic baseline

- Production Levels 1-99 are accepted and frozen; Level 99 is terminal and
  Level 100+ is unsupported.
- Level 200 is direct-start-only and DEVELOPMENT-ONLY, outside campaign
  progression, with 25 total Pulsar identities, `MaximumPulsars = 3`, no
  Tankers/cargo or other enemy species, normal player death/re-entry, normal
  completion and tube exit, and no Level 201.
- Displayed identity is 200; effective presentation environment is Level 17;
  canonical presentation owner is Level 1. Presentation reuse must not select
  enemies or reconstruct gameplay configuration.
- Preserve the current Pulsar movement, pulse accumulator step, lane-flip
  interval, threshold, firing, rendering and palette; no fidelity correction.

## Defect and objective

Neal reports Level 200 starts with Pulsars only and no Tankers, but Tankers can
appear after the first ordinary Blaster death and re-entry. Treat the apparent
Level 17 fallback as a hypothesis. Identify the earliest incorrect state
transition and correct the narrowest safe layer so every unresolved identity
remains a Pulsar permanently. Do not hide Tankers at rendering or actor-factory
time.

Before changing production behavior, add and run a deterministic Level 200
production-path reproduction: direct startup, real Pulsar admission, ordinary
player death, full death processing/reconstruction/re-entry, resumed admission,
and enough fixed steps for reconstructed enemies to hatch. Reproduce the
Tanker actor or the earlier identity corruption that deterministically leads to
it.

Trace current configuration and displayed identity, effective presentation
identity, diagnostic policy, ledger identity/state, species-selection clearing
and re-selection, reserve/Egg/admission/factory behavior, Tanker eligibility
and cargo, death/re-entry setup, Super Zapper, and identity/actor agreement.
Keep the 25 original identities, diagnostic configuration, no-cargo policy,
Pulsar-only eligibility, and Level 17 presentation distinct.

## Correctness and regressions

After first and second Blaster deaths, preserve the installed Level 200
configuration and ledger; retain Pulsar type commitments without rerolling;
introduce no Tanker, Tanker cargo, Flipper, Fuseball or Spiker; keep all Eggs
and pending identities Pulsar; conserve exactly 25 obligations; and retain the
maximum of three active Pulsars. Preserve ordinary player death/re-entry,
Super Zapper accounting, completion only after all obligations resolve,
normal Blaster exit, terminal behavior, and no Level 201/campaign progression.
Rendering of tube, player, Eggs and Pulsars must remain exception-free, with no
Tanker geometry.

Do not globally change production identity retention. Protect Level 17
configuration, presentation, Tanker eligibility and death reconstruction;
Pulsar production behavior; Level 99 terminal behavior; accepted death/
reconstruction contracts; and campaign/profile/recording results.

Add first- and second-death production-path tests and a deterministic headless
simulation-plus-presentation smoke path spanning startup, approach/admission/
hatching/rendering, two full death/re-entry cycles and resumed admission. Cover
five simulated seconds after each relevant transition and enough updates to
cross the reported failure point. Add or extend initial identity, cargo/species,
actor factory, Super Zapper, completion/exit, and production-isolation tests as
needed. Use fixed-step updates; do not claim the smoke proves Pulsar fidelity.

## Validation order

Run the pre-fix deterministic reproduction first, then the mechanism test,
first-death, second-death, post-reentry actor/admission, simulation-plus-
presentation smoke, Level 200 completion/exit, Level 17 frozen regressions,
Pulsar and Tanker production regressions, Level 99 isolation, accepted
campaign/profile/recording gate, directly affected lifecycle tests, full
solution suite, fresh non-incremental Release build, and `git diff --check`.
Use bounded commands. Incomplete validation is not a pass.

## Manual handoff and records

Do not launch Tempest. After automated validation, give Neal:

`dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20`

Ask Neal to verify Pulsars only initially and after both deaths, no more than
three active Pulsars, no other species, playability/completion, and observable
current Pulsar pulse behavior. Do not ask for Pulsar acceptance.

Create the paired report at
`AI-Logs/Reports/2026-12-08-level200-pulsar-only-death-reconstruction-correction-report.md`.
Near the top, supersede only the prior implementation report's post-death
identity/accounting claim and the presentation correction's readiness claim as
to post-death isolation. Do not supersede the 25-Pulsar design, concurrency
limit, direct-start isolation, Level 17 presentation reuse, owner correction,
Pulsar baseline, or production acceptance.

Record Neal's exact observation, pre-fix reproduction, first incorrect
assumption and actual transition, whether a Level 17 gameplay fallback
occurred, correction and changed files, both death cycles, exact fixed-step
smoke duration, focused/full validation and frozen production evidence,
remaining Pulsar fidelity status, manual command and PENDING status, final Git
state, and no stage/commit/push.

Do not stage, commit, push, or begin Pulsar behavior correction.

TEMPEST-END-LEVEL200-PULSAR-ONLY-DEATH-RECONSTRUCTION-CORRECTION-COMPLETE
