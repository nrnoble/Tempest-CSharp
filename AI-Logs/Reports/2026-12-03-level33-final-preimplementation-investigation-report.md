# Tempest Level 33 Final Pre-Implementation Investigation

Date: 2026-12-03

## 1. Executive disposition

**LEVEL 33 READY FOR IMPLEMENTATION PROMPT**, with two explicit Neal decisions
to carry into that prompt:

1. Approve or reject the bounded typed-Fuseball-cargo project translation
below. No new Fuseball behavior engine or MAME observation is needed for the
proposed translation.
2. Supply the eight third-cycle palette bytes at ROM address `$C20D`, or
explicitly approve a named host-color project translation. The exact
third-cycle ROM palette bytes are not present in the checked-in disassembly.

The palette is the only unresolved presentation datum. The speed and
six-active/seven-record questions have bounded project translations. No other
gameplay blocker was found in the four authorized investigation areas.

**Investigation result: PARTIALLY VERIFIED.** The cargo translation is a
project proposal, not ROM-backed behavior or Neal acceptance. Level 33 remains
unsupported and unimplemented.

No source, tests, production configuration, durable behavior documents, or
validator rules were changed. No MAME/game launch, recording, image, video, or
raw ROM inspection occurred. No tests were run. Nothing was staged, committed,
or pushed.

## 2. Starting state, authority, and freshness

- Working branch: `experiment/architecture-redesign`
- Working HEAD: `50c6e9b5772657b71b2268719dcae55500f11bb3`
- Upstream: `origin/experiment/architecture-redesign`
- Index at start: clean.
- Pre-existing tracked changes: `.github/copilot-instructions.md` and the
  Level 30/31 closeout reports.
- Pre-existing untracked work: extensive AI-Logs, Process Audits, MAME and
  reference material, and local user assets. These were preserved.
- `origin/master` was available at `8df8ded499074418b9658d54eb56020ae3b784c6`
  (`Record architecture production adoption`). No branch switch, fetch,
  merge, stash, or other Git mutation was performed.
- Read-only comparison found no `src/` or `tests/` difference between this
  checkout and `origin/master`. Production source conclusions below therefore
  apply to the adopted production source at that remote ref.
- The production adoption report,
  `AI-Logs/Reports/2026-12-03-architecture-production-adoption-report.md`,
  establishes that the architecture was adopted to `master`; Level 33 remains
  separately authorized. The local experiment-branch development notes retain
  stale pre-adoption wording and were not treated as production authority.
- Read the revised preliminary Level 33 report, Level 32 final closeout,
  architecture final closeout and production-adoption report, the Level 33
  extension-safety guide, architecture assessment, Level 31 admission report,
  Level 32 production contracts, relevant production source, relevant
  behavior/development-note sections, and local Atari disassembly.

**Authority-review limitation:** the full 294 KB behavior specification and
342 KB development notes were not reread line-by-line end-to-end. Their
current Level 32/Level 33, cargo, palette, speed, and envelope sections were
searched and the governing passages were read. The current production source,
Level 32 closeout, adoption report, and supplied project instructions were
used to resolve branch/document freshness. This limitation should be carried
forward if a later implementation uncovers an authority conflict.

## 3. Settled Neal-verified facts

These were accepted as controlling and were not re-investigated:

- `MaximumPulsars = 3`
- `MaximumFuseballs = 2`
- No Spikers
- No starting Spikes

Classification: **ARCADE-OBSERVED / NEAL MANUAL MAME VERIFICATION**. Any
incidental discrepancy in historical or dormant source data does not reopen
these values.

Other prior Level 33 findings were retained as supplied starting evidence and
not retraced: displayed/effective level 33 (`$21`), progression index 32,
shape row 0/canonical Level 1, ordinary supply 33, Flipper 0-5 with no
ordinary direct admission, Tanker 1-2, Pulsar minimum 1, Fuseball minimum 1,
shot holdoff 20, enemy-shot capacity 3, Pulsar firing disabled, Flipper
movement lookup `$07`, no Pulsar cargo, Fuseball cargo code `$03`, and
Tanker cargo vector `[01, 01, 03, 01]`.

