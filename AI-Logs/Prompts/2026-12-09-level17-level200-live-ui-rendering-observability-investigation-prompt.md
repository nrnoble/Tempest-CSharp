# Level 17 vs. Level 200 Live-UI Rendering Observability Investigation

## FAIL-CLOSED PRECHECK

Read this entire substantive task before taking any project or repository action.

Verify exactly one valid standalone completion token beginning with `TEMPEST-END-` appears on a line by itself and satisfies the current local `.github/copilot-instructions.md`.

If the token check fails, STOP before any project or repository action.

Read and follow the current local project instructions.

This task explicitly authorizes a tightly bounded launch of the actual interactive Tempest window for rendering investigation.

That authorization applies only under the limits below.

# Task class

**READ-ONLY / DIAGNOSTIC-FIRST LIVE-UI RENDERING INVESTIGATION.**

The purpose is to determine what the actual visible game window renders for:

- known-good production Level 17;
- development-only Level 200.

Do not attempt another Pulsar rendering correction in this task.

Do not change gameplay behavior.

Do not change Pulsar colors, rail logic, rim suppression, timing, deformation, movement, collision, audio, or recording format.

A small DEVELOPMENT-ONLY diagnostic seam may be added only if required to capture the real rendered output deterministically. Any such change must be clearly separated from a gameplay/rendering correction.

Do not stage, commit, or push.

# Why this investigation is required

Repeated Level 200 corrections and increasingly detailed automated tests have claimed that:

- unsafe lane boundaries resolve or submit as white;
- the affected near/top rim connector is suppressed;
- Level 200 uses the same Pulsar rendering path as Level 17.

Nevertheless, Neal's repeated manual testing shows:

- no white lane boundaries;
- no white/green flicker;
- no missing near/top rim connector;
- no visible unsafe-lane presentation change.

Production Level 17 still visibly works:

- pulse-colored lane boundaries appear;
- the affected near/top rim connector disappears during the destructive pulse.

The current automated seams have repeatedly failed to predict the actual visible output.

Stop guessing from internal state alone.

This investigation must determine whether VSC can inspect the real UI/framebuffer and compare what is actually rendered.

# Local source authority

Use the current local repository and worktree.

Do not rely on GitHub as the source for current Level 200 code because the active Level 200 work is uncommitted and may be ahead of the remote repository.

Preserve all unrelated local changes.

Do not reset, clean, stash, or overwrite the worktree.

# Explicitly authorized reference assets

For this task, VSC may inspect only:

1. the supplied MAME reference frame:

`TEMP\Screenshots\Level-17-MAME\Level-17 Full Pulse Cycle\lvl17-frame_1409.png`

2. screenshots created by this investigation from:
   - production Level 17;
   - development-only Level 200.

Do not enumerate, open, inspect, or analyze unrelated screenshots, videos, AVI files, contact sheets, recordings, or unknown visual assets.

The supplied MAME frame establishes the visible target:

- a destructive settled Pulsar is white and at full deformation peak;
- the two longitudinal boundaries of the unsafe lane use the pulse presentation color;
- in the supplied frame those boundaries are white;
- the lane's near/top outer-rim connector is absent;
- unrelated lanes retain ordinary rendering.

# Current manual state

Neal has confirmed:

- Level 17 still visibly renders pulse-colored lane boundaries;
- Level 17 still suppresses the affected near/top rim connector;
- Level 200 visibly does neither;
- Level 200 otherwise appears to have improved Pulsar timing, deformation, glyph color, audio, recording, and playback;
- the current solid-white Level 200 experiment remains diagnostic;
- white/green alternation remains deferred.

# Investigation goals

Determine:

1. whether VSC can launch the real game window for a bounded duration;
2. whether VSC can capture the actual rendered game framebuffer or window contents;
3. whether VSC can run deterministic visible playback and capture selected pulse boundaries;
4. whether VSC can attach an ordinary debugger or collect bounded runtime state while the UI is active;
5. whether VSC can compare actual Level 17 and Level 200 screenshots;
6. what exact additional tool, permission, or diagnostic seam is required if any capability is unavailable;
7. the first actual runtime/rendering divergence visible between Level 17 and Level 200.

Do not proceed to a rendering correction until the actual output has been observed or a precise observability blocker has been established.

# Phase 1: capability audit before launching anything

Inspect the local development environment and report whether each capability exists.

## Required capability checklist

Determine whether VSC can:

