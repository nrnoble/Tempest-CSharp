# Level 20 Spiker Movement-Envelope Frozen-Control Investigation

Date: 2026-11-29

Status: **READ-ONLY INVESTIGATION COMPLETE - NO PRODUCTION CHANGE**

## 1. Executive summary

The accepted Level 20 speed correction is valid and separate from maximum-height behavior. Level 20 uses ROM raw Spiker speed `$D0`, signed fixed-point magnitude `1.5`, and C# host speed `1.5f`. It is eligible for 1-2 Spikers, starts all lane Spikes at raw `$E0` (`28.571428f` in C# depth), and uses 23 ordinary originals.

The maximum-height defect is in the restored C# shared lifecycle, not in rendering or ordinary shot collision. `Spiker.Update` can enter `Retreating` at `Growth > 100` based on a random callback, and it stops ordinary Building only at `Level.Depth - 4`. Neither is the ROM near-rim/hop rule. The ROM trace instead establishes `$20` deep reversal, `$F2` near-rim hop, `$F0` return coordinate, shortest-Spike lane selection, persistent lane-Spike growth, pending-supply continuation, and in-place Tanker conversion when pending supply is zero.

The smallest future implementation is a semantic, reusable Spiker lifecycle strategy selected by level configuration. Level 20 selects a ROM-envelope policy; Levels 1-19 retain their existing policies unchanged. This does not require a `level == 20` branch inside `Spiker`.

## 2. Prompt preflight

