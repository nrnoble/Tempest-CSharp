# Fresh Level 20 ROM/Configuration Investigation

Date: 2026-11-29

Status: **NOT READY**

## Executive summary

This read-only investigation independently reconfirmed the principal Level 20
ROM identity, Shape 4/cycle-1 reuse, starting-Spike row, medium supply,
physical envelope, species bounds, cargo identity, and the core ROM Spiker
action path. The removed historical Level 20 lineage was not reused.

The investigation is not implementation-ready because the Level 20
implementation prerequisites are not all independently closed: the exact
level-specific ordinary-Flipper movement/firing parameter and ordinary
Flipper selection semantics remain unresolved, and the ROM trace does not
provide a bounded live C#-equivalent 23-identity completion/re-entry oracle.
The composition result is partial and non-blocking only for live arbitrary
selection weights; it is not a basis to claim exact implementation readiness.

No source, test, configuration, documentation, protected asset, or Git state
was changed for this investigation.

## Starting state and authority

- Branch: `master`
- Tracking: `origin/master`
- The worktree had pre-existing tracked modifications and untracked
  development records.
- Accepted production remains Levels 1-19.
- Level 19 is the terminal accepted level.
- Level 20 and 21+ remain unsupported/unimplemented.
- Protected ROM assets were not opened or enumerated.
- The two named negative recordings were not inspected or modified.
- `TEMP/myNotes.md` was not inspected.
- No interactive game was launched.

## Authority and freshness

Primary evidence:

- `Reference/arcade/Tempest Rom Source code.md`
- current accepted Level 18/19 configuration and architecture
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- current canonical tube/palette mapping code

Historical evidence was limited to leads and was reclassified as
**HISTORICAL/REJECTED implementation evidence**:

- previous Level 20 prompts/reports;
- removed candidate implementation constants and policies;
- candidate tests and negative-recording interpretations.

No historical C# interpretation was promoted merely because it previously
existed.

## Level 20 indexing and presentation

The ROM-effective arithmetic is:

```text
Displayed Level 20
ROM curlevel $13
Effective ROM level $14 = decimal 20
Cycle index = (20 - 1) / 16 = 1
Cycle-local index = (20 - 1) mod 16 = 3
Canonical shape row = ShapeRows[3] = 4
Palette block = cycle index 1
```

This establishes canonical **Shape 4** reuse and **cycle-1 palette** reuse.
The canonical shape, not a displayed-Level-20 geometry branch, is the required
presentation authority. A fresh implementation must dispatch by ROM shape row
and keep palette identity separate, matching the repeated-shape pattern already
used for Levels 17/18/19.

The starting-Spike row resolves to cycle-local position 4 and raw `$E0`.
The project translation is `(0xF0 - raw) * Level.Depth / 224`, giving
`28.571428f` for the current 625-deep host. This is lane state, not ordinary
enemy supply.

## Enemy Composition Verification

ROM and consumer evidence establishes the following Level 20 medium/default
values:

| Item | Level 20 result |
|---|---|
| Ordinary original supply | 23 |
| Maximum physical enemy slots | 7 |
| Minimum/maximum Flippers | 0 / 4 |
| Minimum/maximum Tankers | 1 / 1 |
| Minimum/maximum Spikers | 1 / 2 |
| Minimum/maximum Pulsars | 2 / 2 |
| Minimum/maximum Fuseballs | 0 / 0 |
| Tanker cargo | 2 Flipper identities |

Primary ROM locations:

- `wave_enemies` and `9607_4f`;
- `max_enm`/`9607_4b`;
- `min_*` and `max_*` tables;
- `set_enm_and_spikes`;
- availability computation at `$99a5-$99ec`;
- minima and random remaining selection at `$9a26-$9a82`;
- Tanker cargo selection at `$9abb-$9aec`.

Ordinary supply, active physical slots, Egg/admission state, latent cargo,
released cargo, reconstruction, and persistent lane Spikes are separate
identity/state namespaces.

The final composition is **mixed fixed/variable**:

- fixed medium ordinary supply: 23;
- fixed exact active Tanker minimum/maximum: 1;
- fixed exact active Pulsar minimum/maximum: 2;
- variable Spiker active range: 1-2;
- variable/limited Flipper units: maximum 4;
- Fuseballs ineligible;
- identities can re-enter or become reconstructed/converted actors.

