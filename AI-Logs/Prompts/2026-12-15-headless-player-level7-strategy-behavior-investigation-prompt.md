# Tempest: Level 7 Headless Test Player Strategy and Behavior Investigation

## Mandatory preflight

Read this entire user-provided task before taking any action.

Before invoking tools, reading files, executing commands, or modifying the repository, locate exactly one complete standalone completion token beginning with `TEMPEST-END-`.

The token must contain only uppercase ASCII letters, digits, and hyphens and appear on its own line.

Automatically appended VS Code context, reminders, attachment metadata, and tagged-file information after the token must not invalidate it.

This check detects incomplete or truncated user instructions.

If verification fails, stop before any repository action and explain why.

Ignore incidental open editor tabs, selections, and files as task instructions unless explicitly identified here.

Deliberately inspect repository files necessary for the task.

Follow `.github/copilot-instructions.md`, including its repository protection, bounded execution, security, documentation, and failure-reporting requirements.

## 1. Objective

Conduct a bounded, read-only investigation of the existing Level 7 adaptive Headless Test Player.

The central question is:

**Does the Test Player use a meaningful gameplay strategy that serves the selected experimental objective?**

Neal understands that different experiments may require different play styles.

A valid testing strategy may intentionally:

- Avoid destroying enemies.
- Delay firing.
- Preserve enemy lifetimes.
- Allow Blaster death.
- Use invincibility when justified.
- Attempt ordinary level completion.

The objective determines the appropriate strategy.

Do not evaluate the player solely by whether it completes Level 7.

Instead, determine whether its actual decisions and actions are consistent with its selected policy and the test's stated purpose.

## 2. Starting state and repository protection

Inspect:

- Current branch and HEAD.
- Upstream.
- Git status.
- Existing tracked modifications.
- Untracked material.

Preserve all existing user work.

Do not reset, clean, restore, discard, stage, commit, or push.

Do not create an alternate Git worktree.

The only authorized new repository files are the paired investigation prompt and report under `AI-Logs`.

Any temporary analysis output must use an appropriate ignored location.

Do not modify production gameplay, tests, player policies, recordings, or durable specifications.

## 3. Review existing design and implementation

Read:

- `.github/copilot-instructions.md`
- `Tempest Headless Test Player Design Plan.md`
- `TEMPEST-DEVELOPMENT-NOTES.md`
- `TEMPEST-BEHAVIOR-SPEC.md`
- The accepted Headless Test Player measurement checkpoint report.
- The Level 7 Test Player implementation and validation reports.
- The enemy-firing statistical pilot report.
- The statistical pilot consistency audit.
- The statistical reporting correction report.

Inspect current source for:

- `CompletionFocusedLevel7Policy`.
- The existing Level 7 enemy-preservation policy.
- `AdaptiveHeadlessRunHarness`.
- `AdaptiveGameSnapshot`.
- Relevant player input handling.
- Existing enemy and projectile observation interfaces.
- Existing player death and collision telemetry.

Use current source as the authority for implemented behavior.

Do not repeat completed firing architecture investigations.

## 4. Identify the selected experimental objective

The original Level 7 statistical pilot used:

- `CompletionFocusedLevel7Policy`.
- Normal mortality.
- Super Zapper disabled.
- A fixed player policy across both firing frequencies.
- A 12,000-tick run limit.

The objective was to observe Tanker and Spiker firing behavior under reproducible, completion-oriented gameplay.

Determine what the selected policy is actually designed to accomplish.

Identify:

1. Its primary tactical objective.
2. How it chooses movement.
3. How it chooses when to fire.
4. Whether it prioritizes survival.
5. Whether it actively attempts to destroy enemies.
6. Whether it recognizes incoming projectiles.
7. Whether it reacts to rim threats.
8. Whether it accounts for Spikes and other hazards.
9. Whether its decisions change as the game state changes.

Distinguish intended policy behavior from demonstrated runtime behavior.

Do not assume the name `CompletionFocusedLevel7Policy` proves that the implementation plays competently.

## 5. Inventory observable game state

Determine what information the Level 7 policy can actually observe.

Include:

