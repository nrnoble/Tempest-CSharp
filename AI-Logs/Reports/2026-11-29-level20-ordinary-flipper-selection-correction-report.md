# Level 20 Ordinary-Flipper Selection Correction

Date: 2026-11-29

Status: **AUTOMATED COMPLETE - MANUAL LEVEL 20 ACCEPTANCE PENDING**

## Supersedes

- the Level 20 candidate assumption that positive Flipper availability below maximum makes ordinary original Flipper a valid remaining random choice.

## Does not supersede

- `min_flippers = 0`;
- `max_flippers = 4`;
- original supply 23;
- Tanker cargo two Flippers;
- Tanker 1-1;
- Spiker 1-2;
- Pulsar 2-2;
- Fuseball 0-0;
- Level 20 Spiker envelope candidate;
- Shape 4 presentation;
- Levels 1-19 accepted behavior;
- campaign profile.

## 1. Executive summary

The Level 20 ordinary type selector no longer admits Flipper in the remaining random-selection pool when `MinimumFlippers == 0`. The production configuration now also marks ordinary Flipper selection as disallowed for death/re-entry reconstruction. Tanker cargo remains a separate Flipper identity namespace and the 23 ordinary identities remain unchanged.

The implementation is limited to:

- `Level20WaveSelection.SelectOriginalType`;
- `LevelConfiguration.Level20Production.AllowsOrdinaryFlipperSelection`;
- focused Level 20 tests.

## 2. Prompt preflight

- Exactly one valid standalone completion token was verified:
  `TEMPEST-END-LEVEL20-ORDINARY-FLIPPER-SELECTION-CORRECTION-COMPLETE`.
- The scope was a bounded Level 20 ordinary original-Flipper correction.
- Levels 1-19 remained frozen.
- Level 21+ remained unsupported.
- No enemy-count tuning or fixed composition was introduced.
- Source recording/profile regeneration was not performed.
- No commit or push was authorized or performed.
- Manual Level 20 acceptance remained pending.
- Protected scratchpad/editor-selection context was not authority.

## 3. Starting Git/worktree state

- Branch: `master`
- HEAD: `35f63b7`
- Tracking: `origin/master`
- Ahead/behind: `0/0`
- Existing tracked modifications were present across campaign, presentation, Level 20, and test files.
- Existing untracked prompts, reports, Level 20 source/tests, and protected reference material were present.
- Protected `TEMP/`, `UserData/`, `Videos/`, gameplay recordings, screenshots, and ROM assets were not modified.

## 4. Authority/freshness classification

- **ROM-BACKED:** Level 20 supply 23, physical envelope 7, species parameters, and random remaining selection requiring a nonzero minimum.
- **ROM-BACKED:** Tanker cargo is separate from ordinary supply and consists of two Flippers.
- **PROJECT TRANSLATION:** C# active/latent Flipper unit counting and Egg admission.
- **CANDIDATE IMPLEMENTATION:** the direct correction to Level 20's ordinary selector and re-entry flag.
- **DEVELOPMENT-ONLY:** deterministic selector and synthetic ledger tests.

## 5. Supersedes/does-not-supersede

The superseded behavior is the C# availability rule that added ordinary Flipper to `available` even when `MinimumFlippers == 0`. It does not supersede any separate cargo rule or positive-maximum Flipper accounting.

## 6. Frozen compatibility zone

- Levels 1-19: frozen and unchanged by this correction.
- Level 20: bounded correction scope.
- Level 21+: unsupported and untouched.

## 7. ROM mismatch authority

The immediate authority was `2026-11-29-level20-ordinary-flipper-creation-path-investigation-report.md`, corroborated by `2026-11-29-level20-enemy-composition-rom-audit-report.md`. Their proven mismatch was that positive C# availability was incorrectly treated as sufficient to select an ordinary Level 20 Flipper despite `min_flippers = 0`.

## 8. Selector design before correction

