READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

## Fail-closed task-integrity check

Before using tools, reading project files, running commands, changing files, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete standalone token beginning with `TEMPEST-END-` appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens.
4. VS Code or agent-generated reminders, tagged-file information, attachment metadata, open-editor context, and other automatically appended context may appear after the token. That does not invalidate the token.
5. This check exists to detect an incomplete or truncated user task, not appended agent context.
6. If exactly one valid token cannot be established, STOP before any project or repository action and explain why.

## Important VS Code context rule

Ignore open files, open editor tabs, automatically attached editor context, selections, and other material VS Code may present merely because it is currently open.

Do not treat an open file as part of this task unless this prompt explicitly identifies it as relevant or repository investigation independently establishes that it must be inspected.

Do not read, analyze, modify, or incorporate unrelated open files.

## Project

`C:\Users\nrnob\source\repos\Tempest`

## Task class

**BOUNDED GAMEPLAY-FILE PLAYBACK CLI INTEGRATION CORRECTION**

Correct the missing `--enemy-firing-hz` integration for gameplay-file playback so Neal can visibly replay the 20 Hz and 27.34375 Hz matched firing-pilot recordings using the intended firing cadence.

This is a narrow command-line/parser integration correction.

Do not change:

- enemy firing behavior;
- `EnemyFiringGovernor`;
- `EnemyFiringOpportunityScheduler`;
- firing probabilities;
- firing delays or holdoffs;
- default 27.34375 Hz cadence;
- Test Player behavior;
- gameplay recordings;
- RNG behavior;
- gameplay simulation;
- production level configuration;
- player lives;
- recording contents.

Do not stage, commit, or push.

## User-observed failure

Neal ran:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-27.34375hz-original-pilot-test-player.json --enemy-firing-hz 27.34375`

The program returned:

`Unknown gameplay file option or argument '--enemy-firing-hz'.`

No gameplay window was launched.

This is the concrete runtime failure to correct.

## Current-source evidence

Current source already supports:

`--enemy-firing-hz <positive finite value>`

as the development option controlling the shared Flipper/Tanker/Spiker firing-opportunity cadence.

`Program.cs` separately calls:

`DebugController.TryParseEnemyFiringOpportunityHz(...)`

and uses the parsed value when constructing/restoring `GameplayStartupConfiguration`.

During file playback, current `Program.cs` applies the parsed cadence to the recording startup configuration through the playback startup path.

Therefore, do not implement another enemy-firing parser or another cadence configuration mechanism.

The suspected missing integration point is that:

`DebugController.TryParseGameplayFileCommand(...)`

processes the complete command-line argument collection and currently rejects `--enemy-firing-hz` as an unknown gameplay-file option before the dedicated enemy-firing parser can be used successfully.

Investigate and prove that exact path before modifying anything.

## Required prompt/report paths

Save this complete prompt as:

`AI-Logs/Prompts/2026-12-16-gameplay-playback-enemy-firing-hz-cli-integration-correction-prompt.md`

Create a report at:

`AI-Logs/Reports/2026-12-16-gameplay-playback-enemy-firing-hz-cli-integration-correction-report.md`

This is substantial enough to preserve the prompt and report under the project's established AI-Logs policy.

## Starting investigation

Inspect at minimum:

- `.github/copilot-instructions.md`
- `src/Tempest.Game/Program.cs`
- `src/Tempest.Game/Debug/DebugController.cs`
- gameplay-file command parsing types;
- gameplay recording startup configuration;
- gameplay playback startup restoration;
- existing `--enemy-firing-hz` parsing/tests;
- existing gameplay-file parser tests;
- existing recording/playback tests;
- the two generated firing-pilot playback files only as required for validation;
- `AI-Logs/Reports/2026-12-16-firing-pilot-run-outcome-lives-playback-diagnostic-report.md`

Do not inspect screenshots, videos, contact sheets, or unrelated recordings.

## Root-cause requirement

Before editing, establish precisely:

1. Why `TryParseGameplayFileCommand` sees `--enemy-firing-hz`.
2. Why it classifies it as an unknown gameplay-file option.
3. Whether global gameplay options accompanying:
- `--playback-file`
- `--record-gameplay`
are expected to be accepted or ignored by that parser.
4. Whether other established global options already use an allow-list/pass-through mechanism.
5. What the narrowest maintainable integration correction is.
6. Whether the 27.34375 Hz recording's playback metadata already contains or omits the cadence.
7. Whether the 20 Hz recording explicitly stores 20 Hz in its startup configuration.
8. Which source of cadence should control when both:
- recording metadata;
- explicit CLI `--enemy-firing-hz`
are present.

Do not guess about precedence. Derive existing intended semantics from current source, tests, and recording architecture.

## Intended user-visible behavior

After correction, this command must be accepted:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-27.34375hz-original-pilot-test-player.json --enemy-firing-hz 27.34375`