- Blaster lane.
- Blaster lives.
- Blaster movement state.
- Enemy species.
- Enemy positions and lanes.
- Enemy depth.
- Enemy projectiles.
- Tanker cargo.
- Spikers.
- Spikes.
- Flippers released from Tankers.
- Rim enemies.
- Relevant collision threats.
- Available Super Zapper state.

For each relevant observation, classify it as:

- AVAILABLE AND USED
- AVAILABLE BUT NOT USED
- NOT AVAILABLE
- INCONCLUSIVE

Do not infer that a threat is recognized merely because it appears in the snapshot.

Determine whether the policy actually uses that information when selecting actions.

Do not expand the snapshot or implement new enemy awareness.

## 6. Examine representative gameplay behavior

Use a small, bounded sample of existing Level 7 pilot seeds.

Prefer the exact seeds already preserved in the original statistical pilot.

Select no more than three representative seeds.

Where useful, include:

- A typical GameOver run.
- A run with unusually short survival.
- A run with comparatively long survival or timeout.

Use the same accepted firing configuration and policy as the original experiment.

Prefer existing recorded run and telemetry evidence.

If existing evidence does not contain sufficient player-action history, a small deterministic headless replay is permitted solely to observe the current policy.

Do not rerun the 80-run statistical pilot.

Do not generate replacement statistical observations.

Do not change the original experimental data.

All replay execution must be explicitly bounded.

Do not launch the interactive game.

## 7. Analyze Blaster movement

For each representative run, determine:

- Starting lane.
- Lanes visited.
- Number of lane changes.
- Time spent stationary.
- Time spent moving.
- Longest uninterrupted stationary interval.
- Direction changes.
- Whether the Blaster remains concentrated in one lane.
- Whether movement responds to enemy positions or threats.

Distinguish between:

- Deliberate stationary positioning.
- Tactical movement.
- Repetitive ineffective movement.
- Lack of movement caused by missing policy logic.
- Movement commands not executed as intended.

Do not classify stationary behavior as defective merely because the player is not moving.

Explain whether the behavior serves the selected test objective.

## 8. Analyze firing behavior

For each representative run, determine:

- Normal player shots requested.
- Normal player shots successfully created.
- Firing cadence or frequency.
- Whether shots are directed toward enemies.
- Whether shots are directed into empty lanes.
- Whether the policy deliberately avoids shooting.
- Whether it attempts to clear enemies.
- Whether firing changes in response to threats.

Distinguish player firing from enemy firing.

Do not assume that holding Fire necessarily creates a projectile on every simulation tick.

Explain whether firing behavior is consistent with the completion-focused policy.

## 9. Analyze threat response

Determine whether the policy observes and responds to:

- Incoming enemy projectiles.
- Tankers.
- Spikers.
- Spikes.
- Tanker-released Flippers.
- Flippers reaching the rim.
- Other relevant Level 7 threats.

For each threat type, distinguish:

1. The threat is observable.
2. The policy contains logic addressing it.
3. The policy actually responds during sampled gameplay.
4. The response appears appropriate for the selected objective.
5. The evidence is insufficient to judge effectiveness.

Do not assume every death represents a policy defect.

Do not assume that an enemy's presence requires an immediate evasive action.

## 10. Examine Blaster deaths

For each representative run, examine the available evidence around each Blaster death.

Determine where supported:

- Simulation tick.
- Blaster lane.
- Recent movement.
- Recent firing.
- Nearby enemies and projectiles.
- Actual collision or death cause.
- Whether the threat was visible to the policy.
- Whether the policy attempted a defensive response.
- Whether the selected action was executed.

Classify each death as:

- CONFIRMED POLICY-RELATED
- CONFIRMED GAMEPLAY EVENT WITHOUT ESTABLISHED POLICY FAULT
- INTENTIONAL SCENARIO OUTCOME
- INCONCLUSIVE

Do not claim that a death was avoidable without supporting evidence.

If existing telemetry cannot establish the collision source or preceding decisions, state that limitation.

Do not invent missing events.

## 11. Compare completion and preservation strategies

Inspect the existing Level 7 enemy-preservation policy.

Compare its intended behavior with `CompletionFocusedLevel7Policy`.

Determine:

