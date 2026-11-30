# Development-Only Global Invincible Blaster Diagnostic

## FAIL-CLOSED COMPLETION-TOKEN CHECK

Read the entire user-provided task before taking any action.

Before tools, files, commands, modifications, tests, builds, or repository actions:

1. Locate the completion token near the end of this user-provided task.
2. Verify that exactly one complete token beginning with `TEMPEST-END-` appears on a line by itself.
3. VS Code/agent-generated reminders, tagged-file information, attachment metadata, and other system-generated context after the user's completion token do not invalidate it.
4. This check exists to detect an incomplete or truncated user task.
5. If exactly one complete standalone `TEMPEST-END-` token cannot be found, STOP before any project or repository action and explain why.

---

# Task

Implement a development-only command-line diagnostic that makes the Blaster invincible during normal gameplay.

Command-line option:

`--invincible`

The purpose is to let Neal observe difficult or dangerous enemy behavior for extended periods without repeated Blaster destruction interrupting the observation.

A current Pulsar behavior issue is one intended observation target during Levels 25–32, but the Pulsar issue itself is outside this task.

Do not investigate or change Pulsar behavior.

Do not implement Level 25 or any other unsupported level.

Do not change normal gameplay when the option is absent.

Classify the feature as:

`DEVELOPMENT-ONLY`

---

# Global applicability with no level restrictions

`--invincible` is a global Blaster diagnostic.

It must not contain any level-specific restrictions.

It must work automatically with every level that normal production currently supports and with every future level when that level becomes supported.

Do not create:

- an allowed-level list;
- a minimum diagnostic level;
- a maximum diagnostic level;
- per-level invincibility settings;
- displayed-level conditions;
- effective-level conditions;
- shape-specific conditions;
- cycle-specific conditions;
- future maintenance requiring each new level to opt into invincibility.

Required rule:

`Supported level + --invincible = supported and invincible`

`Unsupported level + --invincible = still unsupported`

The option must not extend the campaign-support boundary.

For example, the option must work now with any supported direct-start level such as Levels 1, 7, 16, and 24.

It must later work automatically with Levels 25 through 99 when those levels become supported, without changes to the invincibility implementation.

Invincibility is a player/runtime diagnostic property, not a level property.

---

# Required behavior

Without `--invincible`:

- gameplay remains exactly unchanged;
- the Blaster can be destroyed normally;
- lives decrement normally;
- PlayerDying, death animation, and re-entry occur normally;
- accepted deterministic playback remains unchanged.

With `--invincible`:

- enemy gameplay interactions cannot destroy the Blaster;
- the Blaster does not enter PlayerDying because of an enemy hit;
- no death animation begins because of the suppressed destruction;
- no life is removed because of the suppressed destruction;
- no re-entry sequence begins because of the suppressed destruction;
- the Blaster remains controllable;
- gameplay continues without interruption.

The intended behavior is:

`Enemy interaction occurs → destruction consequence is suppressed → Blaster remains alive and gameplay continues`

Do not implement invincibility by repeatedly restoring lives or resurrecting the Blaster after death.

Prevent the destruction transition at its authoritative consequence seam.

---

# “Cannot be destroyed,” not “cannot be hit”

Invincible must mean:

> The Blaster cannot be destroyed.

It must not broadly mean:

> The Blaster cannot participate in collision or threat evaluation.

Where practical, preserve normal detection of destroy-capable contact or projectile interactions and suppress only the Blaster-destruction consequence.

Prefer:

`Detect interaction normally → if invincible, do not enter Blaster destruction lifecycle`

over:

`Disable enemy/Blaster collisions globally`

This distinction is important because the diagnostic exists to observe enemy behavior under dangerous conditions.

Do not make the Blaster physically absent from gameplay.

Do not make enemies avoid the Blaster.

Do not disable enemy threats.

---

# Preserve enemy simulation

With `--invincible`, preserve normal:

- enemy movement;
- enemy firing;
- enemy projectiles;
- enemy targeting where applicable;
- rim pursuit;
- Flipper behavior;
- Tanker behavior;
- Tanker cargo;
- Spiker and Spike behavior;
- Pulsar movement, pulse, flipping, and firing eligibility;
- Fuseball behavior;
- enemy collision evaluation where practical;
- enemy destruction by Blaster fire;
- enemy identities and obligations;
- fixed-step timing;
- random-number consumption unless the unavoidable absence of death/re-entry naturally changes later simulation;
- level progression requirements.

Do not make enemies passive.

Do not alter an enemy merely because it contacted or threatened an invincible Blaster, unless the accepted gameplay interaction already changes or resolves that enemy independently of Blaster destruction.

Do not create invincibility-specific enemy behavior.