- launch `dotnet run` with an interactive Raylib window;
- keep the process bounded by time, updates, or an explicit auto-exit condition;
- terminate the process reliably if it fails to exit;
- capture a screenshot through Tempest's existing screenshot mechanism;
- capture a screenshot directly through Raylib if Tempest's existing mechanism is unsuitable;
- capture the actual window or framebuffer through an existing OS/development tool;
- run visible recorded playback;
- pause or advance visible playback deterministically;
- invoke or automate a screenshot at a known playback boundary;
- attach the available .NET debugger to the launched process;
- set breakpoints or collect bounded trace state at a pulse boundary;
- inspect the resulting PNG with available local image tools.

Check actual installed tools rather than assuming capabilities.

Relevant possibilities may include:

- the project's existing F9/F10 live pause/screenshot feature;
- visible recorded playback and its screenshot feature;
- existing Raylib `TakeScreenshot`;
- VS Code's current .NET debugger;
- PowerShell process control;
- existing Windows screenshot or UI automation utilities;
- ffmpeg, ImageMagick, Python/Pillow, or other already installed image inspection tools;
- a DEVELOPMENT-ONLY automatic screenshot seam added to Tempest.

Do not install software during this phase.

Do not weaken Windows security.

Do not disable Application Control or Smart App Control.

# Missing-tool policy

If a necessary capability is missing:

1. identify the exact missing capability;
2. identify the exact tool or package that would provide it;
3. explain why the existing tools are insufficient;
4. provide the exact safe installation source and command for Neal;
5. state whether installation requires administrator privileges;
6. STOP before installation unless current project instructions already authorize it.

Do not install miscellaneous tools speculatively.

Do not ask Neal to install anything unless a demonstrated capability gap requires it.

Do not claim VSC cannot observe the UI until all existing safe options have been checked.

# Bounded interactive-process policy

This task explicitly authorizes short UI launches.

Every launch must have:

- an explicit maximum wall-clock duration;
- an explicit maximum simulation/update or playback boundary where practical;
- an explicit exit strategy;
- a process ID recorded;
- a forced-termination fallback;
- confirmation that no orphan Tempest process remains.

Recommended maximum:

- no individual launch longer than 60 seconds;
- no more than the minimum launches needed for Level 17 and Level 200 comparison.

If the process hangs, fails to create a window, or makes no meaningful progress:

- stop it;
- record the exact command and observed state;
- do not retry the same route repeatedly;
- try at most one materially different safe route.

Canceled, timed-out, or force-terminated runs must not be reported as passed.

# Preferred observation strategy

Prefer deterministic visible playback over uncontrolled manual gameplay.

The ideal investigation workflow is:

1. obtain a short known-good Level 17 visible scenario containing a settled Pulsar pulse;
2. obtain a short Level 200 visible scenario containing the equivalent pulse;
3. pause or capture both at known destructive-pulse boundaries;
4. save screenshots of the actual rendered framebuffer;
5. compare the visible lane rails and near/top rim connector;
6. correlate those screenshots with bounded runtime state.

Do not require Neal to interact while the investigation runs.

If an existing suitable Level 17 recording is unavailable, create the smallest DEVELOPMENT-ONLY deterministic visible scenario or capture seam needed to reach a settled Level 17 pulse automatically.

Do not alter Level 17 gameplay or rendering.

# Existing screenshot mechanisms

Before introducing anything new, inspect and evaluate the existing project screenshot paths.

Determine whether the current application can:

- capture a live Level 17 frame;
- capture a live Level 200 frame;
- capture a paused visible-playback frame;
- include the actual tube, actors, rails, rim, and presentation visible in the window;
- save to an ignored local path;
- capture after all rendering passes have executed.

Confirm whether the screenshot represents:

- the application framebuffer;
- the entire desktop;
- the game window only;
- a state before or after final presentation passes.

Do not assume the capture timing.

# If a small diagnostic seam is needed

If existing controls cannot produce deterministic screenshots without Neal's input, a minimal DEVELOPMENT-ONLY automatic-capture seam is authorized.

The seam may:

- launch a specified level or playback;
- run to a specified simulation tick or playback boundary;
- capture the actual final rendered framebuffer after all drawing passes;
- optionally capture a short bounded range around the pulse;
- write PNG files to an ignored diagnostic directory;
- exit automatically.

Preferred CLI shape, subject to current conventions:

`--capture-frame-at-tick <N>`

or:

`--capture-playback-boundary <N>`

or an equally narrow explicit diagnostic.

Any added seam must:

- be DEVELOPMENT-ONLY;
- require an explicit capture option;
- never affect ordinary gameplay;
- never affect recording content;
- never change simulation behavior;
- use the normal renderer and real Raylib draw path;
- capture after the complete frame has been rendered;
- save only to an ignored path;
- exit after capture;
- have bounded failure behavior.

Do not build an alternate renderer.

