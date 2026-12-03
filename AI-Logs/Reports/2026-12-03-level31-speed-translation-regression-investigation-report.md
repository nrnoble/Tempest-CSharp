# Level 31 Flipper/Tanker Speed-Translation Regression Investigation

Date: 2026-12-03

## Executive summary

**LEVEL 31 SPEED TRANSLATION BUG IDENTIFIED — READY FOR BOUNDED CORRECTION.**
The candidate's 5.0 comes from the explicit Level 31 project host-speed
translation assigned to raw `$60`, not from a wrong effective-level index or
an automatic shared converter. It makes the Tanker match the accepted
5-host-unit/update projectile speed, eliminating the projectile's climb lead.

For the bounded candidate correction, reuse the established practical host
translation of **3.09375**. This is not merely the nearest-level value: that
same accepted host value appears in the Level 23, 26, 27, and 30 speed rows.
It is a recurring Levels 17-30 project translation consistent with Neal's
reported practical stability, without asserting an exact ROM invariant.
Changing only the Level 31 host-speed constant would yield a positive
`5 - 3.09375 = 1.90625` host units/update projectile lead. Manual retest and
acceptance remain pending; no correction was made here.

## Authority and starting state

- The current task identifies Levels 1-30 as accepted/frozen and Level 31 as
  the candidate. The current Level 30 durable records and its manual closeout
  corroborate that boundary.
- Read completely:
  `AI-Logs/Reports/2026-12-03-level31-selector-dispatch-correction-report.md`
  and `AI-Logs/Reports/2026-12-02-bounded-level31-implementation-report.md`.
  The selector correction report explicitly leaves speed unchanged and assigns
  it to a separate manual-retest follow-up.
- Read the current Level 29/30 speed entries in `TEMPEST-BEHAVIOR-SPEC.md`
  and `TEMPEST-DEVELOPMENT-NOTES.md`. They record Level 29 as 3.375 and Level
  30 as 3.09375; both are manually accepted practical project translations.
- Starting branch `master`, HEAD `87d5853412f65b584d169d0b0b5d6afaa0b662cc`,
  tracking `origin/master`; index empty. Many tracked files were already
  modified and many unrelated AI logs were untracked. The candidate's
  `Level31WaveSelection.cs` and `Level31ProductionTests.cs` were also already
  untracked. All pre-existing work was preserved; no files were staged.
- Level 31 remains an unaccepted candidate. No MAME, debugger, interactive
  game, or recording was used.

## Symptom and evidence boundary

Neal reports that after the selector correction, Tanker projectiles do not
pull ahead: Tanker and projectile move at approximately the same rate. Neal's
MAME observation is that enemy climb speed appears practically consistent
across Levels 17-32, not that every ROM speed is numerically identical.
Previously established Level 20/21 runtime measurements are accepted context
only; they were not repeated or reinterpreted.

The accepted projectile translation remains 5 host units/update for effective
Levels 21-32. In `LevelConfiguration`, this is the shared
`StableHighLevelEnemyBulletMovementSpeed`; it is independent of
Flipper/Tanker climb speed.

## Bounded speed comparison

| Displayed level | Effective parameter level | Raw speed input | Conversion / production path | Host Flipper/Tanker speed | Status |
|---|---:|---:|---|---:|---|
| 29 | 29 | `$94` | Explicit `Level29WaveSelection.MediumFlipperTankerSpeed`; assigned to Level 29 Flipper config and passed to Tanker | 3.375 | Accepted |
| 30 | 30 | `$9D` | Explicit `Level30WaveSelection.MediumFlipperTankerSpeed`; assigned to Level 30 Flipper config and passed to Tanker | 3.09375 | Accepted |
| 31 | 31 | `$60` | Explicit `Level31WaveSelection.MediumFlipperTankerSpeed`; assigned to Level 31 Flipper config and passed to Tanker | 5.0 | Candidate; manual speed retest pending |

Sources: `Level29WaveSelection.cs:23,32`,
`Level30WaveSelection.cs:23,32`, `Level31WaveSelection.cs:22,31`;
`LevelConfiguration.cs:1242-1341`; `TempestGame.cs:1796-1826`.

## Diagnosis

1. **Origin of 5.0:** `Level31WaveSelection.FlipperSpeedRaw` is `$60`, while
   `MediumFlipperTankerSpeed` is explicitly defined as `5f`. The Level 31
   implementation report's configuration sheet calls this a fixed-point speed
   translation. In current production C#, raw and host values are stored as
   separate constants; no runtime generic speed-conversion function produces
   the value.