## 4. Fuseball Tanker-cargo integration

### Production architecture findings

The bounded source trace covered Tanker allocation/release, ledger and
reconstruction/zap handling, and direct Fuseball lifecycle:

- `Tanker` exposes `CarriedFlipperCount = 2` and
  `ReleaseFlipperCargo`; the release record carries lane/destination/direction/
  height, not species. `TempestGame.ReleaseTankerCargo` always creates
  `Flipper` children. Player-shot cargo is deferred until the next activation;
  natural cargo activates immediately; Super-Zapper cargo receives the
  existing eight-tick zap timer.
- The ledger's `CargoEntry` currently records owner original ID, child ordinal,
  and lifecycle state, but no species. Cargo identity allocation,
  owner/ordinal validation, latent/pending/active/re-entry states, representation
  checking, and terminal outcomes are otherwise generic. The invariants
  requiring exactly two children per Tanker are not inherently Flipper
  behavior.
- `Egg` carries an original or cargo ID but no species. The existing
  identity-preserving ledger path can move unresolved cargo through
  `ReentryReserve` and Egg states. The Level 32 generic reconstruction
  option instead converts unresolved materialized cargo into new generic
  original obligations; it is not itself a type-preserving Fuseball-cargo
  route.
- `Fuseball` already supplies its direct movement, collision, kill, and zap
  behavior. It accepts the shared `Enemy` zap timer and resolves a zap through
  `UpdateFuseballs`, which applies Fuseball's existing depth-based score.
  The current production update path marks a Fuseball as an original identity,
  not a cargo identity; this is an identity-routing seam, not missing
  Fuseball movement.
- Tanker destruction scoring is a fixed 200 points before cargo materializes
  and does not depend on child species. Once materialized, scoring is actor
  specific: direct Fuseballs use their existing Fuseball score; current
  Flipper cargo uses Flipper scoring.
- Super Zapper/stillborn creation is presently Flipper-specific at actor
  creation, but uses the common `TryZap(8)`/timer mechanism. Fuseball's
  existing zap behavior can use that timer. The cargo terminal callback and
  actor-specific scoring still need to route through the cargo identity.
- Existing identity-conservation tests and ledger validation compare original/
  cargo IDs and locations, not Flipper species. They are reusable, with
  focused type and actor-identity assertions added for typed cargo.

### Proposed bounded translation

**PROJECT TRANSLATION READY FOR NEAL APPROVAL**

Represent each Tanker child as a typed cargo identity, populated from the
selected cargo entry. Keep the existing owner/ordinal identity and shared
lifecycle states. On release or re-entry, materialize the existing actor for
that species; Fuseball cargo uses the current `Fuseball` actor and its current
movement, scoring, and zap behavior. Route its destruction/zap terminal state
to the cargo ledger identity. Preserve unresolved cargo identity and species
through the existing generic identity-preserving re-entry path.

This requires a species field on cargo identity, typed actor materialization,
and shared cargo terminal/reconstruction routing. It does **not** require a
new Fuseball engine, a Level-33-specific actor, or a Level-33-only
reconstruction branch. It does not claim that the selected project translation
has been arcade-verified. Neal's approval is required before implementation.

No specific arcade observation is proposed at this time. If Neal rejects this
translation and requires literal arcade lifecycle behavior, the single narrow
observation would be the fate, score/zap resolution, and post-death re-entry
identity of both Fuseball children after a Level 33 Tanker is separately
destroyed by a player shot and by Super Zapper. MAME was not launched.

## 5. Third-cycle palette

**LEVEL 33 PALETTE DATA UNRESOLVED — NEAL INPUT REQUESTED**

Bounded search results:

1. **Project catalog:** `RomPaletteCatalog` contains raw blocks only for cycle
   indices 0 and 1; `CyclePaletteResolver` maps host role colors only for
   those cycles and rejects displayed levels above 32.
2. **Atari disassembly:** `setcolours` indexes the third block at `$C20D` for
   Levels 33-48. The disassembly labels `$C20D` as an eight-byte block but
   emits `.chunk 8`; the actual bytes are absent. The source establishes the
   table location and cycle use, not the values.
