# Level 200 Canonical Presentation-Owner Runtime Correction

**Task class:** Bounded DEVELOPMENT-ONLY correction / bugfix.

Fix only the deterministic Level 200 canonical presentation-owner runtime
failure. The reported manual launch initialized graphics/audio/resources, then
threw `ArgumentOutOfRangeException` because displayed Level 17 reached
`RomPresentationMetadataCatalog.ForCanonicalOwnerLevel`, whose contract accepts
only canonical first-cycle owners 1-16.

Trace Level 17's current shape/ROM mapping and have Level 200 use the same
resolved canonical owner. Keep displayed diagnostic identity 200, reused
environment identity Level 17, canonical owner as resolved by the existing
mapping, and diagnostic gameplay configuration (25 Pulsars, maximum 3) distinct.
Preserve the metadata catalog contract; do not suppress the exception, accept
arbitrary owner values, or introduce modulo behavior. Do not change Pulsar
behavior or any production behavior in accepted Levels 1-99.

First add and run a production-path automated reproduction through direct
Level 200 startup and Atari-enabled tube/approach projection. Then correct the
smallest safe layer and test canonical metadata/topology/calibration,
Level 17/Level 200 effective tube and player output, palette/HUD identity,
actual Pulsar rendering, and bounded deterministic simulation with the
three-active-Pulsar maximum. Preserve explicit diagnostic startup isolation,
the Pulsar-only identity ledger, current Level 17-compatible Pulsar baseline,
completion/exit, and terminal behavior.

Run focused Level 200 tests, affected presentation and Level 17 regressions,
Level 99/progression/startup isolation, the accepted campaign/profile gate,
the full solution test suite, a fresh non-incremental Release build, and
`git diff --check`. Do not launch interactive Tempest. Manual observation
remains PENDING; provide Neal exactly:

```text
dotnet run --project src\Tempest.Game -- --start-level 200 --lives 20
dotnet run --project src\Tempest.Game -- --start-level 200 --invincible
```

Ask Neal to verify startup/presentation, tube and Blaster alignment, Pulsar-only
enemies, the three-active-Pulsar cap, and that Pulsar behavior is observable;
do not ask for Pulsar-fidelity acceptance. Do not stage, commit, or push.

TEMPEST-END-LEVEL200-CANONICAL-PRESENTATION-OWNER-RUNTIME-CORRECTION-COMPLETE