This command must also be accepted:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-20hz-original-pilot-test-player.json --enemy-firing-hz 20`

The explicit option must reach the existing validated enemy-firing parser.

Do not merely suppress the unknown-option error while dropping the value.

The resulting playback game must actually use the requested cadence.

## Important playback precedence requirement

Investigate the existing design before choosing precedence.

The required practical outcome for these firing-pilot recordings is:

- the 20 Hz recording visibly replays with 20 Hz;
- the 27.34375 Hz recording visibly replays with 27.34375 Hz.

If current recording metadata already preserves the correct cadence, an identical explicit CLI cadence must be harmless.

If an explicitly supplied CLI cadence is currently designed to override recording metadata, preserve that behavior and test it.

If current design intends recording metadata to control playback and CLI to be rejected on conflict, preserve that model but provide a clear validation/error path.

Do not introduce silent conflicting configuration.

The report must state the proven precedence semantics plainly.

## Scope of parser correction

Prefer the smallest change consistent with existing architecture.

Potentially appropriate approaches include:

- teaching `TryParseGameplayFileCommand` that `--enemy-firing-hz` and its following value belong to another already-established global parser and should be passed through;
- extending an existing shared allow-list/pass-through mechanism if one already exists.

Do **not**:

- duplicate `TryParseEnemyFiringOpportunityHz`;
- parse the numeric value twice into separate behavioral state;
- hard-code 20 or 27.34375 into playback;
- alter recording JSON to work around the parser;
- silently accept arbitrary unknown options;
- weaken invalid-option detection;
- make gameplay-file parsing ignore malformed `--enemy-firing-hz`.

The dedicated enemy-firing parser remains responsible for validating:

- missing value;
- duplicate option;
- zero;
- negative;
- nonnumeric;
- NaN;
- infinity;
- other currently rejected values.

## Interaction with the 27.34375 Hz default

The 27.34375 Hz recording can currently be attempted without the explicit option because 27.34375 Hz is the existing default.

That is not sufficient to close this defect.

The explicitly supplied command must work because:

- the 20 Hz recording needs a non-default cadence unless its recording metadata alone reliably restores it;
- explicit playback configuration should not fail merely because the same supported global option accompanies `--playback-file`;
- Neal must have a reliable, documented command for comparing both recordings.

Do not characterize removing `--enemy-firing-hz` as the permanent fix.

## Required focused tests

Add regression tests for the actual parser/integration path.

At minimum:

### 1. Playback + explicit 20 Hz

Arguments equivalent to:

`--playback-file <valid-file> --enemy-firing-hz 20`

must:

- parse successfully;
- retain playback mode/path;
- allow the enemy-firing parser to return 20;
- cause playback startup configuration to use 20 through the established path.

### 2. Playback + explicit 27.34375 Hz

Arguments equivalent to:

`--playback-file <valid-file> --enemy-firing-hz 27.34375`

must parse and use 27.34375.

### 3. Argument order

If current CLI architecture permits global options on either side of `--playback-file`, test both reasonable orders:

`--playback-file <file> --enemy-firing-hz 20`

and:

`--enemy-firing-hz 20 --playback-file <file>`

Do not introduce an arbitrary ordering restriction unless existing CLI architecture already requires one.

### 4. Invalid cadence

With `--playback-file`, verify existing validation remains intact for:

- missing cadence value;
- zero;
- negative;
- invalid text;
- duplicate `--enemy-firing-hz`.

Reuse existing parameterized validation where practical.

### 5. Unknown option remains rejected

A genuinely unsupported option accompanying `--playback-file` must still produce the existing unknown-option failure.

Do not weaken the fail-closed parser.

### 6. Recording mode

Determine whether `--record-gameplay` should also compose with `--enemy-firing-hz`.

Current source already uses the parsed enemy-firing cadence when constructing recording startup configuration.

If recording mode is intended to support this combination, add the corresponding parser regression test.

Do not expand scope beyond this closely related symmetry.

### 7. Metadata/startup integration

Verify that the accepted firing value reaches the `GameplayStartupConfiguration` used by the actual playback session.

A parser-only unit test is insufficient.

## Required runtime validation

Do not stop after unit tests.

Validate the actual command-line route that Neal just used.

### 27.34375 Hz command

Run a bounded startup validation equivalent to:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-27.34375hz-original-pilot-test-player.json --enemy-firing-hz 27.34375`

