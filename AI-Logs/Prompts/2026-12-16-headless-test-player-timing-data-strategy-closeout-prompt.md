READ THIS ENTIRE USER-PROVIDED TASK BEFORE TAKING ANY ACTION.

FAIL-CLOSED TASK-INTEGRITY CHECK

Before using tools, reading project files, running commands, changing files, staging files, committing, pushing, or taking any repository action:

1. Locate the unique completion token near the end of this user-provided task.
2. Verify that exactly one complete standalone token beginning with TEMPEST-END- appears on a line by itself.
3. The token may contain only uppercase ASCII letters, digits, and hyphens.
4. VS Code/agent-generated reminders, tagged-file information, attachment metadata, open-editor context, and other automatically appended context may appear after the token. That does not invalidate the token.
5. This check exists to detect an incomplete or truncated USER TASK, not appended agent context.
6. If exactly one valid token cannot be established, STOP before any project or repository action and explain why.

IMPORTANT VS CODE CONTEXT RULE

Ignore open files, open editor tabs, automatically attached editor context, selections, and other material VS Code may present merely because it is currently open.

Do not treat an open file as part of this task unless this prompt explicitly identifies it as relevant or repository investigation independently establishes that it must be inspected.

Do not read, analyze, modify, stage, or incorporate unrelated open files.

PROJECT

C:\Users\nrnob\source\repos\Tempest

TASK CLASS

FORMAL DOCUMENTATION, FINAL VALIDATION, COMMIT, PUSH, AND POST-PUSH VERIFICATION CLOSEOUT

This task closes the currently accepted adaptive Headless Test Player milestone for the timing-data objective.

Neal has explicitly authorized:
- formal durable documentation updates;
- final bounded validation;
- staging of the authorized milestone files;
- creation of the final closeout report;
- Git commit;
- Git push to the existing upstream branch;
- post-push verification.

Do not begin another Test Player strategy refinement.

Do not modify the accepted strategies during closeout unless fresh validation reveals an actual regression or blocking defect. If that occurs, STOP rather than silently fixing it during closeout.

CURRENT MANUAL ACCEPTANCE

Neal has manually reviewed the visible deterministic Test Player playbacks and has accepted the integrated Test Player behavior for the current timing-data objective.

Record the following final acceptance accurately:

1. The integrated strategies are manually accepted as extremely effective for the timing-data objective.

2. The Test Player is somewhat more cautious defensively after the prospective-lane safety correction, and Neal considers that an improvement.

3. No further defensive/survival strategy refinement is required before timing-data collection.

4. The Test Player should provide useful/good timing data for the planned enemy-firing measurements.

5. All manually observed level exits worked correctly. No exit problem remains from the reviewed runs.

6. Remaining deaths are acceptable for the current timing-data objective because the measurement scenarios begin with 20 lives and the player survives sufficiently well to collect useful data.

7. The Test Player is NOT being accepted as finished expert Tempest play.

8. Additional offensive strategy work is explicitly deferred to a future milestone.

9. In particular, Neal observed that the Test Player presently does not aggressively destroy Tankers and below-rim Flippers/enemies coming up the tube. It handles Flippers especially effectively once they become rim threats.

10. Neal expects that a future offensive-strategy milestone that destroys more enemies while they are still in the tube would likely reduce rim pressure and therefore many deaths, because fewer Flippers would survive to reach the rim.

That last point is a future-development expectation/hypothesis, not a proven result. Document it accordingly.

CONTROLLING ACCEPTED WORK

Review the current source/worktree and the relevant recent reports before documenting or staging anything.

At minimum use the following recent milestone evidence:

- 2026-12-15 headless-player architecture/design work;
- deterministic seed-bank and randomized sampling work;
- enemy-firing telemetry/methodology work;
- Level 7 strategy behavior investigation;
- accepted anticipatory exit-lane/Spike strategy;
- accepted enemy-projectile defense;
- accepted rim-Flipper combat strategy;
- 2026-12-16 five-recording death-attribution investigation;
- accepted prospective-lane safety correction.

In particular, the final closeout must reconcile:

AI-Logs/Reports/2026-12-16-headless-player-rim-flipper-combat-strategy-correction-report.md

AI-Logs/Reports/2026-12-16-headless-player-five-recording-death-attribution-investigation-report.md

AI-Logs/Reports/2026-12-16-headless-player-prospective-lane-safety-correction-report.md