3. **Checked-in documentation/reports:** these establish cycle index 2 and
   repeat that packed palette data is omitted; no Level 33 bytes were found.
4. **Incitti comparison:** its cycle-2 host-color roles are white bullets,
   blue Blaster lane, cyan Tanker, green Flipper, magenta Pulsar, red Spiker,
   and yellow level/info. This is **REFERENCE-DERIVED**, not Atari palette
   bytes, and must not be promoted to ROM-backed data.

Neal input needed: provide the eight bytes at `$C20D`, or explicitly approve a
named host-color mapping as a project translation. The Incitti colors above
are available as a comparison candidate only. Do not infer the raw bytes from
them or reuse a palette based on Level 1's repeated shape.

## 6. Practical Flipper/Tanker speed

**EXISTING PRACTICAL HIGH-LEVEL TRANSLATION REUSE JUSTIFIED**

Recommend Level 33 Flipper/Tanker host speed **3.09375** as a
**PROJECT TRANSLATION**. Accepted Levels 31 and 32 both use 3.09375 despite
different ROM raw speed values (`$60` and `$8B` respectively); Level 33's
supplied raw value is `$94`. Neal's standing observation is that no meaningful
enemy/Tanker climb-speed change is apparent through higher levels and any
Level 33 increase, if present, is likely below reliable manual discrimination.
This supports reuse of the established practical host speed; it does not claim
raw-byte equality or exact arcade speed.

The accepted enemy-projectile translation remains **5 host units/update**,
so projectile lead is `5 - 3.09375 = 1.90625` host units/update. No projectile
speed increase is needed. No runtime, frame, MAME, or additional calibration
work was performed.

## 7. Six-active / seven-record envelope

**EXISTING SEVEN-UNIT PROJECT TRANSLATION REUSED**

The prior ROM trace remains the source for seven addressable records
(indices 0-6) and the separate `enemies_in + enemies_top >= 6` activation
gate. The accepted Level 32 selector uses a seven-unit physical envelope:
Tanker admission reserves two units, other ordinary actors one, and cargo
admission one. Level 32 production tests protect this seven-record envelope.
The accepted behavior specification explicitly classifies the seven-slot
active/cargo envelope as a **PROJECT TRANSLATION**, not an assertion that the
ROM permits seven simultaneously active arcade actors.

The architecture capability inventory can report `MaximumActiveEnemies` and
`MaximumPhysicalEnemySlots` independently. Level 32 declares the latter as 7
and no separate `MaximumActiveEnemies` constant. Therefore the exact ROM
six-count gate is not separately reproduced in that accepted selector. Reuse
the existing seven-unit translation for Level 33; do not redesign admission or
add an unsupported second cap solely to mirror an addressable-record count.
Document the ROM gate and C# translation separately.

## 8. Exact later C# seams

If implementation is separately authorized, the bounded integration points
are:

- `LevelConfiguration`, `LevelProgression`, direct-start support, and
  `LevelPolicyValidator`: add Level 33 identity and the new terminal/support
  boundary without changing Levels 1-32.
- A new explicit `Level33WaveSelection`: policy/cargo vector, settled caps,
  existing practical speed, and the accepted seven-unit translation.
- `Tanker` and `TempestGame.ReleaseTankerCargo`: retain common two-child
  release geometry/state while dispatching each child's selected species.
- `Level3WaveLedger` and `Egg`: retain typed cargo identity through owner,
  ordinal, active, terminal, and re-entry states; preserve existing
  identity-conservation invariants.
- `TempestGame` cargo factory and Fuseball shot/zap resolution: materialize
  the existing Fuseball actor and resolve cargo IDs rather than original IDs.
- `RomPaletteCatalog`, `CyclePaletteResolver`, and role-color call sites:
  add cycle 2 only after Neal supplies/approves the palette data/mapping.
- Existing capability inventory/validator coverage: ensure the new policy and
  palette boundary are represented without introducing a second source of
  level policy.

Do not change any shared behavior for accepted Levels 1-32. In particular,
current Level 32 generic reconstruction and Flipper cargo behavior remain
frozen.

## 9. Required focused tests

1. Level 33 cargo vector selects typed homogeneous pairs and respects the
   settled shared species caps; no Pulsar cargo.