Before correction, `Level20WaveSelection.SelectOriginalType` built required choices for unmet nonzero minima, then built a remaining pool containing Tanker, Spiker, Pulsar, and Flipper. Positive `MaximumFlippers` and positive availability could add Flipper to that pool.

## 9. Corrected Level 20 semantic rule

Level 20 remaining ordinary selection now requires `MinimumFlippers > 0` before Flipper is considered selectable. The implemented rule is:

```text
ordinary species selectable in remaining path
= minimum for that species is nonzero
  AND availability is nonzero
  AND physical capacity permits it
```

This rule is scoped to the Level 20 selector and does not alter earlier-level selectors.

## 10. Ordinary-versus-cargo identity boundary

Ordinary Flipper is a species committed directly to an original identity. Tanker latent cargo, released cargo Flippers, cargo Eggs, re-entry identities, and terminal Spiker-to-Tanker cargo are excluded from ordinary direct selection and remain separate ledger identities.

## 11. Supply preservation

`OrdinaryEnemySupply` remains 23. No original identity is removed, rerouted, or replaced merely to remove ordinary Flipper selection. The ledger test verifies a 23-original ledger and completion remains possible through ROM-eligible species.

## 12. Species parameter preservation

The existing Level 20 parameters remain unchanged:

```text
Flipper 0-4
Tanker 1-1
Spiker 1-2
Pulsar 2-2
Fuseball 0-0
```

## 13. Minimum-satisfaction behavior

The selector continues to return unmet Tanker, Spiker, and Pulsar minima before remaining random selection. Minimum Flippers remains zero, so ordinary Flipper never enters the minimum-required list.

## 14. Remaining-selection behavior

After nonzero minima are satisfied, the remaining pool may contain only species with positive remaining availability and capacity. Level 20 `MaximumFlippers == 4` continues to account for availability and cargo, but it does not make a zero-minimum ordinary Flipper directly selectable.

## 15. One-available-species behavior

A permanent test covers the former Flipper-only state. When only Flipper availability would remain and `MinimumFlippers == 0`, the selector returns `null` rather than inventing an ordinary Flipper or fallback species.

## 16. Deterministic mismatch-state test

The focused test reproduces:

```text
activeTankers = 1
activeSpikers = 2
activePulsars = 2
activeEnemyUnits = 4
activeFlipperUnitsIncludingLatentCargo = 0
```

The corrected result is `null`; no ordinary Flipper is selected.

## 17. Random-selection preservation

The random seam is unchanged. The correction removes an invalid candidate; it does not replace random selection with a fixed sequence.

## 18. Tanker cargo preservation

Level 20 Tanker cargo remains exactly two Flipper identities per Tanker. Tanker cargo movement/program behavior and `max_flippers == 4` accounting are unchanged. The cargo test verifies cargo creation and latent state for a 23-original ledger.

## 19. Terminal-conversion cargo preservation

No terminal Spiker-to-Tanker conversion code or cargo ownership code was changed. Terminal-conversion cargo remains separate from direct ordinary Flipper selection.

## 20. Death/re-entry preservation

`AllowsOrdinaryFlipperSelection` is now false for `Level20Production`, so unresolved ordinary Flipper selections are cleared consistently with the zero-minimum policy during Level 20 reconstruction. No death/re-entry reroll of an already committed identity was introduced.

## 21. Level 20 Spiker-envelope freeze

No Spiker parameter, lifecycle, lane, projectile, pending, or terminal-conversion code was changed. The full `Level20ProductionTests` class passed, including the Level 20 Spiker policy/envelope coverage.

## 22. Level 20 presentation freeze

No Shape 4, projection, calibration, palette, HUD, or entity rendering code was changed for this correction.

## 23. Production files changed

- `src/Tempest.Game/Levels/Level20WaveSelection.cs`
- `src/Tempest.Game/Levels/LevelConfiguration.cs`
- `tests/Tempest.Game.Tests/Level20ProductionTests.cs`