and the corresponding prompts, plus the earlier accepted Test Player milestone reports necessary to establish the complete implementation being committed.

Do not rewrite historical reports merely because manual acceptance has since occurred. Preserve historical reports as historical evidence.

DURABLE DOCUMENTATION

Update the durable project documentation so a future VS Code Copilot session can understand the accepted Headless Test Player without reconstructing this chat history.

At minimum inspect and update, where applicable:

TEMPEST-DEVELOPMENT-NOTES.md

TEMPEST-BEHAVIOR-SPEC.md

the repository's current Headless Test Player design-plan document, if present, such as:

Tempest Headless Test Player Design Plan.md

Use the actual current repository filename rather than inventing a duplicate if its name differs.

Do not update a file merely for bookkeeping if the project's documentation structure establishes that the information belongs elsewhere. Explain the chosen durable-documentation locations in the closeout report.

DOCUMENT THE ACCEPTED TEST PLAYER ARCHITECTURE

Record that:

- the Test Player is DEVELOPMENT-ONLY infrastructure;
- it consumes read-only production-derived state;
- it produces ordinary PlayerInput;
- normal production simulation remains responsible for movement, shooting, collisions, scoring, deaths, level progression, and enemy behavior;
- the player does not learn during gameplay and does not use machine learning;
- deterministic fixed-seed and randomized-seed testing remain distinct useful modes;
- telemetry observes results and must not steer the player toward a desired measurement;
- Test Player strategy is scenario-driven, not universally optimal expert play;
- intentionally non-optimal play remains valid when a test objective requires it;
- Super Zapper behavior remains scenario-controlled and must not automatically contaminate enemy-lifetime/firing measurements;
- recorded deterministic playback, adaptive headless play, visible playback, automated mechanics tests, and Neal's normal manual gameplay serve different complementary validation roles.

DOCUMENT THE CURRENT ACCEPTED INTEGRATED STRATEGY

Record the manually accepted integrated policy at an appropriate level of detail:

EXIT STRATEGY
- anticipatory exit preparation is accepted;
- exit lane selection and Spike handling are accepted;
- firing during exit/descent is accepted;
- observed exits completed correctly;
- no further exit refinement is required now.

ENEMY-PROJECTILE DEFENSE
- credible incoming enemy projectiles are detected using the accepted development policy;
- normal Blaster fire is used for interception when practical;
- evasion is used when interception is unavailable or inappropriate;
- projectile-defense state avoids unnecessary oscillation;
- ordinary play resumes after the threat clears;
- this strategy has passed Neal's manual visual acceptance.

RIM-FLIPPER COMBAT
- when a rim Flipper is attacking/flipping onto the Blaster's lane, shooting it is the preferred first response when a normal player shot is available;
- one normal successful shot destroys one Flipper through normal production mechanics;
- if a shot is unavailable, the Blaster may evade by moving under/past the Flipper or away as the policy permits;
- movement and Fire can occur simultaneously;
- immediate survival takes priority over ordinary tube-enemy targeting;
- this strategy has passed Neal's manual visual acceptance.

PROSPECTIVE-LANE SAFETY
- the Test Player evaluates the next prospective lane before entering it;
- it rejects a relevant observable incoming-projectile hazard in that proposed lane;
- it rejects a high-rim Flipper's observable destination lane when that lane is the proposed movement destination;
- ordinary targeting and defensive lane selection share the safety concept;
- no safe alternative means the policy does not manufacture a falsely safe movement;
- Neal manually judged the resulting player slightly more cautious and better defensively;
- no further refinement of this strategy is required for the timing-data objective.

PRESERVE EVIDENCE CLASSIFICATIONS

Do not promote development-only Test Player behavior to arcade behavior.

Clearly distinguish:
- NEAL-SPECIFIED / manually accepted Test Player strategy;
- DEVELOPMENT-ONLY controller behavior and telemetry;
- PRODUCTION-DERIVED read-only state;
- EXISTING PRODUCTION MECHANICS;
- PROJECT DECISIONS / PROJECT TRANSLATIONS where applicable;
- unresolved or deferred strategy limitations.

Manual acceptance of the Test Player does not establish arcade fidelity.

KNOWN NON-BLOCKING LIMITATIONS

Preserve the important findings from the death-attribution investigation and subsequent manual acceptance.

The prior deterministic investigation established 18 death-lifecycle starts across the analyzed five recordings:
- 11 initiated by Flipper collision;
- 7 initiated by enemy-projectile collision;
- none inconclusive in that investigation.