- What decisions differ.
- Whether preservation intentionally avoids enemy destruction.
- Whether it prioritizes survival.
- Whether it can prolong enemy exposure.
- Whether its behavior is suitable for a future firing-observation diagnostic.

This comparison may be primarily source-based.

Do not run a new statistical experiment.

Do not assume preservation is automatically superior.

The question is whether each policy behaves consistently with its own purpose.

## 12. Evaluate strategy quality

Provide an evidence-based assessment of the Level 7 completion-focused policy.

Use these categories:

### PURPOSEFUL AND OBJECTIVE-ALIGNED

The player observes relevant game state and makes coherent decisions serving the selected objective.

### PURPOSEFUL BUT LIMITED

The player uses a recognizable strategy, but important tactical limitations reduce its effectiveness.

### OBJECTIVE MISALIGNMENT

The player behaves in a way that conflicts with the selected experimental objective.

### IMPLEMENTATION DEFECT

The policy or input execution demonstrably fails to perform an intended action.

### INCONCLUSIVE

Available evidence is insufficient to establish the actual behavior.

Different findings may apply to different aspects of the policy.

Do not reduce the entire evaluation to the Level 7 completion percentage.

## 13. Identify the smallest justified improvement

If the investigation identifies a limitation, recommend the smallest appropriate next step.

Possible outcomes:

- No change needed for the current firing experiment.
- Better behavioral telemetry or action logging is needed.
- A narrow policy correction is justified.
- A separately scoped enemy-preservation scenario is preferable.
- Visible adaptive gameplay would materially improve future observation.
- Existing evidence is insufficient to recommend a change.

Do not implement improvements.

Do not redesign the Test Player.

Do not expand to Pulsar or Fuseball strategies.

Do not introduce new gameplay behavior.

## 14. Execution constraints

This is a read-only investigation.

Do not:

- Modify production gameplay.
- Modify adaptive player policies.
- Modify tests.
- Modify telemetry infrastructure.
- Change firing frequency.
- Change enemy behavior.
- Modify recordings.
- Run the full statistical pilot.
- Launch MAME.
- Investigate MAME MCP.
- Launch the interactive game.
- Commit or push.

Only a maximum of three bounded deterministic Level 7 replays are permitted if existing evidence is insufficient.

Any temporary replay evidence must remain separate from the original pilot data.

Use explicit tick, time, process, and hang-timeout bounds.

If replay cannot complete safely, stop and report the limitation.

## 15. Deliverable

Create a dated investigation report under:

`AI-Logs/Reports/`

Preserve the prompt under:

`AI-Logs/Prompts/`

The report must include:

### A. Executive conclusion

Answer directly:

**Is the Level 7 Test Player using a meaningful strategy to achieve the selected experimental objective?**

### B. Policy design

Explain the actual decision rules.

### C. Observable game state

Identify which threats and state information are available and used.

### D. Representative gameplay

Summarize movement, firing, and survival behavior for each sampled seed.

### E. Death analysis

Explain confirmed causes and unresolved cases.

### F. Completion versus preservation

Compare the two policies and their intended purposes.

### G. Strategy assessment

Use the categories defined above.

### H. Confirmed limitations

Separate design limitations from implementation defects.

### I. Recommended next step

Recommend one bounded follow-up based on the evidence.

### J. Validation and repository status

Document:

- Sources inspected.
- Seeds examined.
- Replays performed.
- Execution bounds.
- Any blocked or incomplete checks.
- Files added.
- Confirmation that existing files were preserved.

## 16. Final response

Provide a concise summary covering:

1. Whether the player uses a purposeful strategy.
2. What the Blaster actually does during Level 7.
3. Whether it moves and fires meaningfully.
4. How it responds to threats.
5. Why it dies, where established.
6. Whether its behavior aligns with the experimental objective.
7. Any confirmed policy defects.
8. Recommended next milestone.
9. Report location.
10. Confirmation that no gameplay changes, commit, or push occurred.

Stop after reporting.

Await Neal's review before implementing improvements or conducting additional experiments.

TEMPEST-END-LEVEL7-HEADLESS-PLAYER-STRATEGY-BEHAVIOR-INVESTIGATION