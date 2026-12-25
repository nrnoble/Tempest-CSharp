using Tempest.Game.Debug;
using Xunit;

namespace Tempest.Game.Tests;

public sealed class EnemyFiringCliTests
{
    [Fact]
    public void PlaybackComposesWithEnemyFiringHzInEitherArgumentOrder()
    {
        foreach (string[] arguments in new[]
        {
            new[] { "--playback-file", "session.json",
                "--enemy-firing-hz", "20" },
            new[] { "--enemy-firing-hz", "20",
                "--playback-file", "session.json" }
        })
        {
            Assert.True(DebugController.TryParseGameplayFileCommand(
                arguments,
                out GameplayFileCommand? command,
                out string? commandError),
                commandError);
            Assert.Equal(GameplayFileMode.Playback, command!.Mode);
            Assert.Equal("session.json", command.Path);
            Assert.True(DebugController.TryParseEnemyFiringOpportunityHz(
                arguments,
                out double cadence,
                out string? cadenceError),
                cadenceError);
            Assert.Equal(20.0, cadence);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("not-a-number")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public void PlaybackRejectsInvalidEnemyFiringHz(string value)
    {
        string[] arguments = value.Length == 0
            ? ["--playback-file", "session.json", "--enemy-firing-hz"]
            : ["--playback-file", "session.json", "--enemy-firing-hz", value];

        Assert.False(DebugController.TryParseGameplayFileCommand(
            arguments, out _, out string? commandError));
        Assert.Contains("--enemy-firing-hz", commandError);
        Assert.False(DebugController.TryParseEnemyFiringOpportunityHz(
            arguments, out _, out string? cadenceError));
        Assert.Contains("--enemy-firing-hz", cadenceError);
    }

    [Fact]
    public void PlaybackRejectsDuplicateEnemyFiringHz()
    {
        Assert.False(DebugController.TryParseGameplayFileCommand(
            ["--playback-file", "session.json",
                "--enemy-firing-hz", "20", "--enemy-firing-hz", "27.34375"],
            out _, out string? error));
        Assert.Contains("may be specified only once", error);
    }

    [Fact]
    public void RecordingComposesWithEnemyFiringHz()
    {
        string[] arguments =
        [
            "--record-gameplay", "session.json",
            "--level", "7",
            "--enemy-firing-hz", "20"
        ];

        Assert.True(DebugController.TryParseGameplayFileCommand(
            arguments,
            out GameplayFileCommand? command,
            out string? commandError),
            commandError);
        Assert.Equal(GameplayFileMode.Record, command!.Mode);
        Assert.True(DebugController.TryParseEnemyFiringOpportunityHz(
            arguments,
            out double cadence,
            out string? cadenceError),
            cadenceError);
        Assert.Equal(20.0, cadence);
    }
}