---

# Blaster controls and capabilities

Preserve normal:

- spinner movement;
- Fire;
- Super Zapper;
- pause;
- screenshot capture;
- other accepted development controls;
- recording controls where compatible;
- playback controls where compatible.

The Blaster must remain fully playable while invincible.

Do not disable firing or Super Zapper.

Do not automatically fire or move the Blaster.

---

# Lives

With `--invincible`:

- suppressed enemy destruction must not decrement lives;
- the existing lives value remains visible and otherwise unchanged;
- do not force lives to an arbitrary number;
- do not continuously refill or reset lives;
- do not bypass unrelated lives initialization.

The diagnostic protects the active Blaster rather than replacing the lives system.

Without the option, lives behavior must remain exact.

---

# Score

Do not award score because an enemy would have destroyed the invincible Blaster.

Scoring must continue only through accepted scoring events.

Do not add an invincibility bonus, penalty, or diagnostic score event.

---

# Wave completion and progression

Invincibility must not:

- auto-destroy enemies;
- waive enemy obligations;
- artificially resolve identities;
- force wave completion;
- block legitimate completion;
- skip levels;
- alter ExitZoom;
- alter Approach;
- alter Super Zapper recharge;
- change terminal-level boundaries;
- enable unsupported levels.

A wave completes only when its normal accepted obligations are resolved.

---

# Presentation

No special gameplay presentation is required.

Do not:

- change Blaster graphics;
- change Blaster color;
- make the Blaster flash;
- add shield graphics;
- add HUD text;
- change enemy graphics;
- change tube presentation;
- change palette;
- add new UI.

This is a runtime diagnostic behavior, not a presentation milestone.

If the existing command-line help or diagnostic summary has a simple normal place to list active options, update it only as necessary. Do not expand into UI work.

---

# CLI behavior

Add one flag:

`--invincible`

Requirements:

- takes no value;
- defaults to false;
- may appear with normal supported command-line options;
- works with direct supported-level startup;
- works with normal campaign startup;
- malformed or unknown near-matches remain rejected under existing parser conventions;
- duplicate-option behavior follows existing parser conventions;
- help or diagnostic usage text is updated if the project currently provides it.

Do not add aliases unless existing project conventions explicitly require an alias.

Examples:

`dotnet run --project src\Tempest.Game -- --start-level 1 --invincible`

`dotnet run --project src\Tempest.Game -- --start-level 16 --lives 10 --invincible`

`dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10 --invincible`

Once Level 25 is supported, the same feature must work automatically with:

`dotnet run --project src\Tempest.Game -- --start-level 25 --lives 10 --invincible`

Do not enable Level 25 in this task.

---

# Architectural boundary

Implement the diagnostic as one semantic runtime option using the project's existing option/configuration conventions, such as:

`DebugOptions.Invincible`

or an equivalent project-consistent name.

Do not scatter displayed-level checks or independent invincibility decisions across enemy classes.

Prefer gating the authoritative shared Blaster-destruction transition at the narrowest safe seam.

Before editing, identify every production path that can destroy the Blaster, including as applicable:

- enemy actor contact;
- enemy projectile contact;
- rim collision or pursuit;
- Pulsar-related Blaster destruction;
- Fuseball-related Blaster destruction;
- Spike interaction if it can destroy the Blaster;
- any shared collision resolver that enters PlayerDying.

Determine whether these paths converge on one authoritative destruction method or state transition.

If they converge, gate that shared consequence.

If there are multiple genuinely independent entry points, handle all of them through one shared invincibility decision rather than duplicating unrelated logic.

Do not perform a broad death-lifecycle refactor.

Do not alter accepted enemy collision mechanics merely to centralize the option.

---

# Non-enemy and explicit administrative behavior

The primary requirement is that enemy gameplay interactions do not destroy the Blaster.

Do not silently expand the feature into unrelated administrative behavior.

Preserve accepted behavior for:

- explicit user quit;
- terminal game state;
- command-line validation;
- unsupported levels;
- application close;
- restart controls.

If the project contains non-enemy development mechanisms that intentionally destroy or reset the Blaster, document whether they remain operative.

Do not suppress them unless they use the same unavoidable authoritative destruction seam and suppressing them is necessary for coherent invincibility.

The report must state the exact scope.

---

# Repeated hits and state integrity

Test repeated destroy-capable interactions.

After repeated enemy threats, the invincible Blaster must:

- remain alive;
- remain controllable;
- remain in the normal Playing state;
- retain the same life count;
- have no pending hidden death;
- have no queued re-entry;
- have no delayed surprise destruction caused by an earlier suppressed interaction;
- have no accumulated destruction timer;
- remain able to fire and use Super Zapper.