The validation must prove that:

- the previous `Unknown gameplay file option or argument '--enemy-firing-hz'.` error is gone;
- the playback file loads;
- startup configuration uses 27.34375 Hz;
- playback begins.

Do not leave an interactive process running indefinitely.

Use an established bounded validation path or terminate after a deliberately bounded startup/automated checkpoint.

### 20 Hz command

Validate equivalently:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-20hz-original-pilot-test-player.json --enemy-firing-hz 20`

Prove that:

- the parser accepts the option;
- the playback loads;
- startup configuration actually uses 20 Hz;
- the recording does not immediately desynchronize because the cadence was dropped or replaced.

Do not launch the interactive game for Neal's manual acceptance.

## Existing deterministic replay validation

After fixing the CLI integration, rerun the bounded automated replay validation for both recordings.

Expected existing checkpoints remain:

### 20 Hz

- recording duration: 12,000 ticks;
- final displayed level: 10;
- remaining lives: 1;
- original bounded outcome equivalent: Timeout;
- two deaths.

### 27.34375 Hz

- recording duration: 5,795 ticks;
- final displayed level: 8;
- remaining lives: 0;
- GameOver;
- three deaths.

If these no longer reproduce after the parser correction, STOP and investigate the divergence. Do not modify gameplay to force the expected result.

## Diagnostic-report correction

Update the current diagnostic record through a new correction report or clearly documented addendum.

Do not silently rewrite history.

Record that the previous manual playback instructions were incorrect because `TryParseGameplayFileCommand` rejected `--enemy-firing-hz`.

The report must distinguish:

- automated headless playback validation was successful;
- the manual interactive CLI path had not actually been validated;
- Neal's manual command exposed the missing integration;
- the new regression test now covers the real user-visible invocation.

This distinction is important because automated headless playback success must never again be treated as proof that the visible CLI path works.

## Validation

Run bounded validation with explicit timeouts.

At minimum:

1. new gameplay-file parser regression tests;
2. existing `DebugController` CLI tests;
3. existing `EnemyFiringGovernor` option parsing tests;
4. gameplay recording/playback tests;
5. the two matched firing-pilot deterministic replay tests;
6. bounded actual CLI startup-path validation;
7. Release build;
8. `git diff --check`.

Run the full solution suite only if current project instructions require it or the correction unexpectedly affects broader production behavior.

If not run, state that explicitly.

No canceled, stalled, hung, terminated, timed-out, blocked, or incomplete command is a pass.

## Manual handoff

Do not launch the interactive game.

At completion provide Neal with the exact verified commands for both recordings.

The expected commands should remain, if verified:

20 Hz:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-20hz-original-pilot-test-player.json --enemy-firing-hz 20`

27.34375 Hz:

`dotnet run --project src/Tempest.Game/Tempest.Game.csproj -- --playback-file UserData/GameplayRecordings/level7-seed267413092-27.34375hz-original-pilot-test-player.json --enemy-firing-hz 27.34375`

If the proven architecture requires different commands, provide those instead and explain why.

Do not tell Neal to use an unvalidated command.

## Repository safety

Inspect current Git state before work.

Preserve unrelated tracked and untracked material.

Do not overwrite either gameplay recording.

Do not modify accepted recording frames or metadata merely to solve the parser defect.

Do not inspect unrelated recordings or visual assets.

Do not launch the interactive game.

Do not use destructive reset, checkout, clean, broad restore, silent stash, or force operations.

Do not stage, commit, or push.

## Stop conditions

Stop and report **PARTIAL** or **BLOCKED** if:

- accepting `--enemy-firing-hz` requires changing firing behavior;
- the playback architecture cannot safely compose the existing global option;
- cadence precedence between CLI and recording cannot be established;
- fixing the parser causes playback desynchronization;
- either recording must be modified to make playback work;
- actual startup-path validation cannot be bounded safely;
- Windows security blocks required commands or artifacts;
- any required command stalls or exceeds its declared bound;
- current worktree provenance makes a safe narrow correction impossible.

## Final response

Give Neal a concise factual summary containing:

- confirmed root cause;
- exact parser/source correction;
- cadence precedence semantics;
- tests added;
- actual visible CLI startup-path validation result;
- deterministic replay results for both recordings;
- exact verified commands for manual playback;
- confirmation that firing behavior, default cadence, Test Player behavior, recordings, and production gameplay were unchanged;
- report path;
- confirmation that nothing was staged, committed, or pushed.

TEMPEST-END-GAMEPLAY-PLAYBACK-ENEMY-FIRING-HZ-CLI-INTEGRATION