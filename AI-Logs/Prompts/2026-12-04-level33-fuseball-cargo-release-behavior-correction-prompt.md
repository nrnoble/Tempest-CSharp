# Level 33 Fuseball Tanker Cargo-Release Gameplay Bug Fix

**Task type:** Level 33 candidate gameplay bug fix

## Objective

Reproduce both incorrect Fuseball-cargo release behaviors through real Level 33 production state, identify the first causal divergence from accepted Flipper Tanker cargo, correct the typed-cargo release integration, protect the correction with production-path regressions, update MaximumFuseballs to 5, validate, and return Level 33 for manual retesting.

## Controlling evidence

- Manual Status: FAIL / BLOCKED
- Fuseball-carrying Tankers hit by Blaster shots release no Fuseballs.
- Fuseball-carrying Tankers reaching the rim/top release no Fuseballs.
- MaximumFuseballs is corrected to 5 and supersedes the earlier value of 2.
- MaximumPulsars remains 3.
- No new ROM/MAME research or screenshot/video investigation is authorized.

## Scope

Fix the bug in the narrow typed-cargo release seam. Preserve Flipper cargo, homogeneous pairs, cargo identities, owner/ordinal/lifecycle, Straight07 re-entry, Super Zapper/reconstruction behavior, player re-entry, and Levels 1-32.

Do not change Level 33 palette, Tanker/Fuseball movement fundamentals outside the release defect, projectile behavior, terminal boundary, or Level 34 support boundary.

## Worktree

- Continue in `C:\Users\nrnob\source\repos\Tempest-Level33`.
- Detached HEAD baseline: `8df8ded499074418b9658d54eb56020ae3b784c6`.
- The tracked candidate changes and untracked candidate AI/test files remain unstaged.
- Preserve the original worktree.
- At completion: nothing staged, committed, or pushed.

## Required validation

Fail-first Blaster and rim/top production-path tests, corrected versions, focused cargo and configuration tests, Flipper and Straight07 regressions, Super Zapper/reconstruction and relevant Level 1-32 regressions, LevelPolicyValidator, campaign profile, protected Level 17 playback, full solution suite, fresh non-incremental Release build, and git diff check.

Do not launch MAME or the interactive game. Manual acceptance remains pending.

TEMPEST-END-LEVEL33-FUSEBALL-CARGO-RELEASE-BEHAVIOR-CORRECTION-20261204
