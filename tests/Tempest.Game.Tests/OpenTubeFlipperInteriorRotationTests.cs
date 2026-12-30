using System.Numerics;
using System.Reflection;
using Tempest.Game;
using Tempest.Game.Gameplay;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class OpenTubeFlipperInteriorRotationTests
{
    private static readonly float[] EndpointProgress =
        [0.25f, 0.5f, 0.75f, 0.999f];

    [Theory]
    [InlineData(9, 5, 4, 1, 90)]
    [InlineData(9, 4, 5, -1, 90)]
    [InlineData(10, 5, 4, 1, 159.259244f)]
    [InlineData(10, 4, 5, -1, 159.259244f)]
    public void LevelNineAndTenUseTheImplicitInteriorArcInBothDirections(
        int displayedLevel, int sourceLane, int destinationLane, int direction,
        float expectedSweep)
    {
        Level level = new(LevelProgression.GetProductionLevel(displayedLevel)!);
        DirectedLaneTransition transition =
            level.CalculateDirectedLaneTransition(sourceLane, destinationLane, direction);
        float expectedSpatialSweep = direction > 0 ? -expectedSweep : expectedSweep;

        Assert.Equal(expectedSweep, transition.SweepMagnitudeDegrees, 3);
        Assert.Equal(expectedSpatialSweep, transition.SignedSweepDegrees, 3);
        Assert.Equal(expectedSpatialSweep, transition.SpatialSweepDegrees, 3);
        Assert.Equal(5, transition.HingeVertex);

        foreach (float progress in EndpointProgress)
        {
            (Vector2 expectedStart, Vector2 expectedEnd) =
                CalculateExpectedEndpoints(level, transition, progress, expectedSpatialSweep);
            (Vector2 actualStart, Vector2 actualEnd) =
                level.CalculateFlipperPivotEndpoints(transition, progress);

            AssertClose(expectedStart, actualStart);
            AssertClose(expectedEnd, actualEnd);
        }

        Vector2 destination = transition.HingeIsStart
            ? level.CalculateFlipperPivotEndpoints(transition, 1).End
            : level.CalculateFlipperPivotEndpoints(transition, 1).Start;
        Vector2 justBefore = transition.HingeIsStart
            ? level.CalculateFlipperPivotEndpoints(transition, 0.999f).End
            : level.CalculateFlipperPivotEndpoints(transition, 0.999f).Start;
        Assert.InRange(Vector2.Distance(justBefore, destination), 0.01f, 1);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    public void EveryLegalLevelNineAndTenTransitionIsInteriorAndContinuous(
        int displayedLevel)
    {
        Level level = new(LevelProgression.GetProductionLevel(displayedLevel)!);
        Assert.Equal(-1, level.ClockwiseLaneIndexDelta);

        for (int sourceLane = 0; sourceLane < level.PlayableLaneCount; sourceLane++)
        {
            foreach (int direction in new[] { -1, 1 })
            {
                int laneDelta = direction > 0 ? -1 : 1;
                if (!level.TryGetAdjacentLane(sourceLane, laneDelta, out int destinationLane))
                    continue;

                DirectedLaneTransition transition =
                    level.CalculateDirectedLaneTransition(sourceLane, destinationLane, direction);
                float expectedSweep = CalculateIndependentInteriorAngle(
                    level.Definition.Points, transition.HingeVertex,
                    level.ClockwiseLaneIndexDelta);
                Assert.Equal(expectedSweep, transition.SweepMagnitudeDegrees, 3);

                foreach (float progress in new[] { 0.001f, 0.25f, 0.5f, 0.75f, 0.999f })
                {
                    (Vector2 start, Vector2 end) =
                        level.CalculateFlipperPivotEndpoints(transition, progress);
                    Vector2 moving = transition.HingeIsStart ? end : start;
                    Assert.True(IsInsideOrOnPolygon(moving, level.Definition.Points),
                        $"Level {displayedLevel} {sourceLane}->{destinationLane} direction " +
                        $"{direction} left the implicit tube interior at {progress}.");
                }

                AssertEndpointContinuity(level, transition);
            }
        }
    }

    [Theory]
    [InlineData(9, 1)]
    [InlineData(9, -1)]
    [InlineData(10, 1)]
    [InlineData(10, -1)]
    public void BelowRimAndRimRenderingUseTheCompleteInteriorRotatedFlipper(
        int displayedLevel, int direction)
    {
        int sourceLane = 5;
        int destinationLane = direction > 0 ? 4 : 6;
        foreach (float height in new[] { 180f, Level.Depth })
        {
            TempestGame game = new(startingProductionLevel: displayedLevel);
            Level level = game.CurrentLevel;
            Flipper flipper = Flipper.CreateTankerCargo(
                level,
                new TankerCargoSpawn(sourceLane, destinationLane, direction, height),
                cargoUnitId: 100);
            SetPrivateProperty(flipper, nameof(Flipper.TurnAngle), flipper.TotalTurnAngle * 0.5f);
            AddFlipper(game, flipper);

            DirectedLaneTransition transition = flipper.ActiveTransition!.Value;
            (Vector2 modelStart, Vector2 modelEnd) =
                level.CalculateFlipperPivotEndpoints(transition, 0.5f);
            float depth = level.Configuration.Position + level.Configuration.Depth - height;
            Vector2 expectedStart = Project(level, modelStart, depth);
            Vector2 expectedEnd = Project(level, modelEnd, depth);

            VectorRenderer renderer = new(game);
            List<(Vector2 Start, Vector2 End)> lines = [];
            renderer.DrawFlippers((start, end) => lines.Add((start, end)));

            Assert.Equal(6, lines.Count);
            Assert.Equal((expectedStart, expectedEnd), renderer.ProjectFlipperEndpoints(flipper));
            AssertRenderedBowTie(lines, expectedStart, expectedEnd, depth);
        }
    }

    [Theory]
    [InlineData(9, 180, 1)]
    [InlineData(9, 400, 1)]
    [InlineData(9, 180, -1)]
    [InlineData(9, 400, -1)]
    [InlineData(10, 180, 1)]
    [InlineData(10, 400, 1)]
    [InlineData(10, 180, -1)]
    [InlineData(10, 400, -1)]
    public void InteriorCorrectionPreservesBelowRimAndRimTurnRates(
        int displayedLevel, float height, int direction)
    {
        Level level = new(LevelProgression.GetProductionLevel(displayedLevel)!);
        int sourceLane = 5;
        int destinationLane = direction > 0 ? 4 : 6;
        Flipper flipper = Flipper.CreateTankerCargo(
            level,
            new TankerCargoSpawn(sourceLane, destinationLane, direction, height),
            cargoUnitId: 100);

        flipper.Update(level, playerEdge: 0);

        float expectedIncrement = height < Level.Depth
            ? level.Configuration.Flipper.TurnSpeedDegrees
            : (float)level.RimTurnSpeedDegrees;
        Assert.Equal(expectedIncrement, flipper.TurnAngle);
    }

    [Theory]
    [InlineData(8, 7, 6, 1, 110.556045f)]
    [InlineData(11, 5, 4, 1, 180f)]
    [InlineData(14, 5, 4, 1, 144.782407f)]
    [InlineData(15, 6, 5, 1, 91.545066f)]
    public void RepresentativeOpenTubesRetainEndpointContinuityOnTheirInteriorArc(
        int displayedLevel, int sourceLane, int destinationLane, int direction,
        float expectedSweep)
    {
        Level level = new(LevelProgression.GetProductionLevel(displayedLevel)!);
        DirectedLaneTransition transition =
            level.CalculateDirectedLaneTransition(sourceLane, destinationLane, direction);

        Assert.Equal(expectedSweep, transition.SweepMagnitudeDegrees, 3);
        AssertEndpointContinuity(level, transition);
        foreach (float progress in EndpointProgress)
        {
            (Vector2 start, Vector2 end) =
                level.CalculateFlipperPivotEndpoints(transition, progress);
            AssertFinite(start);
            AssertFinite(end);
            Assert.True(Vector2.DistanceSquared(start, end) > 0);
        }
    }

    [Theory]
    [InlineData(12, 5, 4, 1, 116.3822106f)]
    [InlineData(16, 7, 8, -1, 180f)]
    public void ClosedTubeTransitionSnapshotsRemainUnchanged(
        int displayedLevel, int sourceLane, int destinationLane, int direction,
        float expectedSweep)
    {
        Level level = new(LevelProgression.GetProductionLevel(displayedLevel)!);
        DirectedLaneTransition transition =
            level.CalculateDirectedLaneTransition(sourceLane, destinationLane, direction);

        Assert.True(level.Continuous);
        Assert.Equal(expectedSweep, transition.SweepMagnitudeDegrees, 3);
        AssertEndpointContinuity(level, transition);
    }

    private static (Vector2 Start, Vector2 End) CalculateExpectedEndpoints(
        Level level, DirectedLaneTransition transition, float progress,
        float spatialSweepDegrees)
    {
        IReadOnlyList<Vector2> points = level.Definition.Points;
        if (progress == 0)
            return (points[transition.SourceLane], points[level.NextEdge(transition.SourceLane)]);
        if (progress == 1)
        {
            Vector2 destination = points[transition.DestinationFreeVertex];
            return transition.HingeIsStart
                ? (points[transition.HingeVertex], destination)
                : (destination, points[transition.HingeVertex]);
        }

        Vector2 pivot = points[transition.HingeVertex];
        Vector2 sourceVector = points[transition.SourceFreeVertex] - pivot;
        Vector2 destinationVector = points[transition.DestinationFreeVertex] - pivot;
        float angle = spatialSweepDegrees * progress * MathF.PI / 180;
        Vector2 rotated = new(
            sourceVector.X * MathF.Cos(angle) - sourceVector.Y * MathF.Sin(angle),
            sourceVector.X * MathF.Sin(angle) + sourceVector.Y * MathF.Cos(angle));
        float radius = sourceVector.Length() +
            (destinationVector.Length() - sourceVector.Length()) * progress;
        Vector2 moving = pivot + Vector2.Normalize(rotated) * radius;
        return transition.HingeIsStart ? (pivot, moving) : (moving, pivot);
    }

    private static void AssertEndpointContinuity(
        Level level, DirectedLaneTransition transition)
    {
        IReadOnlyList<Vector2> points = level.Definition.Points;
        (Vector2 sourceStart, Vector2 sourceEnd) =
            level.CalculateFlipperPivotEndpoints(transition, 0);
        (Vector2 destinationStart, Vector2 destinationEnd) =
            level.CalculateFlipperPivotEndpoints(transition, 1);
        Assert.Equal(points[transition.SourceLane], sourceStart);
        Assert.Equal(points[level.NextEdge(transition.SourceLane)], sourceEnd);
        Assert.Equal(points[transition.DestinationLane], destinationStart);
        Assert.Equal(points[level.NextEdge(transition.DestinationLane)], destinationEnd);

        (Vector2 nearSourceStart, Vector2 nearSourceEnd) =
            level.CalculateFlipperPivotEndpoints(transition, 0.001f);
        (Vector2 nearDestinationStart, Vector2 nearDestinationEnd) =
            level.CalculateFlipperPivotEndpoints(transition, 0.999f);
        Vector2 nearSourceMoving =
            transition.HingeIsStart ? nearSourceEnd : nearSourceStart;
        Vector2 nearDestinationMoving =
            transition.HingeIsStart ? nearDestinationEnd : nearDestinationStart;
        Vector2 nearSourceFixed =
            transition.HingeIsStart ? nearSourceStart : nearSourceEnd;
        Vector2 nearDestinationFixed =
            transition.HingeIsStart ? nearDestinationStart : nearDestinationEnd;
        Assert.InRange(Vector2.Distance(
            points[transition.SourceFreeVertex], nearSourceMoving), 0, 1);
        Assert.InRange(Vector2.Distance(
            points[transition.DestinationFreeVertex], nearDestinationMoving), 0, 1);
        Assert.Equal(points[transition.HingeVertex], nearSourceFixed);
        Assert.Equal(points[transition.HingeVertex], nearDestinationFixed);
    }

    private static float CalculateIndependentInteriorAngle(
        IReadOnlyList<Vector2> points, int hinge, int windingSign)
    {
        Vector2 incoming = points[hinge] - points[hinge - 1];
        Vector2 outgoing = points[hinge + 1] - points[hinge];
        float signedTurn = MathF.Atan2(
            incoming.X * outgoing.Y - incoming.Y * outgoing.X,
            Vector2.Dot(incoming, outgoing)) * 180 / MathF.PI;
        return 180 - windingSign * signedTurn;
    }

    private static void AssertRenderedBowTie(
        IReadOnlyList<(Vector2 Start, Vector2 End)> lines,
        Vector2 p1, Vector2 p2, float depth)
    {
        float dx = p2.X - p1.X;
        float dy = p2.Y - p1.Y;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        float height = 20 / ((depth + Projection.ZOffset) / Projection.K);
        Vector2 normal = new(-dy / length * height, dx / length * height);
        Vector2 point2 = new(p2.X - dx * 0.3f - normal.X / 2,
            p2.Y - dy * 0.3f - normal.Y / 2);
        Vector2 point3 = new(p2.X - dx * 0.1f - normal.X,
            p2.Y - dy * 0.1f - normal.Y);
        Vector2 point5 = new(p2.X - dx * 0.9f - normal.X,
            p2.Y - dy * 0.9f - normal.Y);
        Vector2 point6 = new(p2.X - dx * 0.7f - normal.X / 2,
            p2.Y - dy * 0.7f - normal.Y / 2);

        AssertClose((p1, point3), lines[0]);
        AssertClose((point5, p2), lines[1]);
        AssertClose((point6, point5), lines[2]);
        AssertClose((point2, point3), lines[3]);
        AssertClose((point6, p1), lines[4]);
        AssertClose((point2, p2), lines[5]);
    }

    private static Vector2 Project(Level level, Vector2 point, float depth) =>
        Projection.Project(
            point.X, point.Y, depth,
            level.Definition.CenterY, level.Definition.YOffset);

    private static void AddFlipper(TempestGame game, Flipper flipper)
    {
        FieldInfo field = typeof(TempestGame).GetField(
            "flippers", BindingFlags.Instance | BindingFlags.NonPublic)!;
        ((List<Flipper>)field.GetValue(game)!).Add(flipper);
    }

    private static void SetPrivateProperty(Flipper flipper, string propertyName, float value)
    {
        PropertyInfo property = typeof(Flipper).GetProperty(
            propertyName, BindingFlags.Instance | BindingFlags.Public)!;
        property.SetValue(flipper, value);
    }

    private static bool IsInsideOrOnPolygon(
        Vector2 point, IReadOnlyList<Vector2> polygon)
    {
        bool inside = false;
        for (int current = 0, previous = polygon.Count - 1;
             current < polygon.Count;
             previous = current++)
        {
            Vector2 start = polygon[previous];
            Vector2 end = polygon[current];
            Vector2 segment = end - start;
            Vector2 offset = point - start;
            if (MathF.Abs(segment.X * offset.Y - segment.Y * offset.X) < 0.001f &&
                Vector2.Dot(offset, point - end) <= 0)
                return true;

            if ((start.Y > point.Y) != (end.Y > point.Y) &&
                point.X < (end.X - start.X) * (point.Y - start.Y) /
                (end.Y - start.Y) + start.X)
                inside = !inside;
        }

        return inside;
    }

    private static void AssertClose(Vector2 expected, Vector2 actual) =>
        Assert.InRange(Vector2.Distance(expected, actual), 0, 0.01f);

    private static void AssertClose(
        (Vector2 Start, Vector2 End) expected,
        (Vector2 Start, Vector2 End) actual)
    {
        AssertClose(expected.Start, actual.Start);
        AssertClose(expected.End, actual.End);
    }

    private static void AssertFinite(Vector2 point)
    {
        Assert.True(float.IsFinite(point.X));
        Assert.True(float.IsFinite(point.Y));
    }
}