That investigation also established multiple distinct policy/tactical limitations, including:
- some multiple-Flipper convergence cases;
- one-Fire-per-continuous-threat latch cases where an additional Flipper remained;
- movement into Flipper destination lanes;
- movement/re-entry into lanes containing dangerous observable projectiles;
- shots initiated too late for interception;
- interception shots consumed by Spikes;
- multiple projectile pressure.

The prospective-lane safety correction addressed the specifically authorized known-hazard lane-entry behavior.

Do NOT claim that the later correction eliminated every previously observed death cause. The prospective-lane report explicitly did not perform a new complete death-attribution pass.

The following remain deferred/non-blocking:
- multi-Flipper/second-shot latch refinement;
- multiple same-lane projectile strategy;
- Spike-obstructed projectile interception refinement;
- late-interception strategy refinement;
- broader offensive targeting;
- more expert-like general play;
- future visible adaptive play refinements beyond the current playback workflow;
- future machine-learning/self-playing investigation after the game is complete.

OFFENSIVE-STRATEGY LIMITATION

Record Neal's manually observed limitation accurately:

The current Test Player is effective defensively but does not yet behave like a complete offensive Tempest player.

Neal observed that it prominently targets Spikers coming up the tube, while Tankers and below-rim Flippers/enemies coming up the tube are not being aggressively targeted in the same way. When no relevant Spiker target is available, the Test Player may spend substantial time waiting/defending until Flippers reach the rim.

This limitation does NOT block the timing-data objective and is explicitly deferred.

Do not change offensive targeting during this closeout.

TIMING-DATA OBJECTIVE

Record that the accepted Test Player is considered ready for use as infrastructure for the planned firing/timing measurements.

Do NOT claim that the Test Player itself proves arcade firing fidelity.

Do NOT manufacture or hard-code Neal's subjective MAME repeat-fire estimate as a target.

Preserve the methodological principle that:
- player policy and telemetry target remain separate;
- tests select seeds/configuration/cadence/scenario;
- player behavior generates an ordinary integrated gameplay trajectory;
- telemetry measures what occurred;
- fixed seeds permit reproducible A/B comparisons;
- randomized seeds support broader sampling;
- Neal's MAME/manual observations remain external fidelity evidence.

FIVE-SEED ACCEPTANCE EVIDENCE

Preserve the final prospective-lane candidate's five deterministic seed scenario as supporting DEVELOPMENT-ONLY acceptance evidence.

The final candidate used:
- Level 7 start;
- 20 lives;
- normal mortality;
- Super Zapper disabled;
- requested 27.34375 Hz enemy-firing opportunities;
- 12,000-tick bound.

The final candidate outcomes recorded in the accepted prospective-lane report were:

1558015003:
Level 10, Playing, 19 lives, 1 completed death at the boundary.

1950150346:
Level 9, Playing, 18 lives, 2 completed deaths.

1382399979:
Level 10, PlayerDying, 18 lives, 2 completed deaths at the boundary plus the active death lifecycle represented by the final state as applicable.

1491869523:
Level 9, Playing, 14 lives, 6 completed deaths.

961028781:
Level 9, ExitDelay, 18 lives, 2 completed deaths.

Do not imply that higher displayed level at the fixed 12,000-tick boundary is itself the acceptance criterion.

Neal's visual judgment is controlling for the integrated strategy acceptance:
- better defensively;
- slightly more cautious;
- effective enough for the timing-data purpose;
- no further refinement needed now.

FINAL ACCEPTANCE STATEMENT

The durable documentation and closeout report should say, in substance:

HEADLESS TEST PLAYER CURRENT TIMING-DATA STRATEGY: MANUALLY ACCEPTED.

The integrated development-only Test Player strategy, including exit handling, projectile defense, rim-Flipper combat, simultaneous movement-and-Fire behavior, and prospective-lane safety, is accepted as sufficiently effective for the current timing-data objective.

Further offensive and expert-play refinement is deferred and is not a prerequisite for timing-data collection.

Do not claim that the Test Player is complete for all future purposes.

FINAL VALIDATION BEFORE COMMIT

Because this is a formal closeout and commit/push milestone, run fresh validation against the exact final worktree after documentation changes and before staging/commit.

Follow current project instructions first if they require a stricter closeout gate.

At minimum perform bounded validation covering:

