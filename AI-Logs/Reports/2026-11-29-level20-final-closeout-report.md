# Level 20 Final Closeout

Date: 2026-11-29

Status: **PASS — final closeout complete**

## Scope

Recorded manual Level 20 gameplay and presentation acceptance, updated
durable project authority, completed fresh final validation, and closed the
accepted campaign boundary at Level 20. Level 21+ remains unsupported.

## Manual acceptance

**MANUAL ACCEPTANCE — LEVEL 20: PASS**

Neal manually tested the freshly rebuilt Level 20 candidate after automated
validation and reported no regressions and no new bugs. The Level 20 gameplay
and presentation candidate is accepted for production closeout.

## Accepted Level 20 behavior

- Displayed/effective level: 20
- Canonical tube: Shape 4, reused from Level 4
- Palette: cycle 1
- Ordinary original supply: 23
- Maximum physical enemy slots: 7
- Ordinary Flippers: not directly selectable
- Tanker: 1-1
- Spiker: 1-2
- Pulsar: exactly 2
- Fuseball: absent/ineligible
- Tanker cargo: 2 Flipper identities outside ordinary supply
- Raw starting Spike: `$E0`, 28.571428 C# height
- Raw Flipper/Tanker speed: `$A6`, 2.59375 C#
- Raw Spiker speed: `$D0`, 1.5 C#
- Shot holdoff: 23; simultaneous enemy shots: 3
- Enemy-shot host movement: accepted +3 depth units/tick
- Cargo Flipper, Tanker, and Spiker firing enabled
- Pulsar firing disabled
- Raw `$14` Pulsar threshold retained through existing Pulsar behavior
- Level 19 -> ExitZoom -> Level 20 Approach/Playing
- Level 20 is terminal; Level 21+ is unsupported

The live 23-identity composition remains dynamically selected. No fixed final
identity tuple is established.

## Rebuilt-lineage and durable changes

The accepted implementation was rebuilt from the accepted Level 19 boundary.
Rejected Level 20 candidates and lifecycle policies were not restored.
The development notes and behavior specification now record the accepted
behavior and manual acceptance. The project checkpoint records Levels 1-20
as accepted and Level 20 as terminal.

## Validation

- Level 20/frozen/direct/campaign focused gate: PASS, 88 tests
- Full solution suite: PASS, 2,128 tests, zero failures
- `lvl1-16.json` campaign profile: PASS, all 32 checkpoints and exact final
  telemetry
- `lvl-17-test.json`: PASS, 2,609/2,609 frames, `RecordingCompleted`,
  accepted Level 18 `PlayerDying`, score 8175, 8 lives
- Fresh non-incremental Release build: PASS, 0 warnings, 0 errors
- `git diff --check`: PASS

No interactive game was launched for manual acceptance.

## Git and closeout

- Branch: `master`
- Upstream: `origin/master`
- Production closeout commit SHA: `1b58b81fb7d96a8b2ed90dbdece19d4f7d4c43a`
- Commit message: `Complete accepted Level 20 production`
- Push: PASS — `master` pushed normally to `origin/master`
- GitHub verification: PASS — `master` resolves to `d275793591faaa76b800d019b2cb2a448afaf66b`;
  the production closeout commit and report commit are present, key Level 20
  source exists remotely, and the pushed branch is not protected

Protected TEMP, UserData, Videos, ROM/reference assets, private scratchpads,
negative Level 20 recordings, and unrelated work remain excluded from the
closeout staging boundary.

## Remaining manual acceptance

Level 20 gameplay and presentation have already been accepted. No further
interactive acceptance is required for this closeout.

Recommended next step: begin Level 21 only as a separately authorized
investigation milestone. Level 21+ remains unsupported until investigated and
manually accepted.