2. Natural, player-shot, and Super-Zapper releases preserve two distinct
   owner/ordinal cargo identities, activation timing, and typed factory
   materialization.
3. Fuseball cargo reuses existing Fuseball movement/hit/zap/scoring and
   resolves cargo identities (not original identities) on destruction,
   stillborn zap, and reconstruction.
4. Repeated death/re-entry preserves each unresolved typed cargo identity
   exactly once; terminal identities remain terminal.
5. Variable seeded cargo selection and deterministic replay remain stable.
6. Level 33 admission uses the documented seven-unit project envelope,
   including Tanker two-unit reservation and one-unit cargo admission.
7. Speed/lead contract protects 3.09375 Tanker speed and 5.0 projectile speed.
8. Cycle-2 palette raw bytes and role mapping are tested after Neal input.
9. Frozen accepted Level 1-32 cargo, Level 32 production, accepted-contract,
   and applicable campaign/recording gates remain unchanged.

No tests were added or run during this read-only investigation.

## 10. Post-architecture extension effectiveness

- **Capability inventory:** useful. It makes selector ownership, available
  physical/active limits, cargo bytes, reconstruction flag, palette index,
  canonical owner, and terminal state visible together. It exposed that
  Level 32 has a physical limit but no separate active-limit constant.
- **Extension-safety guide:** useful. Its explicit requirement to separate
  cargo identity/reconstruction, palette cycle, and canonical shape prevents
  treating repeated Level 1 geometry as Level 1 gameplay or palette policy.
- **Validator/capability architecture:** it surfaces likely wiring concerns
  and fields, but it does not validate semantic correctness of an absent
  Level 33 cargo species/factory or supply missing ROM palette bytes.
- **Remaining difficult responsibilities:** typed cargo ownership and actor
  routing across Super Zapper, death reconstruction, and completion; keeping
  species-specific scoring while sharing identity states; resolving the
  omitted palette bytes; and distinguishing ROM active admission from the
  accepted host physical-envelope translation.
- **Compared with the pre-architecture Levels 27-32 workflow:** Level 33 is
  noticeably easier to inventory and bound. It is not substantially easier
  to establish behavior: actor lifecycle and ROM-consumer details still
  require source tracing, and the new inventory is a review aid rather than a
  second authority or runtime dispatcher.

## 11. Commands, searches, bounds, and validation

- Read-only Git checks: branch, HEAD, upstream, status, staged/unstaged diff
  summaries, `origin/master` tip/adoption record, and source/test delta versus
  `origin/master`. No fetch or branch switch.
- Three bounded source traces for cargo: Tanker release/factory; ledger,
  death reconstruction and Super-Zapper timer; direct Fuseball lifecycle.
  Stopped after these traces; no runtime reproduction.
- Palette search followed the catalog, disassembly, checked-in docs/reports,
  then one Incitti comparison. Stopped with the source bytes unresolved.
- Speed comparison was limited to accepted Levels 31/32 translations, raw
  values supplied by the prior investigation, and projectile speed 5.
- Envelope comparison was limited to Level 32 selector/tests, relevant
  accepted Level 16/32 documentation, and capability inventory fields.
- Not run: MAME, game, recordings, screenshots/video inspection, raw-ROM
  access, tests, builds, or performance/runtime measurement.
- `git diff --check`: not run; no source or test files changed.

## 12. Final repository state and implementation readiness

Created only this report and the paired prompt:

- `AI-Logs/Reports/2026-12-03-level33-final-preimplementation-investigation-report.md`
- `AI-Logs/Prompts/2026-12-03-level33-final-preimplementation-investigation-prompt.md`

All pre-existing tracked and untracked work remains untouched. Source, tests,
configuration, durable behavior documents, recordings, protected references,
and user assets are unchanged. Nothing was staged, committed, or pushed.

**Final decision: LEVEL 33 READY FOR IMPLEMENTATION PROMPT**, subject to Neal
approving the typed-cargo project translation and supplying the missing
third-cycle palette bytes or approving an explicit host-color translation.
Those are bounded decisions; they do not justify reopening the broader Level
33 investigation. This report does not provide the implementation prompt.