1. focused Headless Test Player policy/strategy tests;
2. accepted exit strategy tests;
3. accepted enemy-projectile defense tests;
4. accepted rim-Flipper combat tests;
5. prospective-lane safety tests;
6. deterministic seed/telemetry infrastructure relevant to the accepted Test Player;
7. relevant neighboring headless/player/projectile regression selection;
8. final five-seed deterministic scenario;
9. validation that the five final post-prospective-lane-safety recordings still replay through the established production playback/session mechanism without modification;
10. Release solution build;
11. git diff --check.

For a formal final closeout, run the full solution test suite if current project instructions require it or if it is the normal closeout gate for this repository.

Use an explicit VSTest hang timeout and a bounded host-process duration.

If the full suite is run and failures occur:
- do not hide them;
- determine whether they are caused by this milestone;
- reproduce/isolate them only with bounded commands;
- stop rather than weakening tests or silently repairing unrelated failures.

No timed-out, canceled, hung, stalled, blocked, or incomplete command is a pass.

Do not launch the interactive game. Neal has already performed the required manual visual acceptance.

RECORDING SAFETY

The five accepted post-prospective-lane-safety recordings are protected user/test assets.

Do not regenerate, overwrite, normalize, rename, relocate, or modify them during closeout.

Use them read-only for final replay validation.

Do not stage UserData recordings merely because they were generated during development unless:
- they are already tracked as part of the repository's established recording policy; or
- current repository instructions explicitly require these particular recording artifacts to be committed.

If they are ignored/protected local validation assets, preserve them locally and document that they were intentionally not staged.

GIT SCOPE AUDIT BEFORE STAGING

The worktree contains accumulated work from several accepted Headless Test Player milestones.

Before staging:

1. inspect branch, HEAD, upstream/tracking, working tree, index, and relevant untracked state;
2. identify every tracked modification belonging to the accepted Headless Test Player/firing infrastructure milestone;
3. identify the relevant new AI prompt/report history that Neal's established project policy requires to be preserved in Git;
4. distinguish unrelated user files, screenshots, .cursor/, test results, private scratchpads, recordings governed by the protected-assets policy, and unrelated untracked material;
5. do not silently include unrelated work.

The closeout report must list:
- every staged path;
- every intentionally unstaged modified/untracked path that might otherwise appear related;
- why each intentionally unstaged category was excluded.

IMPORTANT: PRE-EXISTING TEMPESTGAME.CS AND .GITIGNORE WORK

Earlier reports identified pre-existing modifications to:
- src/Tempest.Game/TempestGame.cs
- .gitignore

Do not assume they are unrelated merely because they predated the most recent correction.

Inspect their actual diff and provenance.

If they belong to the accepted current Test Player/enemy-firing infrastructure milestone, include them in the authorized closeout and document why.

If they are unrelated, preserve and exclude them.

If provenance cannot be established safely, STOP before staging and report the ambiguity rather than guessing.

AI-LOG COMMIT POLICY

Neal's established Tempest project policy is to preserve the relevant substantial AI prompts and reports in Git so future M365 Copilot/VS Code sessions can recover the development history.

For this formal closeout, identify the complete relevant prompt/report chain for the accepted Headless Test Player milestone, including the final corrections and death investigation.

Stage the appropriate relevant AI-Logs/Prompts and AI-Logs/Reports files even if earlier development reports described them as untracked working artifacts, provided they belong to this accepted milestone and current project instructions do not establish a narrower rule.

Do not stage unrelated historical AI logs.

CREATE FINAL CLOSEOUT ARTIFACTS

Save this prompt as:

AI-Logs/Prompts/2026-12-16-headless-test-player-timing-data-strategy-closeout-prompt.md

Create:

AI-Logs/Reports/2026-12-16-headless-test-player-timing-data-strategy-closeout-report.md

The closeout report must include:

1. Executive disposition:
   - MANUALLY ACCEPTED;
   - FINAL CLOSEOUT PASS, or BLOCKED/PARTIAL if required validation prevents closeout.

2. Scope being closed.

3. Neal's final manual acceptance.

4. Accepted integrated strategy summary.

5. Timing-data readiness.

6. Known non-blocking limitations and deferred refinements.

7. Death-attribution findings and what was/was not corrected.

8. Durable documentation updated.

9. Fresh final validation:
   - exact commands;
   - counts;
   - PASS/FAIL/BLOCKED/TIMEOUT status;
   - full-suite result if run;
   - Release build result;
   - replay result;
   - git diff --check result.