Do not synthesize the screenshot from headless primitives.

The whole purpose is to capture what the real visible renderer produces.

# Required Level 17 capture

Capture at least:

## Level 17 safe state

A frame where a settled Pulsar lane is not destructively pulsing.

Record:

- simulation tick or playback boundary;
- global pulse state;
- Pulsar edge;
- Pulsar height;
- Pulsar movement state;
- relevant lane eligibility;
- screenshot path.

## Level 17 destructive state

A frame where the same or equivalent settled Pulsar lane is destructively pulsing.

Record:

- simulation tick or playback boundary;
- global pulse state;
- Pulsar edge;
- Pulsar height;
- Pulsar movement state;
- selected lane boundaries;
- rim connector decision;
- screenshot path.

The destructive screenshot must visibly establish the known-good current behavior:

- pulse-colored longitudinal boundaries;
- missing near/top rim connector.

If VSC cannot capture that known-good behavior, the observation method is not yet validated.

Do not use the Level 200 comparison until the method successfully captures the known-good Level 17 behavior.

# Required Level 200 capture

Using the same observation method and equivalent presentation conditions, capture:

## Level 200 safe state

Record the same bounded state fields and screenshot.

## Level 200 destructive state

Record the same bounded state fields and screenshot.

The Level 200 destructive screenshot must show what is actually rendered, even if it is wrong.

Do not reinterpret internal state as visual success.

# Required visual comparison

Inspect the actual capture PNGs.

For each screenshot, identify objectively:

- the affected Pulsar lane;
- the two longitudinal boundaries;
- their visible colors;
- the near/top rim connector;
- whether that connector is present or absent;
- Pulsar glyph color;
- Pulsar deformation state;
- unrelated lane rendering.

Create a concise comparison:

- MAME reference;
- current production Level 17;
- current Level 200.

Do not claim pixel-perfect equivalence.

Do not fit new RGB values.

The question is whether the expected physical lines are visibly present, recolored, or omitted.

# Pixel-level verification where useful

If visual inspection alone is ambiguous, use a local image tool to sample or compare pixels along known projected line paths.

Permitted uses:

- confirm whether a visible line is red, white, green, yellow, or absent;
- compare Level 17 and Level 200 at equivalent projected rail locations;
- check whether the near/top rim connector contains non-background pixels;
- produce bounded per-line evidence.

Do not perform broad image analysis of unrelated areas.

Do not infer gameplay semantics from pixel color alone.

Correlate pixel evidence with known geometry and runtime state.

# Required runtime correlation

For each captured destructive frame, record the actual values consumed by the renderer.

At minimum:

- displayed level;
- effective presentation level;
- development-only flag;
- game state;
- `Pulsing`;
- pulse/cycle phase;
- Level 200 hazard index where applicable;
- Pulsar identity;
- Pulsar edge;
- Pulsar height;
- Pulsar state;
- settled/mid-flip classification;
- result of `IsLanePulsing`;
- selected boundary indices;
- rim connector visibility decision;
- lane color selected;
- draw method/path reached.

Use bounded one-frame or one-pulse tracing.

Do not log every game frame indefinitely.

# Debugger option

If the existing VS Code/.NET debugger can attach safely:

- use breakpoints or tracepoints only at the relevant rendering decision;
- limit hits;
- capture the values needed above;
- resume or exit cleanly.

Do not allow the process to remain paused indefinitely.

If debugger attachment is unavailable or unreliable, use bounded diagnostic logging instead.

Do not claim debugger evidence unless attachment and breakpoint hits actually occurred.

# Comparison against previous reports

Explicitly audit why previous reports repeatedly concluded that Level 200 rails were white and the rim was suppressed while the actual window showed neither.

Classify the failure as one or more of:

- internal state seam did not represent the visible renderer;
- tested method was not called by the actual UI run;
- UI run used stale binaries;
- multiple project copies or working directories were involved;
- `dotnet run` launched a different build/configuration;
- incremental build failed to incorporate changes;
- screenshot/manual test launched from another repository;
- Level 200 runtime did not reach the eligibility assumed by tests;
- a later native/game draw pass changed the framebuffer;
- capture occurred before final rendering;
- another evidence-supported cause.

Do not select a cause without direct evidence.

# Repository/build identity verification

Because repeated code changes produced no visible effect, verify that the manually launched application corresponds to the current working source.

Record:

- repository root;
- project path;
- current branch;
- current HEAD;
- dirty worktree summary;
- build configuration;
- output binary path;
- binary timestamp and hash where practical;
- process executable path;
- process start command;
- working directory;
- whether `dotnet run` rebuilt before launch;
- whether any other Tempest repository copy or binary is running.

