# Tempest Level 31 Bounded Configuration and Implementation

Implement displayed Level 31 only. Starting accepted production is Levels 1-30; Level 30 is terminal and Level 31 is the sole candidate. Level 32+ remains unsupported. Preserve Levels 1-30 except the authorized Level 30 -> 31 progression boundary.

Use the current Level 30 final closeout and durable behavior/development documents as current authority. Preserve the pre-existing `.github/copilot-instructions.md` change, Level 30 closeout-report change, and unrelated local AI logs/reference/user artifacts. Do not stage, commit, or push.

Neal's manual MAME configuration values control: `MaximumPulsars = 4` and `MaximumFuseballs = 1`. Determine other Level 31 configuration only from valid Level 31 data and existing accepted project semantics. Record a pre-edit configuration sheet. If a required configuration cannot be established or represented safely, stop and report the blocker.

Reuse accepted Level 15 Flipper semantics and canonical Level 15 presentation for Level 31. Do not investigate Flipper behavior, Pulsar/Fuseball fundamentals, MAME runtime behavior, projectile movement, or the deferred Level 11/27 rendering issue. Reuse Levels 27-32 fundamentals, existing high-level 5-host-units/update projectile translation, and global development-only `--invincible`. Add no architecture cleanup, Level 32 placeholder, or Level-31-specific presentation tuning.

Implement Level 31 configuration/selector, direct startup, Level 30 -> 31 progression, Level 31 terminal/Level 32 unsupported boundaries, and focused tests. Preserve Levels 1-30 behavior, including Level 30 caps 3/1. Do not edit protected recordings or profiles.

Validate focused Level 31 production/configuration and cap tests, Level 15 Flipper/presentation reuse, progression/start/terminal boundaries, projectile and invincibility behavior, relevant actor/completion/reconstruction regressions, frozen Levels 1-30 contracts, the Levels 1-16 campaign profile, protected Level 17-origin recording, the full suite with a bounded timeout, a fresh non-incremental Release build, and `git diff --check`. Do not launch the game or MAME. If automated validation passes, provide these manual commands and leave acceptance pending:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 30 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10 --invincible
```

Create a paired report and Process Audit under `AI-Logs/Reports/` and `AI-Logs/Process Audits/`. Do not stage, commit, or push.

TEMPEST-END-BOUNDED-LEVEL31-IMPLEMENTATION-COMPLETE
