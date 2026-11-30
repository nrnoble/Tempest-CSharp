# Level 22 Tanker Cargo Encoding Investigation 2 Prompt

Date: 2026-11-29

## Scope

Perform the second bounded Rev.2 ROM verification of Level 22 Tanker cargo
encoding. Answer only whether the actual ROM bytes and effective-Level-22
table-loader input confirm `[$01,$01,$01,$01]` or
`[$01,$01,$03,$03]`.

## Constraints

- Read `AI-Logs/Reports/2026-11-29-level22-tanker-cargo-encoding-investigation-1-report.md`
  as immediate authority.
- Do not investigate Tanker behavior, cargo lifecycle, or unrelated actors.
- Use only the local Rev.2 ROM and bounded disassembly evidence.
- Do not modify production, tests, recordings, profile, ROM/reference files,
  or durable documentation.
- Do not stage, commit, or push.
- Create the paired investigation prompt and report artifacts.

## Required evidence

- Exact effective level consumed by the cargo table loader for displayed
  Level 22.
- Exact bytes for `9607_43` and `9607_47`, including record ranges and results.
- Discrepancy classification for the earlier `[$01,$01,$03,$03]` result.
- Separate MAME observation as corroboration only.

## Completion token

TEMPEST-END-LEVEL22-TANKER-CARGO-ENCODING-INVESTIGATION-2-COMPLETE