The ROM remaining-selection loop explicitly tries types with nonzero minima.
At Level 20, ordinary Flipper minimum is zero. This leaves the exact
implementation of ordinary remaining Flippers unresolved if a historical C#
selector represented positive `MaximumFlippers` as remaining availability.
The ROM also proves that Tanker cargo, Tanker destruction/release, and Spiker
terminal conversion can make visible Flipper identities without proving
ordinary Flipper admission.

Field confidence:

| Item | Confidence |
|---|---|
| Original supply | HIGH |
| Physical envelope | HIGH |
| Tanker eligibility/range/cargo | HIGH |
| Spiker eligibility/range | HIGH |
| Pulsar eligibility/range | HIGH |
| Fuseball absence | HIGH |
| Flipper ordinary selection | MEDIUM |
| Remaining random weights/order | LOW |
| Exact final 23-identity tuple | LOW |
| C# semantic equivalence | MEDIUM |

Final result:

`Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING`

This is adequate as a fresh composition handoff only if implementation preserves
the proven supply/bounds/cargo/identity sources and carries ordinary remaining
Flipper selection forward as a bounded unresolved implementation rule. It is
not an exact whole-wave oracle.

## Complete Level 20 Spiker lifecycle

ROM-backed lifecycle trace:

1. **Eligibility/admission:** Level 20 resolves `min_spikers=1`,
   `max_spikers=2`. The Egg/pending admission system increments the pending
   identity count and decrements pending supply when admitted.
2. **Initial Spiker state:** the Spiker enters with P-code entry `$00`,
   movement P-code `0c`, and identity/speed state from the species creator.
3. **Ascent:** P-code action `0c` advances by the type speed. The routine uses
   16-bit actor coordinate state and is distinct from persistent lane Spike
   state.
4. **Persistent Spike growth:** P-code action `0e` compares the Spiker's actor
   coordinate with `spike_ht[lane]`. If the actor is closer to the rim than
   a nonzero persistent tip, the actor coordinate becomes the tip; if the tip
   is already rimward, it is preserved. `$039a[lane]` receives `$80` for
   growth-state feedback.
5. **Firing:** no level-20-only firing lifecycle is established in the Spiker
   P-code. Normal enemy-shot and ordinary-shot collision rules remain separate
   from growth.
6. **Upper movement extent:** the ROM actor test reaches `$F2` on the
   near-rim boundary. This is a level/ROM coordinate, not an actor parked at
   the tube rim.
7. **At upper extent:** Spiker P-code calls `spiker_hop`, changes actor lane,
   writes actor coordinate `$F0`, and clears the `$80` retreat/direction bit.
   It does not copy `$F0` into `spike_ht`.
8. **Retreat/repetition:** after `$F0`, normal `eact_0e` movement and
   persistence remain active. Subsequent `$20`/`$F2` control is repeatable.
   The existing fundamental result is ascent and retreat to a finite return
   state; the ROM has no parked-rim Spiker state.
9. **Persistent tips during hop:** `spiker_hop` reads lane tips and chooses
   a destination, but the destination tip is not written by `spiker_hop`.
   A zero destination is seeded only by the following normal `eact_0e`, initially
   `$F1` in the 6502 then normally replaced by the actor coordinate if closer
   in the unsigned comparison.
10. **Subsequent re-entry:** the selected lane becomes `enemy_seg[x]`;
    `(selected lane + 1) & $0f` becomes actor phase lane `$02cc,x`. Normal
    P-code can then continue.
11. **Terminal conversion:** if `enemies_pending` is zero when the terminal
    conversion branch executes, the same actor is repackaged as a Tanker with
    Flipper cargo. Its old ordinary identity is not a new ordinary Flipper.
12. **Destruction:** ordinary shots and ordinary target-collision routines
    remain capable of resolving an active Spiker identity. Destruction resolves
    the actor as an identity/count rather than deleting persistent lane state
    without a shared lifecycle consequence.
13. **Identity/completion:** pending, active, destructed, converted, and
    reconstructed identities remain ledger state. Wave completion is gated by
    enemy/pending totals rather than persistent lane-Spike presence alone.

