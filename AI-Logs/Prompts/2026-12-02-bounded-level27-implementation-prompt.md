# Tempest Level 27 Bounded Configuration and Implementation

Implement displayed Level 27 only. Accepted Levels 1-26 are frozen; Level 27 is
the sole candidate and Level 28+ remains unsupported. Follow the candidate
implementation lifecycle through automated validation and manual handoff, then
stop with manual acceptance pending. Do not commit or push.

Use the 2026-12-02 Level 26 final closeout as immediate authority and current
behavior-spec/development-note sections as durable references. Preserve all
pre-existing worktree and untracked artifacts; inspect relevant pre-existing
test edits before integrating boundary assertions. Do not revive stale
candidates or superseded methods.

Establish only Level 27-specific configuration from the active local ROM rows
and current consumers: level mapping, supply, species bounds/eligibility,
physical envelope, cargo, starting Spikes, speeds, firing, Pulsar/Fuseball
parameters, and palette. Record each value, provenance classification, and
existing C# representation in the implementation report. Stop before source
implementation if any required configuration value remains unknown.

Neal has accepted Level 27 Flipper movement as the Level 11 semantic behavior.
Reuse that behavior without decoding Level 27 Flipper movement data or
questioning the mapping. Do not investigate enemy fundamentals, Pulsar
behavior, Tanker/projectile speed, or MAME runtime behavior. Preserve the
accepted Levels 21-32 shared projectile translation and global DEVELOPMENT-
ONLY `--invincible` path.

Reuse canonical Level 11 presentation for Level 27 without per-level geometry,
frame, calibration, perspective, scale, placement, or offset changes. Implement
the Level 26 -> ExitZoom -> Level 27 Approach -> Playing transition; make Level
27 terminal and Level 28 unsupported; support existing direct-start CLI forms.
Do not change accepted Level 26 gameplay beyond this progression boundary or
alter Levels 1-25.

Add focused coverage for Level 27 configuration, Level 11 Flipper-strategy
reuse, Level 11/27 production-presentation equivalence, progression and
terminal boundary, shared higher-level projectile speed, and global
invincibility. Reuse existing actor/completion/reconstruction coverage without
duplicating fundamentals. Run the required protected campaign profile and
Level-17-origin recording unchanged, the full solution suite with bounded hang
timeout, a fresh non-incremental Release build, and `git diff --check`.
Never regenerate protected recordings/profiles or launch the game or MAME.

Create the paired implementation report and Process Audit under the specified
AI-Logs directories. The report must include the Level 27 configuration sheet,
composition verification, changed paths, validation results, manual commands,
and pending manual acceptance. The audit must record whether any redundant
Flipper rediscovery, stale method, new behavior inference, MAME work, or scope
drift occurred. Do not create Session Thoughts.

Manual commands:

```powershell
dotnet run --project src\Tempest.Game -- --start-level 27 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 26 --lives 10
dotnet run --project src\Tempest.Game -- --start-level 27 --lives 10 --invincible
```

Manual acceptance remains Neal's responsibility. On automated PASS, provide
the task-appropriate handoff and stop.

TEMPEST-END-BOUNDED-LEVEL27-IMPLEMENTATION-COMPLETE