2. **No indexing defect:** Level 31 explicitly sets
   `EffectiveGameplayParameterLevelOverride = 31`. The Level 31 production
   configuration and policy select Level 31's own speed constant. Levels 29
   and 30 likewise resolve to their own effective rows.
3. **Translation/model defect:** `$60` is the candidate's raw input, not a
   host speed. The chosen host value 5.0 is a Level 31 project translation,
   not a literal conversion enforced by shared runtime code. It is anomalously
   above the accepted Level 29/30 practical representations (3.375 and
   3.09375) and conflicts with Neal's supplied practical stability evidence.
   The first incorrect decision is assigning this candidate row a 5.0 host
   translation; there is no evidence here of a wrong table index or effective
   parameter mapping.
4. **Existing practical model:** 3.09375 is not only the Level 30 value; the
   same accepted practical speed is used for Levels 23, 26, 27, and 30. This
   recurring host representation is a better bounded reuse than selecting
   Level 30 solely because it is adjacent. Level 29's 3.375 is also accepted
   and close, but is not the repeated value identified by this comparison.
5. **Consumer scope:** Level 31's shared configuration assigns this value to
   `Flipper.ClimbSpeed`; Flipper climb updates consume that tuning. Tankers
   are explicitly constructed with the Level 31 speed in `TempestGame`.
   Therefore the correction affects Level 31 Tanker climbing and below-rim
   Flipper climbing only. It does not change Flipper routing/patterns or
   Spiker speed.

## Projectile-lead implications

Projectile speed stays 5 throughout:

| Tanker translation considered | Projectile minus Tanker speed |
|---:|---:|
| Current Level 31: 5.0 | 0 |
| Accepted Level 29 model: 3.375 | +1.625 |
| Recurrent accepted practical model: 3.09375 | +1.90625 |

The proposed existing model therefore yields positive separation close to,
but not chosen to force, the previously observed approximately +2 relationship.
No exact fractional arcade calibration is claimed.

## Correction readiness and frozen behavior

```
Current Level 31 speed source:
Level31WaveSelection.MediumFlipperTankerSpeed (5f), selected in
LevelConfiguration.Level31Production and passed to Level 31 Tankers.

Why 5.0 occurs:
The candidate explicitly assigns 5f to raw speed $60 as its project
translation; there is no generic runtime conversion or indexing error.

Why that is wrong for the current project translation:
It creates a 5.0 enemy climb pace equal to the accepted projectile pace,
contradicting the no-lead symptom and Neal's practical stable-climb observation.

Existing accepted replacement model:
3.09375 host units/update, a recurring practical translation in Levels 23,
26, 27, and 30.

Expected resulting projectile lead:
5 - 3.09375 = +1.90625 host units/update.

Expected affected gameplay:
Level 31 Flipper and Tanker climb speed only.
```

Recommended correction surface, when separately authorized: change only the
Level 31 host translation at `Level31WaveSelection.MediumFlipperTankerSpeed`.
Keep raw `$60`, Level 31 indexing, accepted projectile speed, selector fix,
caps, Flipper behavior, presentation, and Levels 1-30 unchanged.

The selector-dispatch correction remains untouched. Level 31 caps remain
Pulsars 4 / Fuseballs 1 / Spikers 1. Level 15 Flipper behavior and movement
pattern remain untouched. No production or permanent test file was edited.

## Validation and disposition

- Focused source/configuration/test-assertion comparison for Levels 29-31:
  **PASS**; existing Level 29/30/31 tests assert their raw and host values.
- Repeated-value check limited to Levels 23, 26, 27, and 30:
  **PASS — 3.09375 in all four existing accepted rows**.
- Automated test execution: **NOT RUN**; this read-only investigation changed
  no production or test code, and existing assertions/source provided the
  requested focused comparison.
- `git diff --check`: **PASS** after artifact creation. The three new
  artifacts also have no trailing whitespace.
- Manual game and MAME: **NOT RUN**, as required.
- Staging/commit/push: **NONE**.

Neal's manual retest remains required after any separately authorized speed
correction. Level 31 remains an unaccepted candidate.

**LEVEL 31 SPEED TRANSLATION BUG IDENTIFIED — READY FOR BOUNDED CORRECTION**
