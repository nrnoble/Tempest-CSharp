using System.Numerics;
using Raylib_cs;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Tempest.Game.Systems;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class TransitionPresentationTests
{
    [Fact]
    public void RomCloudProgramsMatchTheFourImmutablePointPrograms()
    {
        Assert.Equal([23, 20, 21, 20], TransitionStarfield.PointCounts);
        Assert.Equal([0, 1, 2, 3, 0, 1, 2, 3],
            TransitionStarfield.SlotPatternSequence);
        Assert.Equal(168, TransitionStarfield.MaximumStars);

        Vector2[][] expected =
        [
            [
                new(-32, 0), new(32, 48), new(64, 0), new(32, 192), new(-192, 128),
                new(-208, -128), new(-32, -288), new(288, -128), new(272, 160), new(96, 320),
                new(-224, 272), new(-288, -32), new(-256, -320), new(64, -448), new(352, -320),
                new(416, -32), new(352, 320), new(32, 448), new(-256, 416), new(-480, 160),
                new(-448, -160), new(-448, -416), Vector2.Zero
            ],
            [
                new(32, 32), new(-32, 64), new(-96, -64), new(32, -160), new(160, -32),
                new(128, 128), new(32, 224), new(-128, 192), new(-256, 32), new(-160, -256),
                new(208, -272), new(352, 96), new(224, 320), new(-64, 416), new(-352, 160),
                new(-352, -192), new(-224, -416), new(0, -480), new(384, -416), new(416, -192)
            ],
            [
                new(64, 64), new(0, 96), new(-192, 32), new(-96, -176), new(160, -96),
                new(192, 32), new(224, 224), new(0, 288), new(-224, 160), new(-256, -32),
                new(-128, -352), new(128, -352), new(320, -192), new(384, 128), new(176, 400),
                new(-128, 416), new(-400, 224), new(-416, -32), new(-384, -288),
                new(-160, -480), new(256, -480)
            ],
            [
                new(-32, -64), new(128, -64), new(128, 96), new(-96, 128), new(-192, -64),
                new(64, -224), new(256, 0), new(128, 224), new(-128, 288), new(-320, 64),
                new(-224, -256), new(96, -304), new(256, -224), new(416, 64), new(160, 352),
                new(-224, 320), new(-448, 96), new(-416, -96), new(-352, -480), new(256, -384)
            ]
        ];

        for (int pattern = 0; pattern < expected.Length; pattern++)
            Assert.Equal(expected[pattern], TransitionStarfield.GetCloudProgram(pattern));
    }

    [Fact]
    public void CloudSlotsUseRomInitializationDecrementPropagationAndRecycling()
    {
        TransitionStarfield stars = new(5, 6);
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0xF0 }, stars.Depths);

        stars.AdvanceLogicalUpdate(recycling: true);
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0xE9 }, stars.Depths);
        stars.AdvanceLogicalUpdate(recycling: true);
        stars.AdvanceLogicalUpdate(recycling: true);
        stars.AdvanceLogicalUpdate(recycling: true);
        Assert.Equal(0xD4, stars.Depths[7]);
        Assert.Equal(0xF0, stars.Depths[6]);

        byte[] recycledDepths = (byte[])((ICollection<byte>)stars.Depths).ToArray();
        for (int update = 0; update < 32; update++)
            stars.AdvanceLogicalUpdate(recycling: true);
        Assert.True(stars.IsActive);
        Assert.All(stars.Depths, depth => Assert.True(depth >= 0x10));
        Assert.NotEqual(recycledDepths, stars.Depths);
    }

    [Fact]
    public void NonRecyclingPhaseExpiresWholeCloudsAndClearsTheStarfield()
    {
        TransitionStarfield stars = new(5, 6);
        for (int update = 0; update < 24; update++)
            stars.AdvanceLogicalUpdate(recycling: true);
        Assert.True(stars.SubmittedPointCount > 0);

        for (int update = 0; update < 40 && stars.IsActive; update++)
            stars.AdvanceLogicalUpdate(recycling: false);

        Assert.False(stars.IsActive);
        Assert.All(stars.Depths, depth => Assert.Equal(0, depth));
        Assert.Equal(0, stars.SubmittedPointCount);
        Assert.Empty(CaptureStars(stars));
    }

    [Fact]
    public void ExitActivationUsesTheRomPlayerAlongThreshold()
    {
        float activationDepth = Level.Depth *
            (1 - TransitionStarfield.ExitActivationPlayerAlong /
                (float)TransitionStarfield.RomPlayerAlongMaximum);
        Assert.False(TransitionStarfield.IsExitActivationDepth(activationDepth + .001f, Level.Depth));
        Assert.True(TransitionStarfield.IsExitActivationDepth(activationDepth, Level.Depth));
        Assert.True(TransitionStarfield.IsExitActivationDepth(0, Level.Depth));
    }

    [Fact]
    public void RomActivationThroughArrivalRetainsTheApproximateFourSecondPresentation()
    {
        TempestGame game = new(invincible: true);
        VectorRenderer renderer = new(game);
        game.CurrentLevel.State = LevelState.ExitZoom;
        int firstVisibleUpdate = -1;
        int exitUpdates = 0;

        while (game.State == LevelState.ExitZoom && exitUpdates < 200)
        {
            game.RunOneStep();
            exitUpdates++;
            if (firstVisibleUpdate < 0 && CaptureStars(renderer).Count > 0)
                firstVisibleUpdate = exitUpdates;
        }

        Assert.InRange(firstVisibleUpdate, 35, 45);
        Assert.Equal(LevelState.Approach, game.State);
        int approachUpdates = 0;
        while (game.State == LevelState.Approach && approachUpdates < 200)
        {
            game.RunOneStep();
            approachUpdates++;
        }

        Assert.Equal(LevelApproach.DurationTicks, approachUpdates);
        double visibleSeconds =
            (exitUpdates - firstVisibleUpdate + approachUpdates) *
            TempestGame.SimulationStepSeconds;
        Assert.InRange(visibleSeconds, 3.75, 4.1);
    }

    [Fact]
    public void CloudProjectionIsDepthDrivenAndDeterministic()
    {
        TransitionStarfield stars = new(5, 6);
        List<(Vector2 Position, Color Color)> initial = CaptureStars(stars);
        Assert.Equal(20, initial.Count);
        Assert.Equal(initial, CaptureStars(stars));

        float initialRadius = initial.Max(point =>
            Vector2.Distance(point.Position,
                new Vector2(DisplayConfiguration.LogicalWidth / 2f,
                    DisplayConfiguration.LogicalHeight / 2f)));
        for (int update = 0; update < 3; update++)
            stars.AdvanceLogicalUpdate(recycling: true);
        List<(Vector2 Position, Color Color)> advanced = CaptureStars(stars);
        float advancedRadius = advanced.Max(point =>
            Vector2.Distance(point.Position,
                new Vector2(DisplayConfiguration.LogicalWidth / 2f,
                    DisplayConfiguration.LogicalHeight / 2f)));
        Assert.True(advancedRadius > initialRadius);
        Assert.All(initial.Concat(advanced), star =>
        {
            Assert.True(float.IsFinite(star.Position.X));
            Assert.True(float.IsFinite(star.Position.Y));
            Assert.Equal(255, star.Color.A);
        });
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void ExitsOneThroughFourUseBlueClouds(int exitedLevel)
    {
        TransitionStarfield stars = new(exitedLevel, exitedLevel + 1);
        PopulateAllSlots(stars);
        Assert.All(CaptureStars(stars), star => Assert.Equal(Color.Blue, star.Color));
    }

    [Theory]
    [InlineData(5, 6, 0)]
    [InlineData(16, 17, 1)]
    [InlineData(32, 33, 2)]
    [InlineData(48, 49, 3)]
    [InlineData(64, 65, 4)]
    [InlineData(80, 81, 5)]
    public void MulticolorStarsUseDestinationPaletteRoles(
        int exitedLevel, int destinationLevel, int expectedPaletteIndex)
    {
        TransitionStarfield stars = new(exitedLevel, destinationLevel);
        PopulateAllSlots(stars);
        List<(Vector2 Position, Color Color)> points = CaptureStars(stars);

        Assert.Equal(expectedPaletteIndex,
            CyclePaletteResolver.ResolvePaletteIndex(destinationLevel));
        Assert.Contains(points, point =>
            point.Color.Equals(CyclePaletteResolver.ResolvePaletteRoleColor(destinationLevel, 0)));
        Assert.Contains(points, point =>
            point.Color.Equals(CyclePaletteResolver.ResolvePaletteRoleColor(destinationLevel, 6)));
        Assert.True(points.Select(point => point.Color).Distinct().Count() > 1);
    }

    [Fact]
    public void NaturalCommitCarriesTheSameStateAcrossExitAndApproach()
    {
        TempestGame game = new(invincible: true);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth);
        game.Player.AdvanceExit(-TransitionStarfield.StarCameraDepth);
        Assert.Empty(CaptureStars(new VectorRenderer(game)));

        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        TransitionStarfield stars = Assert.IsType<TransitionStarfield>(
            game.CurrentTransitionStarfield);
        LevelApproach approach = Assert.IsType<LevelApproach>(game.CurrentApproach);
        Assert.Equal(1, approach.ExitedLevel);
        Assert.Same(stars, approach.Starfield);
        Assert.Equal(0, approach.LogicalUpdatesElapsed);
        Assert.NotEmpty(CaptureStars(stars));
        Assert.Single(new VectorRenderer(game).RenderRechargeMessage(
            PresentationMode.ExperimentalPortrait)
            .Where(line => line.Text == "SUPERZAPPER RECHARGE")
            .Select(line => line.Text)
            .Distinct());
    }

    [Fact]
    public void ApproachUsesFiftyFourRomUpdatesAndContinuesWholeCloudDrain()
    {
        TempestGame game = new();
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();
        VectorRenderer renderer = new(game);
        LevelApproach approach = Assert.IsType<LevelApproach>(game.CurrentApproach);
        TransitionStarfield stars = Assert.IsType<TransitionStarfield>(
            game.CurrentTransitionStarfield);
        int firstEmptyTick = -1;
        float previousOffset = approach.DepthOffset;

        for (int tick = 1; tick <= LevelApproach.DurationTicks; tick++)
        {
            game.RunOneStep();
            Assert.InRange(approach.DepthOffset, 0, previousOffset);
            previousOffset = approach.DepthOffset;
            if (stars.IsActive)
                Assert.Equal(tick * LevelApproach.LogicalUpdateCount /
                    LevelApproach.DurationTicks, approach.LogicalUpdatesElapsed);
            else if (firstEmptyTick < 0)
                firstEmptyTick = tick;
        }

        Assert.Equal(LevelApproach.LogicalUpdateCount, approach.LogicalUpdatesElapsed);
        Assert.True(firstEmptyTick >= 1);
        Assert.False(stars.IsActive);
        Assert.Equal(LevelState.Playing, game.State);
        Assert.Null(game.CurrentApproach);
        Assert.Null(game.CurrentTransitionStarfield);
        Assert.Equal(0, renderer.ApproachDepthOffset);
        Assert.Empty(renderer.RenderRechargeMessage(PresentationMode.ExperimentalPortrait));
    }

    [Fact]
    public void RepeatedRenderingConsumesNoGameplayRandomnessAndDoesNotAdvanceState()
    {
        CountingRandom renderedRandom = new();
        CountingRandom controlRandom = new();
        TempestGame rendered = new(random: renderedRandom);
        TempestGame control = new(random: controlRandom);
        rendered.CurrentLevel.State = LevelState.ExitZoom;
        control.CurrentLevel.State = LevelState.ExitZoom;
        rendered.Player.AdvanceExit(Level.Depth - 12);
        control.Player.AdvanceExit(Level.Depth - 12);
        rendered.RunOneStep();
        control.RunOneStep();
        VectorRenderer renderer = new(rendered);

        for (int tick = 0; tick < 20; tick++)
        {
            int calls = renderedRandom.Calls;
            LevelState state = rendered.State;
            int elapsed = rendered.CurrentApproach!.ElapsedTicks;
            for (int frame = 0; frame < 3; frame++)
                CaptureStars(renderer);
            Assert.Equal(calls, renderedRandom.Calls);
            Assert.Equal(state, rendered.State);
            Assert.Equal(elapsed, rendered.CurrentApproach.ElapsedTicks);
            rendered.RunOneStep(new PlayerInput(false, 1, false, false));
            control.RunOneStep(new PlayerInput(false, 1, false, false));
        }

        Assert.Equal(controlRandom.Calls, renderedRandom.Calls);
        Assert.Equal(control.Player.EdgeIndex, rendered.Player.EdgeIndex);
        Assert.Equal(control.Player.EdgePosition, rendered.Player.EdgePosition);
        Assert.NotNull(control.CurrentApproach);
        Assert.NotNull(rendered.CurrentApproach);
        Assert.Equal(control.CurrentApproach.ElapsedTicks,
            rendered.CurrentApproach.ElapsedTicks);
    }

    [Theory]
    [InlineData(16, 17)]
    [InlineData(32, 33)]
    [InlineData(48, 49)]
    [InlineData(64, 65)]
    [InlineData(80, 81)]
    public void SixteenLevelCycleBoundariesReuseOneApproachArchitecture(
        int exitedLevel, int destinationLevel)
    {
        TempestGame game = EnterExitFrom(exitedLevel);
        game.CurrentLevel.State = LevelState.ExitZoom;
        game.Player.AdvanceExit(Level.Depth - 12);
        game.RunOneStep();

        Assert.Equal(destinationLevel, game.CurrentLevel.Configuration.DisplayedLevel);
        Assert.Equal(destinationLevel, game.CurrentTransitionStarfield!.DestinationLevel);
        Assert.NotNull(game.CurrentApproach);
        Assert.Equal(0, game.CurrentApproach.LogicalUpdatesElapsed);
        VectorRenderer renderer = new(game);
        Assert.NotEmpty(CaptureTube(renderer));
        Assert.NotEmpty(CaptureStars(renderer));
    }

    [Fact]
    public void AllSixteenCanonicalShapesUseTheSharedApproachAndBlasterPath()
    {
        TempestGame game = new(invincible: true);
        for (int exitedLevel = 1; exitedLevel <= 16; exitedLevel++)
        {
            game.CurrentLevel.State = LevelState.ExitZoom;
            game.Player.AdvanceExit(Level.Depth - 12);
            game.RunOneStep();
            Assert.Equal(exitedLevel + 1, game.CurrentLevel.Configuration.DisplayedLevel);
            Assert.Equal(LevelState.Approach, game.State);
            Assert.NotNull(game.CurrentTransitionStarfield);
            Assert.NotNull(game.CurrentApproach);

            VectorRenderer renderer = new(game);
            Vector2[] tube = CaptureTube(renderer);
            Assert.All(tube, point =>
            {
                Assert.True(float.IsFinite(point.X));
                Assert.True(float.IsFinite(point.Y));
            });
            renderer.GetPlayerEdge(game.CurrentLevel.Definition.Points,
                out Vector2 playerStart, out Vector2 playerEnd);
            Assert.True(float.IsFinite(playerStart.X));
            Assert.True(float.IsFinite(playerStart.Y));
            Assert.True(float.IsFinite(playerEnd.X));
            Assert.True(float.IsFinite(playerEnd.Y));
            game.RunOneStep(new PlayerInput(false, 1, false, false));
            for (int tick = 1; tick < LevelApproach.DurationTicks; tick++)
                game.RunOneStep();
            Assert.Equal(LevelState.Playing, game.State);
        }
    }

    private static TempestGame EnterExitFrom(int displayedLevel)
    {
        TempestGame game = new(invincible: true);
        for (int level = 1; level < displayedLevel; level++)
        {
            game.CurrentLevel.State = LevelState.ExitZoom;
            game.Player.AdvanceExit(Level.Depth - 12);
            game.RunOneStep();
            for (int tick = 0; tick < LevelApproach.DurationTicks; tick++)
                game.RunOneStep();
        }
        Assert.Equal(displayedLevel, game.CurrentLevel.Configuration.DisplayedLevel);
        return game;
    }

    private static void PopulateAllSlots(TransitionStarfield stars)
    {
        for (int update = 0; update < 40; update++)
            stars.AdvanceLogicalUpdate(recycling: true);
        Assert.All(stars.Depths, depth => Assert.True(depth > 0));
        Assert.Equal(TransitionStarfield.MaximumStars, stars.SubmittedPointCount);
    }

    private static List<(Vector2 Position, Color Color)> CaptureStars(
        TransitionStarfield stars)
    {
        List<(Vector2 Position, Color Color)> points = [];
        stars.Draw((position, color) => points.Add((position, color)));
        return points;
    }

    private static List<(Vector2 Position, Color Color)> CaptureStars(VectorRenderer renderer)
    {
        List<(Vector2 Position, Color Color)> points = [];
        renderer.DrawTransitionStars((position, color) => points.Add((position, color)));
        return points;
    }

    private static Vector2[] CaptureTube(VectorRenderer renderer)
    {
        List<Vector2> points = [];
        renderer.DrawTube((start, end, _) =>
        {
            points.Add(start);
            points.Add(end);
        });
        return points.ToArray();
    }

    private sealed class CountingRandom : Random
    {
        public CountingRandom() : base(29) { }
        public int Calls { get; private set; }
        public override int Next(int minValue, int maxValue)
        {
            Calls++;
            return base.Next(minValue, maxValue);
        }
    }
}