This trace independently establishes the complete fundamental lifecycle
mechanism: ascent, Spike growth, $F2 hop/return, lane persistence, repeat,
ordinary destroyability, and terminal Tanker conversion. The exact modern C#
projection of lane-tip host coordinates remains a project translation, and
the historical Level 20 candidate defects such instantaneous destination
fill/rim parking are rejected and not implementation instructions.

## Level-specific values

Independent ROM reconfirmation:

- medium ordinary supply: 23;
- maximum physical slots: 7;
- raw starting Spike: `$E0`;
- raw Spiker speed range: `$D0` for the Level 20 range;
- fundamental Spiker speed magnitude previously verified by the ROM pair
  `$FE80` / host `1.5f` is retained only as a historical implementation lead,
  not accepted arcade behavior;
- Tanker and Flipper speed/crack values share the Level 20 medium table;
- Pulsar flip-rate raw `$14`;
- medium Pulsar firing is not enabled by `$937a-$937f`;
- medium enemy-shot/projectile cadence remains a derived table consumer;
- Level 20 is after the 16-shape remapping and after Level 19; no production
  progression or direct-start configuration exists.

The exact Level 20 Flipper P-code entry, ordinary-Flipper admission, and cargo
Firing semantics were not fully reconciled in this bounded fresh pass. The
historical reports contain candidate values, but those values cannot be
promoted without independent table-range and live-control-flow closure.

## Historical findings

Independently reconfirmed or bounded:

- 23 supply, 7 slots, Tanker/Spiker/Pulsar/Fuseball ranges;
- canonical Shape 4 and cycle-1 palette;
- raw `$E0` starting Spike;
- raw `$D0` / `1.5f` as the historical Spiker speed lead;
- terminal conversion and distinct Tanker cargo Flipper identities;
- ordinary Flipper minimum zero;
- Spiker upper-extent `$F2`, hop lane selection, `$F0` return coordinate,
  and no direct `$F0` to `spike_ht` copy;
- natural retreat requirement after near-rim encounter.

Rejected/corrected:

- any global maximum-height or generic Spiker envelope as a Level 20 behavior
  class;
- instant sequential lane filling;
- rim parking or rim contact;
- Level 20 as a basis for changing Levels 1-19;
- exact historical candidate composition tuples or static tests as proof;
- wholesale use of removed Level 20 C# files/policies/tests.

Current unresolved questions:

- exact ordinary-Level-20 Flipper remaining random behavior;
- exact final 23-identity tuple under destruction/re-entry;
- exact Level 20 Flipper P-code and movement parameter in ROM consumer form;
- exact medium/hard difficulty firing and shot cadence if a future
  implementation promises both;
- exact modern C# mapping of post-hop persistent Spike growth and re-hop timing
  without the rejected instant-fill defect.

## Previous architectural assumption

No previous Level 20 architectural assumption survived as implementation
authority. The reusable shared-actor, tank/cargo, identity, ledger, and
canonical-shape seams are potentially reusable, but the removed Level 20
configuration, lifecycle policy, envelope mapper, selector, and tests are
rejected lineage. A fresh implementation would need independent bounded design
and tests.

## Readiness blockers

1. Exact Level 20 ordinary-Flipper P-code/remaining-selection semantics are not
   closed independently; composition is partially verified, but the ordinary
   Flipper creation path remains unresolved.
2. Exact level-specific Firing/shot and Flipper movement parameters for
   displayed Level 20 are not fully reconfirmed from table consumer closure.
3. A bounded 23-identity live state trace for final composition and
   destruction/re-entry/conversion completion is absent.
4. Modern C# projection of Spiker post-hop persistence and re-entry timing
   is not proven against a fresh ROM/live-state oracle; historical negative
   fixtures and rejected implementations cannot serve as substitutes.

The fundamental Spiker lifecycle itself is sufficiently traced to define its
mechanism, but the remaining blockers prevent a complete implementation-ready
configuration and behavior handoff.

## Git and artifact disposition

- No staging
- No commit
- No push
- No source or test changes
- Prompt/report files are the only repository additions from this
  investigation.

NOT READY
