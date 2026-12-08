# Levels 81-99 enemy admission runtime correction

Evaluate and fix the runtime exception reported by Neal for Levels 81-99.
The command `dotnet run --project src\Tempest.Game -- --start-level 81 --invincible`
throws `ArgumentOutOfRangeException` in
`Level39Through43WaveSelection.MaximumPulsars(81)`, called by
`SelectOriginalType`, `TempestGame.CreateLevel3MixedEnemy`, and Egg hatching.

Explain the cause and whether, how, and why this regressed. Update the report
with details of the cause and fix. Preserve frozen Levels 1-80, do not launch
the interactive game, validate the fix and relevant accepted contracts, and
leave manual acceptance pending. Do not stage, commit, or push.

TEMPEST-END-RUNTIME-ERROR
