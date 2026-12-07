# Level 43 Spiker Lane-Cycle Correction

## Scope

Complete the bounded Level 43 Spiker behavior correction.

The prior partial correction made a surviving Level 43 Spiker reach maximum
Spike height. Neal now establishes that, after returning to the bottom, the
Spiker must select another lane for its next growth opportunity instead of
recycling in the same lane.

The expected rule is: once a Spiker returns to the bottom, the next opportunity
uses a lane that the Spiker identity has not selected before. When every lane
has been used in the current cycle, a new cycle may begin.

Preserve:

- Maximum one Level 43 Spiker active at a time.
- Continuous growth to existing maximum height unless destroyed.
- existing Level 43 maxima and enemy configuration.
- normal destruction, re-entry/accounting, scoring, Super Zapper,
  completion, transitions, and unrelated movement.
- spinner and input behavior.

## Investigation

Inspect the current `Spiker.RestartForPendingSupply` and `UpdateSpikers`
re-entry lifecycle. Determine whether lane reuse comes from shared lifecycle
state or missing level-specific lane selection.

Do not copy repeated behavior into earlier levels. Add shared machinery only
when it is a narrow reusable lane-selection capability and the default remains
compatible with previously accepted behavior.

## Implementation

Add a Level 43-specific policy or predicate that selects the next unselected
playable lane after the Spiker reaches ReturnedToReserve and pending supply
requires it to restart. Track lanes selected by that live Spiker identity.
A full lane cycle can reset for the next cycle.

Do not change first admission lane selection or ordinary Egg lane selection.

## Tests

Add focused Level 43 coverage demonstrating:

- the Spiker reaches maximum height in one growth attempt;
- after bottom retreat, it moves to another lane;
- repeated recycling visits every playable lane once before a lane repeats;
- normal destruction still interrupts growth;
- earlier Spiker re-entry behavior remains unchanged if shared code changes.

Run focused Level 43 tests, shared Spiker and earlier-level regressions,
the complete suite, a fresh Release build, and `git diff --check`.

Do not launch interactive Tempest. Provide a Level 43 launch command for
Neal's manual acceptance.

## AI-Log and Git boundaries

Create this prompt and a paired report under `AI-Logs/Reports`.

Do not stage, commit, push, reset, restore, stash, clean, rebase, force-push,
rewrite history, or discard unrelated work.

Stop before final closeout and Level 44 work.

TEMPEST-END-SPIKER-BEHAVIOR-CORRECTION
