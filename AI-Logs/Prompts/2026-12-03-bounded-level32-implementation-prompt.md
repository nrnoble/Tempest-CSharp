# Tempest Level 32 Bounded Configuration and Implementation

## Scope

Implement displayed Level 32 only. Starting checkpoint: production Levels 1–31
are accepted and frozen; Level 31 is terminal; Level 32 is the only candidate;
Level 33+ remains unsupported.

Establish Level 32 configuration from current authority and local ROM data,
identify selector/policy ownership, preserve accepted Level 16 Flipper and
presentation behavior, then implement through existing production seams.
Prove real production selector dispatch and mixed admission. Preserve accepted
Level 16 shared-center behavior and Level 31 configuration except the required
terminal-to-progression boundary.

Do not research Level 32 Flipper movement or decode its P-code. Do not
re-investigate accepted enemy fundamentals, launch MAME, launch the interactive
game, redesign architecture, implement Level 33, stage, commit, or push.
Treat Level 31’s accepted raw speed `$60` and practical host speed `3.09375`
as frozen. Compare Level 32’s proposed speed against accepted Levels 29–31;
do not derive an anomalous host speed from raw data. Preserve projectile speed
5 and prove positive Tanker-shot lead. Keep Pulsar speed independent of the
Flipper/Tanker speed constant.

## Validation and handoff

Run Level 32 configuration and production-selector tests, mixed admission,
Level 16 Flipper/presentation/shared-center reuse, progression/terminal and
direct-start checks, speed/projectile lead, cargo, `--invincible`, actor and
completion/reconstruction checks, frozen Levels 1–31 contracts, protected
Levels 1–16 campaign profile, protected Level 17-origin recording, bounded
full suite, fresh non-incremental Release build, and `git diff --check`.
Do not regenerate protected assets.

If automated validation passes, provide:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 31 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 32 --lives 10 --invincible
```

Manual acceptance remains pending until Neal accepts Level 32. Stop after
handoff. Required completion token:

TEMPEST-END-BOUNDED-LEVEL32-IMPLEMENTATION-COMPLETE