10. Recording disposition:
    - final five accepted recordings;
    - read-only replay status;
    - whether intentionally unstaged.

11. Complete staged-file inventory.

12. Explicit excluded/unrelated-file inventory or categorized summary.

13. Git commit:
    - commit hash;
    - subject.

14. Push:
    - remote;
    - branch;
    - pushed commit;
    - result.

15. Post-push verification:
    - HEAD;
    - upstream;
    - ahead/behind;
    - staged state;
    - remaining tracked worktree state;
    - relevant remaining untracked state.

16. Final milestone status.

17. Deferred next work:
    - use the accepted Test Player for timing/firing measurements;
    - future offensive targeting of Tankers/below-rim Flippers and other expert-play improvements;
    - other already documented deferred Test Player strategy limitations;
    - no implication that those are prerequisites for current timing-data work.

DURABLE DESIGN-PLAN STATUS

If the repository contains the Headless Test Player design plan, update its milestone/status section so it no longer describes already completed work as the immediate next step.

Preserve the original roadmap as historical design intent where useful, but clearly add the current accepted status.

The design plan should distinguish:
- infrastructure already implemented and accepted;
- current timing-data readiness;
- remaining future/refinement milestones;
- current strategy limitations;
- the fact that further strategy optimization is deferred.

Do not rewrite the design document into a historical report. Keep it useful as a forward-looking design reference.

STAGING REVIEW

After documentation and validation:

1. stage only authorized milestone files;
2. inspect git status;
3. inspect the staged file list;
4. inspect git diff --cached --stat;
5. inspect the staged diff sufficiently to verify no unrelated content was captured;
6. run git diff --cached --check;
7. if staging contains unrelated or unexplained content, STOP and correct the staging set safely before commit.

Do not use git add -A or an equivalent broad staging operation unless the complete worktree has first been proven to contain only authorized files. Prefer explicit staging.

COMMIT

If and only if:
- manual acceptance is documented;
- required final validation passes;
- staging scope is clean and understood;
- no unresolved blocking discrepancy exists;

create one closeout commit for the accepted Headless Test Player timing-data strategy milestone.

Use a concise descriptive commit subject consistent with repository history.

Suggested subject:

Close out accepted headless Test Player timing strategy

If existing repository conventions indicate a better equivalent subject, use that and report it.

PUSH

Push the closeout commit to the existing configured upstream for the current branch.

Do not create a new branch.

Do not force-push.

Do not change remotes.

Do not amend unrelated historical commits.

If push is rejected because the remote has advanced:
- do not force;
- do not silently pull/rebase/merge;
- STOP and report the divergence and required handoff.

POST-PUSH VERIFICATION GATE

After a successful push, verify at minimum:

- current branch;
- HEAD commit;
- upstream commit;
- ahead/behind relationship;
- git status;
- staged state is empty;
- no authorized tracked closeout changes remain uncommitted;
- unrelated pre-existing local material remains preserved.

Do not report the milestone as fully pushed until post-push verification succeeds.

Do not claim a completely clean working directory if intentionally preserved unrelated/untracked local material remains. Report the exact distinction.

STOP CONDITIONS

STOP before commit/push and report PARTIAL or BLOCKED if:

- manual acceptance cannot be represented consistently with current source;
- accepted Test Player behavior regresses;
- final recordings no longer replay consistently;
- required validation fails because of this milestone;
- current worktree provenance cannot safely distinguish milestone work from unrelated changes;
- durable documentation contradicts the accepted implementation and cannot be safely reconciled;
- Windows security blocks required validation;
- a required process stalls or times out;
- Git staging cannot be proven cleanly scoped;
- upstream has unexpectedly diverged;
- push fails;
- post-push verification fails.

Never weaken Windows security.

Never discard user work.

Never use destructive reset, git clean, broad restore, silent stash, or force push.

FINAL RESPONSE

After successful completion, report concisely:

- final accepted milestone status;
- final validation result;
- documentation updated;
- commit hash and subject;
- push result;
- post-push branch/upstream status;
- any intentionally remaining local files;
- next recommended milestone: use the accepted Test Player for the planned timing/firing-data measurements.

If closeout is blocked, report the blocker and exact required handoff instead. Do not claim success.

TEMPEST-END-HEADLESS-TEST-PLAYER-TIMING-DATA-STRATEGY-CLOSEOUT