Do not allow invincibility to leave partial death state behind.

---

# Recording and playback compatibility

Investigate only enough to avoid corrupting accepted deterministic behavior.

Required default behavior:

- recordings made without `--invincible` remain unchanged;
- accepted playback without `--invincible` remains unchanged;
- existing recording/profile files are not regenerated;
- the Levels 1–16 campaign profile remains exact;
- the Level 17-origin recording remains exact.

For an invincible session:

- deterministic altered simulation is acceptable if the current architecture naturally supports it;
- do not silently make an ordinary playback invincible merely because the recording was originally captured during an invincible run;
- do not redesign the recording format unless absolutely required.

If preserving invincibility in a recording would require a recording-format change, defer that enhancement and state clearly:

`Invincible recording-mode persistence deferred`

Manual observation is the primary purpose.

Do not let recording-format scope block the diagnostic.

---

# Pulsar issue boundary

Neal intends to use `--invincible` to observe a current Pulsar behavior issue during Levels 25–32.

This task must not:

- investigate the Pulsar issue;
- diagnose it;
- modify Pulsar behavior;
- add Pulsar-specific invincibility behavior;
- add speculative Pulsar tests;
- create Pulsar instrumentation;
- classify the defect;
- alter Pulsar firing, movement, collision, pulse, or flip behavior.

The Pulsar issue remains deferred until after Level 32 unless Neal explicitly reopens it.

The diagnostic is only an observation aid.

---

# Development-only evidence classification

Document `--invincible` as:

`DEVELOPMENT-ONLY`

It is not arcade behavior.

It must not become evidence that the arcade Blaster survives enemy contact.

When Neal observes gameplay while using invincibility:

- enemy movement and presentation may still be useful observational evidence where invincibility does not affect those systems;
- avoided Blaster death is diagnostic-only;
- later simulation following a normally fatal hit may differ from the arcade because the arcade session would have entered death/re-entry.

Future behavior reports should distinguish those facts.

Do not place invincibility in the accepted arcade-behavior section as if it were authentic gameplay.

---

# Pre-edit analysis

Before production edits:

1. identify the CLI parser path;
2. identify runtime option propagation;
3. identify the authoritative Blaster-destruction seam or seams;
4. identify PlayerDying entry;
5. identify life decrement location;
6. identify re-entry scheduling;
7. identify which enemy interactions reach those seams;
8. identify recording/playback configuration implications;
9. identify the smallest implementation surface.

Record these findings in the report.

Do not begin with a broad search-and-replace for Blaster death.

---

# Required tests

## CLI parser

Test:

- `--invincible` parses true;
- omitted flag parses false;
- compatibility with representative supported `--start-level` values;
- compatibility with `--lives`;
- malformed near-match remains rejected according to existing conventions;
- unsupported direct-start level remains unsupported even with `--invincible`.

## Default-mode regression

Prove with the option omitted:

- a representative enemy interaction destroys the Blaster;
- PlayerDying occurs;
- life decrements normally;
- accepted re-entry behavior remains intact.

Do not change the default oracle.

## Invincible single-hit behavior

Using the same or equivalent production-integrated destroy-capable interaction:

- interaction occurs;
- Blaster is not destroyed;
- state remains Playing;
- no life decrement;
- no death/re-entry timer;
- controls remain available.

## Representative destruction paths

Exercise every authoritative destruction seam discovered during pre-edit analysis.

If multiple enemy types share one seam, do not duplicate tests unnecessarily.

If a path bypasses the common seam, add focused coverage for that path.

The tests should establish global behavior without enumerating every supported level.

## Repeated-hit behavior

Apply more than one destroy-capable interaction.

Prove:

- Blaster remains alive;
- lives remain unchanged;
- no delayed death;
- no hidden pending re-entry;
- controls remain functional.

## Enemy simulation preservation

Use a bounded production-integrated scenario showing that, with invincibility enabled, representative enemies continue to:

- move;
- fire where eligible;
- update state;
- remain normal wave obligations.

Do not use this test to define or correct Pulsar behavior.

## Player capabilities

Verify the invincible Blaster can still:

- move;
- fire;
- use Super Zapper through accepted mechanisms.

## Completion

Verify invincibility does not prevent normal wave completion when all obligations are legitimately resolved.

Do not auto-resolve enemies merely to make the test pass unless existing test fixtures already provide a legitimate controlled completion setup.

## Global level applicability

Test representative supported levels from different portions of the campaign, sufficient to prove the option is independent of level configuration.

At minimum include representative early, first-cycle-late, and second-cycle levels.

Do not add one test for every level merely for volume.

Do not add any level-specific invincibility configuration.

Future supported levels must inherit the option automatically through the shared destruction seam.

