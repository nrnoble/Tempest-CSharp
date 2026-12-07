# Tempest Levels 44-48 Bounded Production Implementation

Date: 2026-12-06

## Task

Implement Levels 44, 45, 46, 47, and 48 together as one bounded production milestone.
Use the completed ROM/configuration investigation authority and Neal's settled implementation
decisions. Preserve the accepted Levels 1-43 production baseline and implement no Level 49.

## Authority

- `AI-Logs/Reports/2026-12-06-level44-48-rom-configuration-investigation-report.md`
- `AI-Logs/Prompts/2026-12-06-level44-48-rom-configuration-investigation-prompt.md`
- Current accepted Levels 1-43 source and tests
- Accepted Level 43 sustained-Spiker and unselected-lane behavior

Do not redo the ROM investigation unless an implementation-blocking contradiction appears.

## Settled configuration

| Level | Ordinary supply | Hard supply | Maximum Tankers | Maximum Flippers | Maximum Pulsars | Maximum Fuseballs | Maximum Spikers | Spiker raw speed | C# speed |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 44 | 33 | 37 | 2 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 45 | 34 | 38 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 46 | 35 | 39 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 47 | 36 | 41 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |
| 48 | 37 | 42 | 3 | 5 | 3 | 3 | 1 | $D8 | 1.5625 |

## Required implementation

- Extend production progression naturally through Level 48.
- Support direct startup for Levels 44-48.
- Use maintainable shared configuration and existing admission/cargo architecture.
- Reuse accepted Level 43 Spiker continuous-growth and unselected-lane recycle behavior.
- Use the existing $D8 -> 1.5625f project translation only for Levels 44-48.
- Preserve the accepted Level 43 $D0 / 1.5f Spiker speed and behavior.
- Reuse the established 16-shape tube cycle and first-cycle presentation owners.
- Preserve per-type species maxima independently of aggregate admission.
- Leave Level 49 unsupported.

## Validation

Add focused tests for configuration, hard supply, Spiker behavior and speed, tanker boundary,
progression/direct startup, terminal boundary, cargo, and repeated-shape reuse. Run the relevant
Level 43 regressions, broader focused regressions, complete solution suite, protected playback gates
when applicable, fresh Release build, and `git diff --check`.

## Git and reporting

- Implementation and automated validation only.
- Do not stage, commit, or push.
- Preserve unrelated worktree files.
- Create a paired implementation report.
- Do not launch interactive Tempest or claim final manual acceptance.

TEMPEST-END-LEVEL44-48-BOUNDED-PRODUCTION-IMPLEMENTATION-COMPLETE