- Canonical standalone completion token was verified exactly once in the source prompt.
- This task was read-only.
- Candidate milestone: Level 20.
- Levels 1-19: frozen compatibility zone.
- Level 21+: unsupported.
- No commit or push authorized.
- Manual acceptance remains pending.
- The private scratchpad and incidental editor context were not used.
- Historical/rejected reports were classified before reuse.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b70be890fbf93bb07f31a8dea2b04ab3d51`
- Upstream: `origin/master`
- Ahead/behind: `0/0`
- Index: no staged changes
- Tracked modifications: present across campaign, presentation, Level 20, and test files
- Relevant untracked files: existing Level 20 wave/resolver/test files and AI-Logs pairs
- Protected TEMP, gameplay recordings, UserData, Videos, Screenshots, ROM/reference material, and private scratchpad material were preserved.

## 4. Current checkpoint

The durable checkpoint agrees with the task:
- Levels 1-19 are the accepted foundation.
- Level 20 is candidate.
- Level 20 eligibility/speed/destroyability corrections are retained.
- Maximum-height/retreat behavior remains unresolved.
- The broad generic maximum-height lifecycle was rolled back.
- Levels 1-16 exact recording behavior was restored.
- Level 20 manual acceptance is pending.
- Level 21+ remains unsupported.

## 5. Authority/freshness classification

- `2026-11-29-level20-rejected-spiker-lifecycle-rollback-report.md`: **CURRENT**; authoritative for rollback and recording restoration.
- `2026-11-28-level20-generic-spiker-correction-report.md`: **CURRENT FOR `$D0`/`1.5f`/destroyability findings**, but its generic maximum-height portions are superseded.
- `2026-11-28-level20-spiker-speed-destroyability-root-cause-investigation-report.md`: **CURRENT** for eligibility, speed, positive movement, and ordinary-shot consequences.
- `2026-11-28-level20-spiker-maximum-height-root-cause-investigation-report.md`: **HISTORICAL ONLY** for its exact implementation readiness and generic correction conclusion; the ROM trace remains valid supporting evidence but not implementation authority.
- `2026-11-28-level20-generic-spiker-maximum-height-correction-report.md`: **REJECTED**; usable only to identify failure mechanisms and prevent reuse.

## 6. Supersedes/does-not-supersede

This investigation supersedes the historical report's conclusion that a broad generic correction was immediately ready for implementation.

It does not supersede:
- Level 20 `$D0`/`$FE80`/`1.5`/`1.5f`
- corrected Level 20 eligibility 1-2
- ordinary positive-height destroyability
- projectile-leads-Spiker invariant
- accepted Levels 1-19 behavior
- rollback and recording restoration

## 7. Frozen compatibility scope

The implementation seam must be opt-in. Frozen behavior includes existing synthetic retreat for earlier levels unless a stronger evidence and explicit authorization separately authorizes reopening it. Level 20 may select a different semantic strategy, but that strategy must not alter earlier levels or their effective outputs.

## 8. Level 20 MAME target

For this investigation, MAME/manual evidence establishes that Level 20 Spikers:
- are eligible;
- move positively;
- climb substantially above half-height;
- reach just below the rim;
- remain ordinary-shot destroyable;
- have projectiles ahead of them;
- must permit normal wave completion.

The exact visual threshold is not numerically claimed as a C# value. It must be represented semantically and derived from ROM/project mapping.

## 9. Level 20 complete active-input inventory

| Input | Level 20 active value | ROM/C# consumer | Classification |
|---|---|---|---|
| Eligibility | Minimum 1, maximum 2 | wave ledger/admission | ROM-BACKED |
| Ordinary supply | 23 originals | Level 20 wave ledger | ROM-BACKED |
| Physical slots | 7 | admission envelope | PROJECT TRANSLATION |
| Raw Spiker speed | `$D0` | `spd_spiker_lsb/msb`, `eact_0c` | ROM-BACKED |
| Cracked speed | `$FE80`, magnitude `1.5` | ROM fixed 8.8 movement | ROM-BACKED |
| C# climb speed | `1.5f` | `Spiker.Speed` | PROJECT TRANSLATION |
| Starting lane Spike | `$E0`, `28.571428f` | all lane initialization | ROM-BACKED raw; PROJECT TRANSLATION host |
| Lane state | one persistent tip per lane | `eact_0e`/`Spikes` | ROM-BACKED action |
| Deep reversal | `$20` | enemy_along clamp and direction | ROM-BACKED |
| Near-rim hop | `$F2` | Spiker maximum/hop branch | ROM-BACKED |
| Hop return | `$F0` | actor coordinate after hop | ROM-BACKED |
| Zero-lane seed | `$F1` | spike tip seed | ROM-BACKED |
| Lane selection | shortest/deepest acceptable lane | `spiker_hop` | ROM-BACKED |
| Direction | 6502 movement direction state | shared update | ROM-BACKED |
| Firing | holdoff and shot availability | C# firing policy | Level-specific CONFIGURATION/APPROXIMATION |
| Pending supply | nonzero vs zero | continuation vs conversion | ROM-BACKED state |
| Terminal conversion | in-place Tanker holding 2 cargo | shared ledger path | ROM-BACKED action; C# translation |
| Difficulty | medium/default | Level 20 active configuration | PROJECT DECISION |

Dormant data such as raw `$00` at 17-19 is not active Level 20 configuration.

## 10. Levels 4-16 comparison matrix

| Level(s) | Spiker eligibility | Starting Spike | Current C# Spiker seam | Envelope/fidelity |
|---|---|---|---|---|
| 4 | Eligible | raw `$E0`/60 host candidate | Level 4 generic/candidate policy | Accepted Level 4 feel |
| 5-6 | Eligible | project 60 host | generic/level-specific policies | Accepted project/calibration |
| 7 | Eligible | 60 host; level override | accepted 2.0/override family | manually calibrated |
| 8 | Eligible | ROM-derived 71.43-ish | generic ROM wave policy | project/accepted |
| 9 | Eligible | `48*400/224` | accepted `2.0f` project value | projectile behavior accepted |
| 10 | Eligible in project | Level 7-like copy | project compatibility | not independently arcade-verified |
| 11 | Eligible | raw `$B0`/114.29 | Level 11 derived policy | accepted terminal/lifecycle |
| 12 | Eligible | raw `$A8`/128.57 | Level 12 ROM policy | accepted production |
| 13 | Eligible | raw `$A0`/142.86 | Level 13 ROM policy | accepted production |
| 14 | Eligible | raw `$A0`/142.86 | Level 14 ROM policy | accepted production |
| 15 | Eligible | raw `$A0`/142.86 | separate accepted baseline | near-rim control |
| 16 | Eligible | raw `$A8`/128.57 | Level 16 ROM policy | terminal/lifecycle accepted |

The matrix shows varying starting tips and project speeds. It does not establish identical effective envelope for every level. The synthetic `Growth > 100` branch can affect several levels, but the Level 4 regressions prove that changing every accepted level is unsafe.

## 11. Level 15 control/not-template

Level 15 is a valid control that demonstrates near-rim accepted behavior and uses the shared actor species. It differs from Level 20 in starting Spike raw height (`$A0` versus `$E0`), C# baseline, level/pending policy, and terminal context.

Level 15 `$A0` or its host height must not be copied into Level 20. Level 15's near-rim result may validate a shared semantic policy after a future implementation, but no Level 15 constant is selected as Level 20 configuration.

## 12. `$20/$F0/$F1/$F2` semantic reassessment

- `$20`: deep/reversal coordinate. Globally fixed ROM state, but only reached/effective where the active Spiker's movement and clamp permit it.
- `$F0`: hop/return coordinate. It is the post-hop actor position and only controls the result of a near-rim branch.
- `$F1`: zero-lane Spike seed. It affects lane-Spike state, not actor maximum directly.
- `$F2`: near-rim hop threshold. It is a fixed ROM comparison; only an actor that climbs sufficiently reaches it.

These values do not imply identical effective C# behavior across all levels because speed, starting Spike state, actor lane, pending supply, and existing project translations differ. C# needs semantic fields such as deep clamp, near-rim threshold, hop return, and lane seed, not literal 6502 storage. Introducing a Level 20 opt-in policy does not change earlier levels.

The linear C# mapping is representable by a reusable `RomAlongDepthBounds` host mapping with actor/rim direction distinct from starting-Spike inversion. Its exact visual calibration remains a project translation rather than a literal ROM unit claim.

## 13. Rejected candidate first regression

The rejected candidate first altered shared semantics by removing `Growth > 100` and installing global near-rim/hop behavior, shortest-lane selection, and shared pending/terminal policies instead of a Level 20 opt-in. The earliest visible recording failure was Level 7: the accepted recording reached Level 7 `GameOver`, while the prior accepted result completed through Level 17.

The first mechanism was application of new shared lifecycle semantics while ignoring Level 7- and earlier-level-specific firing, speed, supply, pending, and terminal policies. It was not only wrong boundary mapping: it combined global lifecycle replacement, unconfigured lane-hop behavior, and missing per-level strategy preservation. Any future fix must isolate the policy and leave earlier levels on their existing branches.

## 14. Reason Level 4 broke

Level 4 accepted behavior uses project/diagnostic Spiker cadence and terminal/pending semantics distinct from Level 20. The candidate replaced the shared synthetic retreat behavior and introduced hop/terminal assumptions before Level 4-specific policies were represented. The result changed actor lifecycles and Spike interaction enough to alter later recording behavior.

It is classified as a **REJECTED implementation regression**, not evidence that the Level 20 ROM envelope is wrong.

## 15. Current restored C# behavior

`Spiker.cs` provides:
- `Initializing` to `Building`;
- positive `Height += Speed`;
- persistent lane Spike creation/growth;
- random `Growth > 100 && shouldRetreat()`;
- `Height >= Level.Depth - 4` fallback;
- `Retreating` to zero;
- `ReturnedToReserve`;
- pending-supply restart;
- ordinary same-lane positive-height shot hits.

The random branch and `Growth` threshold are legacy/Incitti-derived and not ROM maximum-height authority. The upper cutoff is a conservative C# host translation, not a measured `$F2` mapping. Lane hop and shortest-Spike selection are absent. Level 20 pending restart is absent. Ordinary combat, ledger identity, and projectile lead remain independent and reusable.

## 16. Fundamental versus configured behavior

Fundamental/shared:
- positive movement;
- persistent lane-Spike interaction;
- direction/reversal state;
- near-rim and deep state transitions;
- firing eligibility;
- ordinary destroyability;
- reserve/return identity;
- pending-supply and terminal conversion.

Level-specific:
- eligibility and supply;
- raw/c# speed;
- starting Spike raw state;
- maximum policy;
- deep/near-rim policy only as a reusable configured mapping;
- lane-selection rules;
- firing cadence;
- pending/terminal policy.

## 17. Level 20-only semantic seam

The narrow seam is `LevelConfiguration` plus a semantic `SpikerLifecyclePolicy` or equivalent. Level 20 can select `RomNearRimEnvelope` while earlier configurations retain `ExistingAcceptedEnvelope`. `Spiker.Update` receives the policy but contains no `DisplayedLevel == 20` branch.

The policy should own only ROM-envelope mechanics: deep clamp, near-rim threshold, hop return, lane seed, lane selection, pending restart/terminal behavior, and actor/Spike-tip separation. Speed remains in the existing `ActiveSpikerSpeedResolver`.

## 18. Strategy determination

## NEW REUSABLE SPIKER STRATEGY REQUIRED

Existing parameters can preserve speed, eligibility, and starting tips. They cannot currently represent near-rim/hop, shortest-lane reselection, or a level-selected lifecycle boundary. A reusable strategy is therefore required, with Level 20 as the first opt-in candidate.

This is not a recommendation to implement now.

## 19. Starting `$E0` interaction

Level 20 initializes all 16 lanes to host `28.571428f`. C# must let the actor climb above that tip. `$E0` does not cap actor height and should not trigger retreat. It seeds the lane-tip state and alters when dynamic Spike growth starts. ROM lane-hop later chooses persistent lane tips through the shortest-tie behavior.

## 20. Speed independence

Level 20 `1.5f` remains frozen. It controls traversal only. Maximum height is a state boundary, not a speed tune. The ROM path is `-1.5` signed fixed-point climb per active pass; C# `1.5f` is the bounded host translation.

## 21. Firing independence

Firing cadence and movement-envelope decisions are independent. The C# callback firing on random retreat must not determine maximum height. Projectile lead remains `3.0f > 1.5f`; no Spiker-firing change is authorized for this investigation.

## 22. Pending-supply independence

Pending supply is a post-maximum-hop decision, not a normal climb condition:
- pending positive: continued Spiker/lane lifecycle;
- pending zero: in-place terminal conversion.

Level 20 needs an explicit pending policy, but it must not alter how far its Spiker climbs.

## 23. Maintainable C# representation

Use:
- existing `ActiveSpikerSpeedResolver`;
- `SpikerLifecyclePolicy`/enum and typed configuration fields;
- host deep/near-rim/hop/seed values produced by named ROM-coordinate mapping;
- persistent lane selection helper;
- separate pending-supply and ledger terminal policies.

Do not store or copy the 6502 P-code table shape. Do not add `if (DisplayedLevel == 20)` inside actor behavior.

## 24. Accepted-contract test inventory

Immutable accepted-contract areas include:
- Level 4 candidate/admission and stable Spiker identity;
- Level 7 admission, firing, projectile-relative-speed, and production lifecycle;
- Level 9 production and projectile-relative-speed;
- Level 11-16 terminal, pending, and production lifecycle;
- Level 15 terminal and soak behavior;
- Level 17-19 ineligibility and recording exactness;
- Super Zapper and ordinary-shot accounting;
- `lvl1-16.json` and `lvl-17-test.json` playback gates;
- existing Level 20 speed/destroyability tests.

Future work must not rewrite these expectations merely to make a candidate pass.

## 25. Recording blast radius

`lvl1-16.json` spans Levels 1-16 and exercises shared Spiker systems, including the synthetic random retreat and earlier lane/Spike interactions. It is the mandatory early freeze gate because the rejected broad implementation lost the accepted result at Level 7.

`lvl-17-test.json` starts/continues through the Level 17-origin checkpoint and protects the Level 18 transition. It is a secondary gate.

Future validation order:
1. smallest Level 20 policy change;
2. focused candidate tests;
3. accepted-contract tests;
4. unmodified `lvl1-16.json`;
5. secondary recording/build only after the early gate passes.

## 26. Candidate test design

Future Level 20 tests should verify:
- positive `$D0`/`1.5f` speed;
- all-lane `$E0` initialization;
- actor height reaches the named near-rim policy;
- actor and lane-tip growth remain separate;
- deep `$20` reversal clamps and reverses;
- `$F2` hop selects a shortest Spike lane deterministically;
- `$F0` return state and repeated climb;
- one/two Spiker independence;
- pending supply restarts the identity;
- zero pending converts to two-cargo Tanker terminal state;
- ordinary shots destroy positive-height Spikers;
- enemy projectile lead remains;
- completion cannot deadlock with remaining normal Spikers.

These tests must use named Level 20 ROM/project constants, not copy Level 15 host values.

## 27. Freeze tests

Permanent freeze coverage must assert no effective behavior change for Levels 4-16:
- existing speeds/configuration remain;
- synthetic or existing accepted policy remains unless explicitly opened;
- recording exactness;
- Level 15 near-rim control remains accepted;
- Levels 17-19 remain actor-free.

## 28. Narrow implementation recommendation

Do not implement in this investigation. If authorized later:
1. Add a reusable Level 20 opt-in lifecycle policy through `LevelConfiguration`.
2. Reuse shared actor identity, Spike-tip state, ledger, firing, and combat systems.
3. Add named ROM-coordinate-to-host mapping for deep, near-rim, return, and seed values.
4. Implement shortest-lane selection in a separate reusable helper.
5. Preserve earlier behavior by policy default.
6. Add Level 20 candidate tests.
7. Run immutable accepted-contract tests.
8. Play the unmodified `lvl1-16.json` recording as the mandatory early gate.
9. Only after all automated gates pass, provide manual Level 20 launch and stop.

## 29. Evidence classifications

- **ROM-BACKED:** eligibility, `$D0`, `$FE80`, `1.5`, `$E0`, `$20`, `$F0`, `$F1`, `$F2`, P-code, lane-hop, pending, and conversion.
- **MAME-OBSERVED:** positive climb, near-rim reach, destroyability, projectile lead, and completion in the stated Level 20 target.
- **EXISTING ACCEPTED PROJECT BEHAVIOR:** Levels 1-19 freeze and Level 15 control.
- **PROJECT TRANSLATION:** C# 1.5 host speed and ROM-coordinate-to-host envelope mapping.
- **PROJECT CALIBRATION:** existing earlier-level speed/calibration values.
- **REFERENCE-DERIVED:** existing `Growth > 100` and random-retreat logic.
- **REJECTED:** broad near-rim/hop lifecycle applied globally.
- **DEVELOPMENT-ONLY:** synthetic tests and state placement.
- **UNRESOLVED:** exact post-implementation frame/cadence perception, pending lane-hop cadence, and manual acceptance.

## 30. Historical finding freshness classifications

Still valid:
- speed root cause;
- `3.0 > 1.5`;
- ordinary-shot positive-height consequence;
- Level 20 eligibility;
- frozen earlier behavior;
- rollback.

Historical/superseded:
- historical report's "ready for bounded generic maximum-height correction";
- exact generic shared-policy implementation as an immediate action.

Rejected:
- global removal of Growth retreat;
- global lane-hop/pending policy;
- shortest-lane behavior applied without per-level opt-in;
- stale test rewrites and broad implementation.

## 31. Unresolved issues

- Exact C# frame/cadence timing for ROM lane-hop transition.
- Exact host mapping calibration for visual near-rim threshold; ROM semantics establish `$F2`, but not an exact C# visual unit claim.
- One/two-Spiker interaction in live Level 20.
- Manual Level 20 repeated lifecycle and terminal feel.

## 32. Readiness result

## READY FOR NARROW LEVEL 20 SPIKER ENVELOPE IMPLEMENTATION

The result is ready for a narrowly scoped future implementation because:
- Level 20-specific inputs are identified;
- the rejected global mechanism is understood;
- the existing frozen behavior can be preserved through a semantic opt-in policy;
- speed is independently resolved and remains frozen;
- accepted-contract tests can remain unchanged;
- the recording gate is explicit.

This readiness is implementation authorization only. It does not establish manual Level 20 behavior.

## 33. Exact blockers

There is no read-only investigation blocker. Manual acceptance and exact frame-feel calibration remain future manual gates, not blockers to candidate implementation design.

## 34. Files/resources inspected

- `.github/copilot-instructions.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `Reference/arcade/Tempest Rom Source code.md`
- current and historical reports listed in this prompt
- `src/Tempest.Game/Gameplay/Spiker.cs`
- `src/Tempest.Game/Levels/ActiveSpikerSpeedResolver.cs`
- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `src/Tempest.Game/TempestGame.cs`
- Level 4, 7, 9, 15, 16, 20, and recording-related tests

Protected scratchpad, raw ROM contents, screenshots, videos, and UserData were not used.

## 35. Commands/calculations

- Verified branch, HEAD, upstream, ahead/behind, staging, and worktree state.
- Read only the disassembly source text and project C#/tests.
- Calculated Level 20 host starting Spike: `(0xF0 - 0xE0) * 400 / 224 = 28.571428f`.
- Verified Level 20 ROM speed: `$D0` -> `$FE80` -> signed magnitude `1.5`.
- Verified projectile/Spiker invariant: C# `3.0f > 1.5f`.
- No build, test, gameplay launch, recording playback, ROM enumeration, or protected-material command was used.

## 36. Production changed

No.

## 37. Tests changed

No.

## 38. Durable docs changed

No.

## 39. Recordings changed

No.

## 40. Stage/commit/push

No staging, commit, or push.

## 41. Level 21+

Untouched and unsupported.

## 42. Recommended next step

An explicitly authorized future milestone may implement a Level 20 opt-in reusable Spiker envelope policy, then run focused candidate tests and immutable accepted-contract tests before the unmodified `lvl1-16.json` early gate. If the freeze gate diverges, implementation stops. Manual Level 20 acceptance remains Neal's authority.
