# Level 34 Ordinary Supply Investigation

Date: 2026-12-05

**Disposition: PASS for the bounded supply investigation.** The ROM-listing
base supply for Level 34 is **27 ordinary original pending entries**, with
HIGH confidence. The supply-specific implementation blocker is resolved.
Level 34 is ready for a separate implementation prompt subject to the existing
investigation's partial-verification qualifications and future validation;
it has not been implemented or manually accepted.

Supersedes:
- [Level 34 read-only investigation](2026-12-05-level34-read-only-investigation-report.md):
  only its unresolved ordinary-supply conflict and resulting supply blocker.
- [Level 33 read-only investigation](2026-12-03-level33-read-only-investigation-report.md)
  and its revised report: only their assertion that 33 is the ROM medium
  ordinary supply and the original report's supporting range calculation.

Does not supersede:
- Accepted Level 33 behavior, the other findings of the Level 34 investigation,
  or unresolved qualifications outside this supply question.

## Question and evidence

Determine the ordinary original supply for displayed Level 34 and explain its
apparent conflict with accepted Level 33. Inspected the local
[Atari disassembly](../../Reference/arcade/Tempest%20Rom%20Source%20code.md)
at lines 2189-2190, 2471-2485, 2547-2602, 2622-2635, 2840-2847,
2899-2900, 2924-2995 and 3273-3285; current
[Level 33 selection](../../src/Tempest.Game/Levels/Level33WaveSelection.cs),
[configuration](../../src/Tempest.Game/Levels/LevelConfiguration.cs) and
[production test](../../tests/Tempest.Game.Tests/Level33ProductionTests.cs);
the [behavior specification](../../TEMPEST-BEHAVIOR-SPEC.md) and
[development notes](../../TEMPEST-DEVELOPMENT-NOTES.md) current Level 33
sections; the original and revised Level 33 investigations, final
preimplementation and implementation reports, and Level 32 implementation
report. The existing Level 34 report was read but not rewritten. Historical
reports are provenance, not overriding current accepted behavior.

## ROM table and calculation

**ROM-BACKED, listing:** The parameter dispatcher writes table `9607_4f` to
`wave_enemies` (`$015b`). At new-wave setup the ROM copies that value to
`enemies_pending` and initializes pending descriptors; successful admission
decrements pending. It is the generic starting ordinary supply, not a
simultaneous actor maximum or a fixed per-species total. Cargo identities are
separate from ordinary supply.

For these levels, zero-based `curlevel` becomes the effective parameter
level by adding one: displayed 33 is `$21` and displayed 34 is `$22`. The
high-level randomization at `curlevel >= $62` does not apply. Both effective
levels match the constant row `02 1b 27 1b`: opcode `$02` returns `$1B`
(27) for inclusive hexadecimal range `$1B-$27` (decimal 27-39).
The parameter comparison and `$968f_02` dispatch establish that this is not
the 16-level shape-cycle lookup.

The ROM's easy and medium/default paths do not alter this supply. Its hard
branch applies a shift-and-carry adjustment before pending setup: for `$1B`
the result is `$1E` (30). **27 is the base/medium result**, not a claim that
every arcade difficulty uses 27.

## Level 33 contradiction

The original Level 33 investigation states that decimal Levels 31-40 use
`$1F + (level - 31)`, yielding 33. This is an incorrect table-range
interpretation. The listing's `08 31 40 1f 01` uses hexadecimal boundaries
`$31-$40`, i.e. decimal 49-64, not decimal 31-40. Its `$1F` is the starting
value, not the lower range bound. Decimal 33 (`$21`) instead matches the
earlier constant row `$1B-$27`. The exact mental cause of the historical
mistake is not recorded; the numerical range interpretation is demonstrably
wrong. No indexing, shape cycle or difficulty adjustment explains 33 as the
medium ROM result.

The subsequent Level 33 reports retained that finding, and production
`Level33WaveSelection.OrdinaryEnemySupply`, its configuration and tests use
33. The durable behavior specification labels that configuration
ROM-listing-backed, but the table evidence above conflicts with that
particular provenance claim. Neal manually accepted Level 33 gameplay;
its 33-unit configuration remains **accepted frozen project behavior**, not
evidence that ROM medium supply is 33. It is not necessary to change it for
Level 34. The Level 32 implementation report had already recorded a similar
frozen Level 31 supply discrepancy; it is outside this task.

## Conclusion, uncertainty and readiness

- **Level 34 ordinary original supply: 27**, base/medium, HIGH confidence,
  ROM-listing-backed. This is independently selected at effective `$22`;
  it is not copied from an accepted neighboring configuration.
- No direct arcade observation of this numeric supply or independent raw-ROM
  byte verification was performed. Exact composition/admission equivalence
  and other qualifications in the earlier report remain as recorded; this
  investigation makes no new claims about them.
- **Enemy Composition Verification: PARTIALLY VERIFIED - NON-BLOCKING**
  for the prior investigation's remaining stated qualifications, with the
  previously blocking ordinary supply now established. A separate Level 34
  implementation prompt may proceed while preserving those qualifications,
  frozen Levels 1-33, terminal Level 34 and unsupported Level 35.
  Future automated validation and Neal's manual acceptance remain necessary.

## State and conduct

Starting branch `master`, HEAD
`4dd20a5aee0b6cf10cc983e6cfa05e0df6779a60`, tracking `origin/master`,
ahead/behind 0/0; index empty. Pre-existing `.gitignore` modification,
`.cursor/`, workspace-normalization records, and the earlier Level 34 report
were preserved. Only this report and its paired prompt were created. Accepted
Levels 1-33 were not changed. No implementation, tests, build, game or MAME
launch, Git mutation, or environment changes occurred. Git inspection was
read-only. No manual acceptance was attempted or implied.