Consider adding a temporary DEVELOPMENT-ONLY build-identification string to console output or window title only if necessary to prove the correct binary is running.

Do not leave a permanent user-visible build marker unless justified.

This identity check is mandatory before concluding that current source changes are ineffective.

# Stale-build and duplicate-repository check

Search only relevant local paths needed to determine whether there are multiple active Tempest project copies or executable outputs.

Known locations may include:

- the current repository;
- the current `bin` output;
- the previously recorded OneDrive/repository locations relevant to this project.

Do not broadly scan unrelated user directories.

Report any duplicate repository or binary that could plausibly explain why manual runs do not reflect current changes.

Do not delete anything.

# No rendering correction in this task

This is an investigation.

Do not change:

- Level 17 rendering;
- Level 200 rendering;
- white/green alternation;
- solid-white diagnostic;
- rim suppression logic;
- deformation;
- timing;
- audio;
- collision;
- movement;
- recording schema.

Only minimal observability instrumentation is permitted.

At the end, report the exact next correction supported by actual captured evidence.

Do not implement that correction unless a trivial observability bug must be fixed to complete the investigation.

# Required artifacts

Store generated diagnostic artifacts only under an ignored directory such as:

`TEMP\Diagnostics\Level200LiveRendering\`

Suggested contents:

- Level 17 safe screenshot;
- Level 17 destructive screenshot;
- Level 200 safe screenshot;
- Level 200 destructive screenshot;
- bounded runtime-state log;
- image comparison notes;
- optional small pixel-analysis output;
- process/build identity record.

Do not stage these artifacts.

Do not overwrite Neal's existing screenshots or recordings.

# Required investigation report

Save this task as:

`AI-Logs/Prompts/2026-12-09-level17-level200-live-ui-rendering-observability-investigation-prompt.md`

Create:

`AI-Logs/Reports/2026-12-09-level17-level200-live-ui-rendering-observability-investigation-report.md`

The report must include:

1. starting Git/worktree state;
2. capability audit;
3. tools already available;
4. tools attempted;
5. whether the real UI was launched;
6. exact bounded launch commands;
7. process IDs and exit outcomes;
8. whether screenshots were captured;
9. paths and hashes of captured screenshots;
10. whether actual screenshots include the complete final render;
11. build/binary/process identity;
12. Level 17 safe/destructive runtime state;
13. Level 200 safe/destructive runtime state;
14. objective screenshot observations;
15. MAME vs. Level 17 vs. Level 200 comparison;
16. pixel-level findings if used;
17. first actual divergence;
18. why prior automated evidence was misleading;
19. exact missing capability if the investigation could not complete;
20. exact optional tool Neal would need to install, if any;
21. next evidence-supported correction;
22. source/instrumentation files changed;
23. generated diagnostic artifacts;
24. confirmation artifacts remain ignored/unstaged;
25. no gameplay/rendering correction performed;
26. final Git/worktree state;
27. no staging, commit, or push.

# Validation requirements

At minimum:

- verify the current source builds;
- verify the launched process uses the expected binary;
- verify all UI launches are bounded;
- verify no orphan process remains;
- verify captured PNG files exist and are non-empty;
- inspect every capture created for this task;
- verify the observation method captures the known-good Level 17 behavior;
- only then evaluate Level 200;
- run focused tests only if observability instrumentation changes source;
- run a fresh non-incremental Release build after instrumentation;
- run `git diff --check`.

A build/test pass alone is not completion.

An internal primitive assertion alone is not completion.

A claimed screenshot without a validated PNG is not completion.

# Stop conditions

Stop successfully only when one of these outcomes is reached.

## Outcome A: complete live-UI evidence

- the actual Tempest UI was launched under bounds;
- the expected binary identity was verified;
- known-good Level 17 safe/destructive screenshots were captured;
- Level 200 safe/destructive screenshots were captured;
- screenshots were inspected;
- runtime state was correlated;
- the first actual visible divergence was identified;
- an evidence-supported next correction was reported.

## Outcome B: precise observability blocker

- every existing safe capture/debug route was checked;
- no route could capture or inspect the real UI;
- the exact blocker was identified;
- the exact additional tool or permission required was identified;
- a safe installation/handoff was provided;
- no unsupported rendering conclusion was made.

Do not report success merely because another headless abstraction says the frame is correct.

Do not make another speculative rendering fix.

Do not install software without explicit authorization.

Do not weaken Windows security.

Do not commit or push.

TEMPEST-END-LEVEL17-LEVEL200-LIVE-UI-RENDERING-OBSERVABILITY-INVESTIGATION-COMPLETE