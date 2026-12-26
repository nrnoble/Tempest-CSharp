# Tempest C# - Leaderboard Initials, Ranking, Capacity, and Date Enhancement

## Milestone preflight

- Task class: focused candidate implementation and correction.
- Current accepted production gameplay range: Levels 1-99; Level 99 terminal; Level 100+ unsupported.
- Scope: leaderboard model, initials entry, input behavior, qualification/ranking, persistence, and leaderboard rendering only.
- Manual boundary: do not launch the interactive game; provide a command and checklist after automated validation.
- Git boundary: do not stage, commit, or push; preserve all unrelated tracked and untracked work.
- AI-Log paths:
  - `AI-Logs/Prompts/2026-12-26-leaderboard-fifteen-dated-initials-prompt.md`
  - `AI-Logs/Reports/2026-12-26-leaderboard-fifteen-dated-initials-report.md`

## Objective

Implement these related leaderboard improvements as one focused milestone:

1. Start every new initials-entry session with three blank initials.
2. Ensure qualifying scores are inserted without overwriting existing records.
3. Expand leaderboard capacity from 8 to 15 and add persistent submission dates.

Build on the current active keyboard initials-entry candidate; do not revert to an older committed implementation.

## Blank initials

- A new session starts `_ _ _`.
- `N`, `Enter`, `R`, `Enter`, `N`, `Enter` completes `NRN`.
- Never initialize from an existing entry or a prior session.
- Keyboard input selects the current character without advancing.
- Spinner selection remains functional.
- Enter or Fire confirms the current selection.
- Enter without keyboard selection accepts the current spinner-selected character.
- Preserve release gating, mixed keyboard/spinner operation, Enter-to-exit suppression during entry, and normal Enter-to-exit elsewhere.
- Distinguish the unconfirmed current character from confirmed initials without introducing parallel storage.
- Provisional work must not permanently corrupt the current leaderboard if submission is interrupted.

## Ranking and capacity

- Determine descending insertion rank.
- Insert the new record, shift lower-ranked records, and remove only the record beyond capacity.
- Preserve existing initials, scores, and dates.
- Preserve the existing equal-score tie policy.
- Handle empty, partially populated, and full tables.
- Capacity is 15.
- A full table displaces only its lowest-ranked record for a qualifying score.
- A nonqualifying score leaves the table unchanged.
- Diagnose whether the reported replacement symptom is initials initialization, ranking, or both; do not assume both.

## Dates

- Assign a date only when initials entry completes and the score is submitted.
- Use the machine-local calendar date.
- Store and display uppercase `MMM-DD-YYYY`, for example `DEC-01-2026`.
- Preserve a record's original date when its rank changes.
- Existing records without a date remain without a date, display a blank date column, and must not receive an invented current date.
- Load legacy persisted records backward-compatibly without unnecessary migration machinery.
- Round-trip optional dates and missing dates.

## Presentation

- Use the existing Atari-inspired vector rendering architecture.
- Show 15 rank positions in the existing presentation area.
- Keep rank, initials, score, and date columns aligned, readable, and non-overlapping.
- Keep attract-mode and post-game leaderboard flow functional.
- Do not redesign global dimensions, projection, HUD, or unrelated presentation.

## Automated validation

Add focused regression coverage for:

- blank starts and no initials inheritance;
- keyboard selection without advancement;
- spinner, Fire, Enter, mixed input, release gating, and completion;
- Enter behavior inside and outside initials entry;
- top, middle, and final qualifying insertion;
- full-table displacement and unchanged nonqualifying scores;
- tie behavior;
- empty, partial, and exactly 15-entry tables;
- persistence of 15 records;
- deterministic new-date assignment and required formatting;
- date preservation and legacy missing-date loading/display/round trip.

Run focused bounded tests and a fresh Release build. Do not launch the interactive game or run broad suites absent a concrete failure.

## Manual acceptance handoff

Provide the normal launch command and a concise checklist for:

1. blank initials;
2. keyboard `N R N`;
3. spinner and Fire;
4. mixed keyboard/spinner input;
5. ranking and displacement;
6. fifteen visible positions;
7. new date display;
8. blank dates for historical records;
9. restart persistence;
10. normal Enter-to-exit outside initials entry.

Manual acceptance remains pending.

## Documentation and repository disposition

- Save the paired implementation report with root-cause classification, changed files, compatibility decisions, validation, limitations, manual status, and repository disposition.
- Do not update durable accepted-behavior documentation before manual acceptance.
- Do not stage, commit, or push.

TEMPEST-END-LEADERBOARD-FIFTEEN-DATED-INITIALS