---

# Frozen accepted behavior

With `--invincible` absent, Levels 1–24 must remain exact.

At minimum validate:

- normal Blaster destruction;
- life decrement;
- PlayerDying/re-entry;
- enemy behavior;
- completion;
- scoring;
- Super Zapper;
- progression;
- deterministic campaign/profile;
- accepted recordings.

Do not update accepted expected values.

Any default-mode divergence is a regression.

---

# Validation sequence

Use the standard validation ladder.

Run:

1. parser/CLI tests;
2. default Blaster-death regression;
3. invincible single-hit tests;
4. representative destruction-path tests;
5. repeated-hit/state-integrity tests;
6. player control/fire/Super-Zapper tests;
7. enemy-simulation preservation tests;
8. completion tests;
9. global level-applicability tests;
10. focused Blaster/death/re-entry regression;
11. frozen Levels 1–24 accepted-contract coverage;
12. Levels 1–16 campaign profile;
13. Level 17-origin recording;
14. full solution suite with bounded hang timeout;
15. fresh non-incremental Release build;
16. `git diff --check`.

Require:

- no changed accepted recording/profile assets;
- no changed default-mode expected behavior;
- no unsupported-level enablement;
- no Pulsar production changes;
- no staged/committed/pushed files.

Canceled, timed-out, stalled, hung, or blocked commands are not passes.

---

# Manual handoff

Do not launch the game.

After automated validation, provide:

`dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10 --invincible`

Also provide a normal comparison command:

`dotnet run --project src\Tempest.Game -- --start-level 24 --lives 10`

Manual diagnostic acceptance focus:

- Blaster survives enemy interactions that would normally destroy it;
- lives do not decrease;
- no death animation or re-entry occurs;
- spinner movement remains normal;
- Fire remains normal;
- Super Zapper remains normal;
- enemies continue moving and firing;
- wave can still be completed normally;
- omitting `--invincible` restores normal Blaster destruction.

Do not ask Neal to accept or diagnose the deferred Pulsar issue during this feature test.

---

# Documentation

Update only appropriate development/CLI documentation.

Record:

- option name;
- global applicability to every supported current and future level;
- no expansion of supported-level boundaries;
- development-only classification;
- exact destruction behavior suppressed;
- recording/playback disposition;
- Pulsar issue remains deferred.

Do not alter accepted arcade behavior specifications to imply invincibility is authentic gameplay.

If `TEMPEST-BEHAVIOR-SPEC.md` distinguishes development-only behavior, record it only in that classification; otherwise keep it in development notes or CLI diagnostics documentation.

---

# No relationship to architecture experiment

This feature belongs to current production development.

Do not:

- start the post-Level-32 architecture experiment;
- modify its plan;
- depend on experimental branch concepts;
- use the diagnostic as evidence that the future redesign is viable;
- revive the rejected actor limits/speed/ammunition refactor.

Keep the concerns independent.

---

# Required AI artifacts

Use standard naming with slug:

`development-only-global-invincible-blaster-diagnostic`

Follow the standard implementation-report structure.

Additionally report:

- CLI parser change;
- runtime option propagation;
- destruction seam or seams;
- PlayerDying/life decrement/re-entry disposition;
- global level applicability;
- lack of level restrictions;
- disabled-mode equivalence;
- single-hit and repeated-hit results;
- enemy simulation preservation;
- player control/fire/Super-Zapper results;
- completion result;
- recording/playback disposition;
- unsupported-level behavior;
- development-only classification;
- confirmation that Pulsar behavior was untouched;
- manual commands.

Do not stage, commit, or push.

---

# Completion criteria

Complete only when:

- `--invincible` exists;
- it has no level-specific restrictions;
- every supported current and future level inherits it automatically;
- unsupported levels remain unsupported;
- default gameplay remains unchanged;
- enemy gameplay cannot destroy the Blaster while enabled;
- lives do not decrement from suppressed destruction;
- PlayerDying/death animation/re-entry are not entered from suppressed enemy hits;
- Blaster remains controllable;
- Fire and Super Zapper remain functional;
- enemies remain active;
- repeated threats do not accumulate hidden death state;
- wave completion remains normal;
- Pulsar behavior remains untouched;
- Levels 1–24 remain exact without the flag;
- campaign profile remains exact;
- accepted recordings remain exact without the flag;
- full suite passes;
- Release succeeds with zero errors;
- `git diff --check` passes;
- manual diagnostic acceptance remains pending;
- nothing is staged, committed, or pushed.

Then STOP.

TEMPEST-END-DEVELOPMENT-ONLY-GLOBAL-INVINCIBLE-BLASTER-DIAGNOSTIC-COMPLETE