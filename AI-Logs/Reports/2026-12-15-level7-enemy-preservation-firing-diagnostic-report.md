# 2026-12-15 Level 7 Enemy-Preservation Firing Diagnostic

## A. Executive conclusion

**MIXED RESULTS**

Enemy preservation does not establish a clear measurement advantage across the
five-seed Level 7 sample. It increased eligible Tanker decisions and improved
Spiker repeat-fire percentages, especially at 20 Hz, but it also reduced
observed Spiker exposure and sharply reduced 27.34375-Hz Spiker inter-shot
interval volume. Tanker repeat-fire was sparse in both policies.

The result is not arcade-significant evidence and does not support changing
the firing frequency or the primary player policy.

## B. Experimental configuration

- Starting branch: `master`
- Starting HEAD: `d5862255263fde304945c4befa77b03ec864318a`
- Subject: `Test Results` (at diagnostic start)
- Upstream: `origin/master`
- Pre-existing `.gitignore` modification and unrelated untracked material were
  preserved.
- Policies:
  - `CompletionFocusedLevel7Policy`: reused unchanged pilot runs
  - `EnemyPreservationLevel7Policy`: newly executed
- Level: 7
- Tick limit: 12,000 ticks per run
- Mortality: normal
- Super Zapper: disabled
- Existing invincibility: disabled
- Telemetry: existing passive actor/firing histories
- Requested/effective frequencies:
  - 20.000000 Hz requested; 19.999980926513672 Hz effective
  - 27.343750 Hz requested; 27.343769073486328 Hz effective
- Predeclared seeds: `1558015003, 1950150346, 1382399979, 1491869523, 961028781`
- Original pilot runs reused: 10 matching completion-focused seed/frequency runs
- Newly executed runs: 10 enemy-preservation seed/frequency runs
- Total completed: 20 run configurations, of which 10 were reused and 10 newly
  executed

The immutable original completion-focused JSON is:
`C:\Users\nrnob\.copilot\session-state\8b7fc702-0248-4edc-9e51-4b005e60d216\files\headless-enemy-firing-pilot.json`

The preservation output is:
`C:\Users\nrnob\.copilot\session-state\dc326e8a-8c59-4c5e-b009-3eabfb5b858b\files\level7-preservation-diagnostic-runs.json`

The derived summary is:
`C:\Users\nrnob\.copilot\session-state\dc326e8a-8c59-4c5e-b009-3eabfb5b858b\files\level7-preservation-diagnostic-summary.json`

## C. Tanker results

Totals for the five reused completion-focused seeds and five preservation seeds:

| Frequency | Policy | Physical | Eligible actors | Eligible decisions | 0/1/2/3+ shot distribution | Successful shots | Repeat physical actors | Valid inter-shot intervals | Player-destroyed lifetimes |
|---|---|---:|---:|---:|---|---:|---:|---:|---:|
| 20 Hz | Completion | 45 | 45 | 667 | 7/38/0/0 | 38 | 0 | 0 | 17 |
| 20 Hz | Preservation | 44 | 44 | 957 | 2/42/0/0 | 42 | 0 | 0 | 3 |
| 27.34375 Hz | Completion | 49 | 49 | 1251 | 7/37/5/0 | 47 | 5 | 5 | 18 |
| 27.34375 Hz | Preservation | 43 | 43 | 1384 | 5/35/3/0 | 41 | 3 | 3 | 2 |

Preservation produced more Tanker eligible decisions at both frequencies and
substantially fewer player-destroyed Tanker lifetimes. At 27.34375 Hz it also
produced fewer repeat Tankers and fewer repeat intervals. Tanker repeat-fire
remains too sparse to establish a clear preservation advantage.

## D. Spiker results

Totals for the five reused completion-focused seeds and five preservation seeds:

| Frequency | Policy | Physical | Eligible actors | Eligible decisions | 0/1/2/3+ shot distribution | Successful shots | Repeat physical actors | Valid inter-shot intervals | Player-destroyed lifetimes |
|---|---|---:|---:|---:|---|---:|---:|---:|---:|
| 20 Hz | Completion | 98 | 97 | 1733 | 14/69/11/4 | 106 | 15 | 5 | 42 |
| 20 Hz | Preservation | 60 | 60 | 1853 | 0/17/31/12 | 117 | 43 | 17 | 0 |
| 27.34375 Hz | Completion | 83 | 83 | 5113 | 12/38/14/19 | 371 | 33 | 180 | 32 |
| 27.34375 Hz | Preservation | 60 | 60 | 3348 | 0/15/32/13 | 121 | 45 | 25 | 0 |

Preservation produced a much higher repeat-fire fraction among observed
Spikers:

- 20 Hz: 43/60 (71.67%) versus 15/98 (15.31%)
- 27.34375 Hz: 45/60 (75.00%) versus 33/83 (39.76%)

However, preservation observed fewer physical Spikers and much lower
27.34375-Hz total successful shots and valid intervals. It therefore changes
the denominator and measured population in addition to repeat-fire behavior.
The 20-Hz interval count did increase, but 27.34375-Hz interval evidence
decreased markedly. Preservation is favorable for per-actor repeat observations
only in a qualified, smaller-exposure sense.

## E. Exposure and censoring

