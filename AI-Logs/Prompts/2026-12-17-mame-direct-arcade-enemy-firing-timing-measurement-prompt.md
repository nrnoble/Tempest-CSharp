# Tempest MAME MCP: Direct Arcade Enemy-Firing Timing Measurement

Task type: Controlled arcade timing measurement

Scope: Existing validated MAME MCP infrastructure

Primary objective: Measure original Tempest arcade enemy-firing timing and compare it with the C# project's accepted 20 Hz firing cadence.

## Baseline and environment

- Reuse the accepted MAME MCP implementation at `C:\Users\nrnob\Tools\mame-mcp`, commit `77a432d6d818c265a136e091e842c34a624350f0`.
- Use MAME 0.289, driver `tempest2`, recording `C:\Users\nrnob\Downloads\MAME089\inp\MCP-TestFile1.inp`, and existing automatic EAROM seeding.
- Do not repeat accepted MCP implementation validation, modify the recording, alter EAROM/ROMs, create another recording, run broad tests, or launch another full playback after the bounded measurement.
- Preserve pre-existing repository and session state.

## Measurement objective

Measure these ROM locations:

- `$A2A6`: shared `enm_shoot` routine entry.
- `$A2CC`: eligible POKEY-random firing trial.
- `$A2F9`: successful projectile allocation.

Treat routine entry, trial, and allocation as distinct quantities. The C# accepted firing-opportunity cadence is 20 Hz; the former nominal default was 27.34375 Hz. Do not assume either matches the arcade before measurement.

## Measurement-validity preflight

Before playback, verify whether existing instrumentation can provide:

1. exact or sufficiently precise emulated-time/frame boundaries;
2. event order;
3. hit-time active-gameplay state;
4. a reliable active-gameplay interval;
5. projectile-allocation counts.

Do not treat capture harvest timestamps as exact breakpoint-hit timestamps. If a valid aggregate measurement cannot be established from existing capabilities, stop before playback and identify the missing capability. Do not implement an instrumentation enhancement in this task.

## Active-gameplay discrimination

Use the established predicate:

- `$0000 == $04`;
- `($0005 & $80) != 0`;
- `($0005 & $40) != 0`;
- `$0048 > 0`.

Use `$0046` for player level identity. Exclude attract mode, death/reconstruction, transitions, and other non-playing time. Preserve level identity.

## Bounded experiment

If preflight passes:

1. Start one managed `tempest2` recorded-input session using the specified recording.
2. Batch all useful observations in one multi-location capture.
3. Use explicit event and wall-time limits.
4. Do not inject gameplay inputs.
5. Preserve zero-drop evidence and verify cleanup.

Report:

- routine-entry count, valid active duration, cadence, and timing limitations;
- firing-trial count and relationship to routine execution;
- projectile-allocation count and rate;
- Level 1, 2, and 3 findings, plus partial Level 4 evidence if present;
- direct comparison with 20 Hz and 27.34375 Hz without conflating routine opportunities and projectile allocations.

## Integrity labels

Distinguish:

- **MEASURED**: established directly by valid MAME instrumentation.
- **DERIVED**: calculated from measured values.
- **INCONCLUSIVE**: insufficient or incompatible evidence.
- **NOT MEASURED**: unavailable or outside the experiment.

Do not report a precise cadence whose denominator includes unknown non-playing time. Do not infer per-enemy repeat-fire probabilities, Tanker intervals, or Spiker intervals. Do not claim arcade observation from ROM/C# configuration alone.

## Restrictions

Do not modify MAME MCP production source, Tempest C# gameplay, the accepted 20 Hz default, debugger instrumentation, EAROM initialization, or unrelated mechanics. Do not inspect screenshots/video frames, run the full test suite, commit, or push.

## Reporting and completion

Preserve raw evidence in the managed MCP evidence directory. Save a concise corresponding report in `AI-Logs/Reports` with environment, active-play validation, breakpoint meanings, counts, measured/derived frequencies, level findings, C# comparison, limitations, and one practical recommendation. Stop after reporting.

The task completes as **MEASUREMENT SUCCESSFUL**, **PARTIAL**, or **BLOCKED**, according to the evidence.

TEMPEST-END-MAME-ARCADE-ENEMY-FIRING-TIMING-MEASUREMENT
