# Bounded Level 22 Implementation Prompt

Date: 2026-11-29

Scope:
- Implement displayed Level 22 using the completed Level 22 ROM/configuration investigations.
- Reuse accepted Levels 1-21 architecture and configure it with independently verified Level 22 ROM values.
- Implement canonical Shape 6 / Level 6 presentation reuse, cycle-1 palette, supply 25, physical envelope 7, Egg/admission values, mixed fixed/variable enemy composition, two-Flipper Tanker cargo, starting Spikes, shared actor movement/firing parameters, direct startup, natural Level 21 to 22 progression, and terminal Level 22 behavior.
- Leave Levels 1-21 frozen and leave Level 23+ unsupported.
- Investigation 2 supersedes the earlier Level 22 cargo result; Level 22 Tankers carry two Flippers and the ROM cargo vector is [$01,$01,$01,$01]. The earlier [$01,$01,$03,$03] result is rejected.
- Do not perform another ROM investigation or create Level-22-specific actor lifecycles.

Constraints:
- Add Level-22-specific focused production/integration coverage and add Level 6 <-> Level 22 to the generic repeated-shape actual-production-output safeguard.
- Run the standard validation ladder, including early gates, frozen 1-21 contracts, campaign profile coverage, Level 17-origin recording coverage, repeated-shape production output, broader focused regression, full solution suite, fresh non-incremental Release build, and git diff --check.
- Do not regenerate accepted profiles or recordings.
- Do not launch the interactive game.
- Do not stage, commit, or push.

Completion token:

TEMPEST-END-BOUNDED-LEVEL22-IMPLEMENTATION-COMPLETE
