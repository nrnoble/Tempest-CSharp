# Tempest Level 43 Final Closeout and Production Push

## Scope and authority

Close out and push the manually accepted Levels 39-43 production milestone.
Neal reports that final Level 43 manual gameplay testing passed after both
Spiker corrections. Do not implement new gameplay behavior or start Level 44.
The accepted Level 43 configuration is MaximumTankers = 2, default Spikes,
MaximumSpikers = 1, MaximumPulsars = 5, and MaximumFuseballs = 3.

The final accepted Spiker behavior is continuous growth to maximum height
unless destroyed by a Blaster shot, and selection of a new lane after a
surviving Spiker returns to the bottom. Spinner control is accepted as
correct; the earlier suspected reversed-spinner concern was withdrawn.

## Closeout requirements

- Inspect the starting Git/worktree state and distinguish milestone changes
  from unrelated or protected files.
- Update durable behavior/development documentation and preserve historical
  reports without rewriting them.
- Preserve the relevant Levels 39-43 and Level 43 corrective prompts/reports.
- Run focused Levels 39-43 tests, Spiker/Spike regressions, relevant shared
  behavior regressions, the complete solution test suite, and a fresh Release
  solution build; run `git diff --check` and inspect the final/staged diff.
- Do not launch the interactive game; manual acceptance is already complete.
- Stop before commit/push if required validation fails or milestone files
  cannot be safely distinguished from unrelated work.
- Stage only accepted milestone source, tests, documentation, and continuity
  records. Do not stage protected or unrelated local files.
- Commit the accepted milestone and push `master` to `origin/master` without
  rewriting history. Independently verify the remote commit and files through
  GitHub tooling when available.
- Record validation, changed/staged files, commit SHA/message, push and remote
  verification, final local/remote state, and remaining unrelated files in the
  paired report.

TEMPEST-END-LEVEL43-FINAL-CLOSEOUT-COMPLETE
