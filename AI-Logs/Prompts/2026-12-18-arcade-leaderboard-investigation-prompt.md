# Tempest C#: Arcade Leaderboard Investigation and Implementation Design

## Task identity and scope

- Task type: Focused, read-only investigation.
- Milestone: Arcade leaderboard.
- Objective: establish original Atari Tempest leaderboard behavior and develop a
  maintainable implementation design for the existing C# game.

## Required evidence

Use evidence in this order:

1. Existing project-local Atari ROM/disassembly.
2. Current Tempest C# architecture and durable documentation.
3. Project-local arcade reference material relevant to the leaderboard.
4. Previously established arcade observations.
5. Mark Incitti's implementation only as secondary engineering reference.

Do not search the Internet for the disassembly, use MAME, launch the interactive
game, inspect unrelated visual assets, or run recorded playback.

## Investigation questions

Establish:

- Number of entries, ordering, ranking and equal-score behavior.
- Score and initials representation, including factory/default entries.
- The point at which the completed game is evaluated for qualification.
- Insertion and shifting behavior.
- Three-character initials selection, controls, timeout, incomplete entry and
  commit behavior.
- EAROM persistence, validation, and invalid-data behavior.
- Known leaderboard title, labels, rank/score/initials arrangement, highlighting,
  colors and transitions.
- Existing C# integration points for score, final death, Game Over, input,
  rendering/text, state transitions and storage.
- The interaction between qualification and the accepted existing unconditional
  C# Game Over celebration.

## Design requirements

Recommend the smallest maintainable implementation supporting:

1. Leaderboard data and ranking.
2. Qualification and initials entry.
3. Persistence.
4. Vector rendering.
5. Game Over integration.
6. Future attract-mode display without an active gameplay session.

Keep leaderboard rules, storage, interaction and presentation separate. Avoid
implementation or unrelated architectural redesign. Use ROM-BACKED,
ARCADE-OBSERVED, REFERENCE-DERIVED, PROJECT DECISION and UNRESOLVED evidence
classifications.

## Restrictions

Do not modify production C#, automated tests, gameplay timing, enemy behavior,
the Test Player, the accepted 20 Hz firing cadence, Game Over behavior,
persistence files, or existing Git state. Do not stage, commit or push. Preserve
all pre-existing worktree changes.

## Deliverable and validation

Create this prompt record and a concise date-prefixed investigation report under
AI-Logs. The report must contain the arcade specification, C# integration
points, bounded implementation design, Game Over compatibility decision,
material uncertainties and the recommended next milestone. Read-only inspection
is sufficient; no broad test suite or runtime validation is required. Do not
claim manual leaderboard acceptance.

TEMPEST-END-ARCADE-LEADERBOARD-INVESTIGATION