No other production or test file was changed for this correction.

## 24. Tests added/changed

Added focused Level 20 tests for:

- the deterministic former-mismatch state;
- the Flipper-only no-selection behavior;
- required Tanker/Spiker/Pulsar minima;
- ordinary Flipper exclusion;
- random eligible-species preservation;
- original supply 23;
- Tanker cargo two-identity preservation;
- production ordinary-Flipper disallowance.

## 25. Focused selector result

PASS: `Level20ProductionTests`, 27/27.

## 26. Level 20 production result

PASS: 27/27 Level 20 production tests, including configuration, identity, cargo, and Spiker coverage.

## 27. Spiker freeze result

PASS: the Level 20 production test class includes the narrow Spiker envelope and remained 27/27.

## 28. Accepted-contract result

PASS: 202 bounded Levels 12-19 and earlier admission/selector contract tests.

## 29. Campaign-profile result

PASS: 58 campaign/profile and gameplay-recording tests, with the 32 Level 1-16 checkpoint profile gate included.

## 30. First mismatch details if any

The full suite initially reported one transient Level 16 presentation assertion; that test passed when isolated and the complete suite passed on confirmation rerun. It was not in the Level 20 selector path and was not reproduced as a stable regression.

## 31. Level 17-origin recording

PASS: Gameplay-recording coverage was included in the passing 58-test campaign/profile group. No source recording or profile was modified.

## 32. Broader focused result

PASS: Level 20, early accepted contracts, profile/recording groups, and the bounded earlier-level suites all passed.

## 33. Full-suite result

PASS: 2146/2146 test project tests.

## 34. Release-build result

PASS: fresh non-incremental Release rebuild succeeded with 0 warnings and 0 errors.

## 35. `git diff --check`

PASS: no whitespace errors.

## 36. Profile unchanged

PASS: `tests/Tempest.Game.Tests/TestData/lvl1-16-profile.json` has no diff.

## 37. Recording unchanged

PASS: `TEMP/GameplayRecordings/lvl1-16.json` has no diff.

## 38. Evidence classifications

- ROM-BACKED: selector mismatch and species parameters.
- PROJECT TRANSLATION: C# active/cargo physical-unit accounting.
- DEVELOPMENT-ONLY: deterministic synthetic selector states.
- No arcade-accepted or manual gameplay acceptance claim is made.

## 39. Manual launch command

```text
dotnet run --project src\Tempest.Game -- --start-level 20 --lives 10
```

Optional natural transition:

```text
dotnet run --project src\Tempest.Game -- --start-level 19 --lives 10
```

## 40. Neutral observation checklist

- Observe overall Level 20 enemy composition without targeting a preconceived count.
- Observe visible Flippers through Tanker cargo.
- Observe Tanker cargo releasing Flippers normally.
- Observe Tanker, Spiker, and Pulsar population behavior remaining natural.
- Observe Fuseballs remaining absent.
- Observe Spiker near-rim behavior remaining correct.
- Observe starting Spikes and dynamic Spike interaction remaining correct.
- Observe firing pressure remaining natural.
- Observe wave completion remaining normal.
- Observe direct and natural Level 20 startup.
- Observe no obvious regression in Levels 1-19.

## 41. Manual acceptance status

Manual Level 20 gameplay acceptance remains pending.

## 42. Final Git/worktree state

Branch `master` remains at HEAD `35f63b7`, tracking `origin/master`, with pre-existing tracked modifications plus the Level 20 correction and AI artifacts.

## 43. Stage/commit/push

None. The worktree has no staged changes; no commit or push was performed.

## 44. Level 21+ untouched

Level 21+ implementation remains unsupported and untouched.

## 45. Recommended next step

Neal should manually launch Level 20 using the direct command above, observe the neutral checklist, and then decide whether to accept or revise the Level 20 ordinary-Flipper correction.