At 20 Hz, Tanker exposure was 32,167 ticks for preservation versus 28,877 ticks
for completion, while Spiker exposure was 49,741 versus 63,474 ticks. At
27.34375 Hz, preservation exposure was 25,116 Tanker ticks versus 27,168 and
44,524 Spiker ticks versus 96,275.

Preservation eliminated observed player-destroyed Spiker lifetimes and reduced
Tanker destruction, but it also introduced many run-boundary censored Spiker
lifetime episodes:

- 20 Hz: 20 preservation Spiker lifetime episodes censored by run termination,
  versus 16 completion episodes
- 27.34375 Hz: 20 versus 13

Preservation had 40 player-death-interrupted Spiker lifetime episodes at each
frequency, compared with 38 at 20 Hz and 35 at 27.34375 Hz for completion.
Tanker player-death interruption was 8/10 for preservation versus 7/10 for
completion.

The preservation policy therefore leaves some actors alive but does not show
uniformly longer or more complete exposure; short, player-death-interrupted or
GameOver-censored lifetimes still dominate.

## F. Gameplay outcomes

The matched per-seed outcomes were:

| Frequency | Policy | 1558015003 | 1950150346 | 1382399979 | 1491869523 | 961028781 |
|---|---|---|---|---|---|---|
| 20 Hz | Completion | GameOver/1969/3 deaths | GameOver/2200/3 | GameOver/1440/3 | GameOver/1659/3 | GameOver/1778/3 |
| 20 Hz | Preservation | GameOver/1835/3 deaths | GameOver/1922/3 | GameOver/2420/3 | GameOver/2035/3 | GameOver/1857/3 |
| 27.34375 Hz | Completion | GameOver/2441/3 deaths | GameOver/2207/3 | GameOver/1766/3 | GameOver/1811/3 | Timeout/12000/1 |
| 27.34375 Hz | Preservation | GameOver/1922/3 deaths | GameOver/2286/3 | GameOver/1823/3 | GameOver/1808/3 | GameOver/1730/3 |

All ten preservation runs ended in GameOver with 3 deaths. There were no
completion runs or timeouts in the preservation set. The completion set had
nine GameOvers and one timeout. Preservation ran to an average of 2,096.8 ticks
at 20 Hz and 1,913.8 ticks at 27.34375 Hz.

## G. Measurement integrity

Integrity checks performed:

- Correct policy: each preservation run used
  `AdaptivePlayerPolicyFactory` with `EnemyPreservationLevel7Policy`.
- Correct frequency: requested 20 Hz or 27.34375 Hz was passed to the scenario.
- Super Zapper: disabled in every run.
- Normal mortality and invincibility disabled.
- Seed pairing: all five manifest seeds ran at both frequencies.
- Completion reuse: only first-five-seed, matching Level 7 completion entries
  were reused from the original pilot JSON.
- Enemy identity: existing physical/lifetime accounting was retained.
- Successful-shot histories: zero successful shots and successful-shot counts
  were taken from existing passive histories.
- Censoring: `FullyObserved`, `PlayerDeathReconstructionInterrupted`, and
  `RunBoundaryCensored` fields were retained.
- No failed or unfavorable preservation seed was omitted or replaced.
- No run was pooled across policies.

No unsuccessful preservation run was silently omitted. The ten runs all
completed valid bounded simulations but all were censored by normal survival
termination.

## H. Interpretation

The central question is answered as **MIXED RESULTS**:

- Preservation improved 20-Hz Spiker repeat-fire concentration and Tanker
  eligible decisions.
- Preservation did not improve 27.34375-Hz Tanker or Spiker measurement volume.
- Preservation had substantially fewer player-destroyed Spiker lifetimes.
- Preservation also had fewer observed Spikers and lower 27.34375-Hz exposure
  and successful-shot/interval totals.
- Faster GameOver termination in the 27.34375-Hz preservation runs limited
  useful observation despite leaving fewer enemies unengaged.

Preservation is not preferable as a universal replacement for the
completion-focused policy. It may be useful as a supplemental 20-Hz Spiker
cohort, but it is not established as superior for Tanker timing or 27.34375-Hz
frequency discrimination.

## I. Recommended next step

No larger sample or firing-frequency change is recommended. The next bounded
milestone should remain read-only and should improve the interpretation of
existing measurement quality: add or verify a passive per-actor exposure table
that separates complete, player-destruction, player-death, run-boundary,
remaining, and reserve-reentry lifetimes before considering a separately
scoped Spiker-only preservation study.

This recommendation does not authorize policy changes, invincibility,
additional seeds, or frequency tuning.

## J. Repository status

- Production gameplay unchanged.
- Player policies unchanged.
- Shared firing scheduler and probabilities unchanged.
- Telemetry unchanged.
- Accepted recordings and durable specifications unchanged.
- Original pilot JSON unchanged.
- Corrected statistical summary unchanged.
- No test or source file was modified.
- No staged files, commit, or push occurred.
- Existing `.gitignore` modification and unrelated untracked work remain
  untouched.
- The only repository additions are this report and the paired prompt under
  `AI-Logs/`.

Completion token: `TEMPEST-END-LEVEL7-ENEMY-PRESERVATION-FIRING-DIAGNOSTIC`
