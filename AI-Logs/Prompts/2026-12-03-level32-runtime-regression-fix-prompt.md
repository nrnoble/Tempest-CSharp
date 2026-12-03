# Level 32 Runtime Regression Fix

Neal requested: "Fix this runtime error. This appear to be a runtime
regresssion that has been fixed more than once before. Explain why what
caused it and update report. If regression, why do we keep encounting and
fixing the same regression."

User command:
`dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10 --invincible`

User-provided failure: `System.InvalidOperationException: An inward pivot ray
did not intersect its closed tube polygon.` Stack: Level polygon-boundary
distance -> Flipper pivot endpoints -> VectorRenderer Flipper projection/draw.
Graphics/audio initialized successfully before the exception.

Scope: investigate prior fixes and current Level 32 configuration, reproduce
headlessly, correct the smallest candidate-only layer, add regression coverage,
validate frozen Levels 1-31, and write a follow-up report explaining cause and
recurrence. Preserve previous candidate/unrelated work. Do not launch the
interactive game or modify protected assets. Manual acceptance remains pending;
no stage, commit, or push authorization. Level 33+ remains unsupported.
Historical reports remain unchanged; the corrective report supersedes only
the relevant candidate readiness/reuse claims.

The completion token was supplied by Neal in the preflight form:

TEMPEST-END-LEVEL32-RUNTIME-REGRESSION-FIX
