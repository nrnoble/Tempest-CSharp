# Tempest C#: Atari Starting-Level Selection and Completion Bonus ROM Investigation

**Task type:** Focused, read-only ROM investigation and implementation planning.

## Objective

Determine how the original Atari Tempest implements:

- the starting-level selection screen;
- selectable starting levels and completion bonuses;
- spinner navigation and the five-choice window;
- the ten-second countdown;
- Fire and timeout confirmation;
- transition into gameplay;
- selected-level bonus award and duplicate prevention;
- failure, lives, Game Over, and continued progression.

Produce one practical implementation plan for the existing C# game. Do not
implement the feature, modify production code or tests, launch MAME, launch the
interactive game, run gameplay validation, commit, or push.

## Authority and constraints

Use `Reference/arcade/Tempest Rom Source code.md` as the primary authority.
Use current C# source and accepted project documentation only to identify the
smallest integration path. Do not search for another disassembly or inspect
unrelated images, screenshots, video, protected user material, or private
scratchpads.

Neal explicitly confirmed:

- a starting-level bonus is added to the existing score only after successful
  completion of the selected level;
- the bonus is awarded once;
- ordinary deaths do not themselves constitute failure;
- failure to complete the selected level awards no bonus;
- the countdown is ten seconds, does not reset on spinner movement, and begins
  play at the highlighted choice on expiration;
- all predefined choices must remain available in the intended C# Free Play
  behavior;
- no progression-based unlock is to be implemented.

## Investigation requirements

Establish:

1. the complete ROM starting-level and completion-bonus table;
2. difficulty, rating, high-score, prior-progress, and coinage availability
   rules;
3. text, five-choice layout, tube illustrations, colors, outline, and scroll
   behavior;
4. initial selection, spinner direction, per-choice movement, boundaries, and
   wrap/scroll policy;
5. countdown initialization, cadence, displayed sequence, Fire edge behavior,
   timeout behavior, and timer independence from spinner movement;
6. selected-level storage, transition into gameplay, successful-completion
   detection, score addition, duplicate prevention, life/Game Over behavior,
   and extra-life interaction;
7. the smallest future C# integration through `AttractFlowCoordinator`, input,
   vector rendering, level initialization, scoring, completion, Game Over, and
   `--level N`;
8. focused future tests without implementing or executing them.

Preserve direct `--level N`, headless, recording, playback, diagnostic, and
Test Player workflows. Explicit direct-level startup must bypass the future
selection screen. The accepted attract flow must remain unchanged until the
Start transition.

## Deliverable

Create a date-prefixed investigation report under `AI-Logs/Reports` containing:

- the complete starting-level table and bonuses with ROM references;
- verified selection-screen behavior and material interpretations;
- countdown and input behavior;
- bonus lifecycle and failure behavior;
- one bounded C# implementation plan;
- focused automated validation and manual-acceptance requirements;
- only material uncertainties.

Preserve the starting worktree and index. Do not commit or push.

TEMPEST-END-ATARI-STARTING-LEVEL-SELECTION-ROM-INVESTIGATION
