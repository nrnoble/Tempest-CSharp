using System.Numerics;
using Tempest.Game;
using Tempest.Game.Levels;
using Tempest.Game.Rendering;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class ExitZoomPresentationProgressTests
{
	private const float ExitStartDepth = 400;
	private const float ExitCompletionDepth = 10;

	[Fact]
	public void SharedProgressHasValidDeterministicEndpointsAndMonotonicAcceleration()
	{
		ExitZoomPresentationSample start =
			ExitZoomPresentationProgress.FromPlayerDepth(ExitStartDepth);
		ExitZoomPresentationSample end =
			ExitZoomPresentationProgress.FromPlayerDepth(ExitCompletionDepth);

		Assert.Equal(0, start.NormalizedProgress);
		Assert.Equal(0, start.AcceleratedProgress);
		Assert.Equal(400, start.PlayerDepth);
		Assert.Equal(70, start.ProjectionK);
		Assert.Equal(5, start.ProjectionZOffset);
		Assert.Equal(1, end.NormalizedProgress);
		Assert.Equal(1, end.AcceleratedProgress);
		Assert.Equal(10, end.PlayerDepth);
		Assert.Equal(442, end.ProjectionK);
		Assert.Equal(-41, end.ProjectionZOffset);

		ExitZoomPresentationSample previous = start;
		for (int step = 1; step <= 390; step++)
		{
			ExitZoomPresentationSample current =
				ExitZoomPresentationProgress.FromPlayerDepth(ExitStartDepth - step);
			Assert.True(current.NormalizedProgress > previous.NormalizedProgress);
			Assert.True(current.AcceleratedProgress > previous.AcceleratedProgress);
			Assert.True(current.PlayerDepth < previous.PlayerDepth);
			Assert.True(current.ProjectionK >= previous.ProjectionK);
			Assert.True(current.ProjectionZOffset <= previous.ProjectionZOffset);
			AssertSampleFinite(current);
			previous = current;
		}
	}

	[Theory]
	[InlineData(142.52f)]
	[InlineData(142.50f)]
	public void CameraPhaseBoundaryHasNoProjectionDiscontinuity(float playerDepth)
	{
		ExitZoomPresentationSample before =
			ExitZoomPresentationProgress.FromPlayerDepth(playerDepth + .001f);
		ExitZoomPresentationSample after =
			ExitZoomPresentationProgress.FromPlayerDepth(playerDepth - .001f);

		Assert.InRange(MathF.Abs(after.ProjectionK - before.ProjectionK), 0, .01f);
		Assert.InRange(
			MathF.Abs(after.ProjectionZOffset - before.ProjectionZOffset), 0, .01f);
	}

	[Fact]
	public void ProductionUpdateUsesOneSampleForCameraAndBlasterPresentation()
	{
		PreserveProjection(() =>
		{
			Projection.K = 70;
			Projection.ZOffset = 5;
			TempestGame game = new(startingProductionLevel: 12, random: new Random(1));
			game.CurrentLevel.State = LevelState.ExitZoom;
			VectorRenderer renderer = new(game, atariPresentationEnabled: true);

			float[] physicalDepths = [400, 397, 331, 171, 11];
			foreach (float depth in physicalDepths)
			{
				SetPlayerDepth(game, depth);
				ExitZoomPresentationSample sample =
					ExitZoomPresentationProgress.FromPlayerDepth(depth);
				Projection.K = sample.ProjectionK;
				Projection.ZOffset = sample.ProjectionZOffset;

				Assert.Equal(
					game.CurrentLevel.Configuration.Position +
					game.CurrentLevel.Configuration.Depth - sample.PlayerDepth,
					renderer.PlayerProjectedDepth);
				Assert.Equal(sample.ProjectionK, Projection.K);
				Assert.Equal(sample.ProjectionZOffset, Projection.ZOffset);
				AssertPlayerLinesFinite(renderer, game.CurrentLevel.Definition.Points);
			}
		});
	}

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(3)]
	[InlineData(4)]
	[InlineData(5)]
	[InlineData(6)]
	[InlineData(7)]
	[InlineData(8)]
	[InlineData(9)]
	[InlineData(10)]
	[InlineData(11)]
	[InlineData(12)]
	[InlineData(13)]
	[InlineData(14)]
	[InlineData(15)]
	[InlineData(16)]
	public void EveryCanonicalShapeHasFiniteRegisteredCandidateTrajectory(int displayedLevel)
	{
		PreserveProjection(() =>
		{
			TempestGame game = new(
				startingProductionLevel: displayedLevel, random: new Random(1));
			Assert.Equal(
				displayedLevel,
				RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(displayedLevel));
			game.CurrentLevel.State = LevelState.ExitZoom;
			VectorRenderer renderer = new(game, atariPresentationEnabled: true);

			foreach (float depth in new[] { 400f, 331f, 250f, 171f, 50f, 11f })
			{
				SetPlayerDepth(game, depth);
				ExitZoomPresentationSample sample =
					ExitZoomPresentationProgress.FromPlayerDepth(depth);
				Projection.K = sample.ProjectionK;
				Projection.ZOffset = sample.ProjectionZOffset;

				AssertTubeLinesFinite(renderer);
				AssertPlayerLinesFinite(renderer, game.CurrentLevel.Definition.Points);
				AssertSampleFinite(sample);
			}
		});
	}

	[Theory]
	[InlineData(5)]
	[InlineData(8)]
	[InlineData(9)]
	public void AcceptedFocalControlsRetainOnsetAndStableOpeningRegistration(int displayedLevel)
	{
		PreserveProjection(() =>
		{
			TempestGame game = new(
				startingProductionLevel: displayedLevel, random: new Random(1));
			VectorRenderer playingRenderer = new(game, atariPresentationEnabled: true);
			TubeLine[] playing = CaptureTube(playingRenderer);

			game.CurrentLevel.State = LevelState.ExitZoom;
			VectorRenderer candidate = new(game, atariPresentationEnabled: true);
			TubeLine[] onset = CaptureTube(candidate);
			AssertTubeEqual(playing, onset);

			for (int tick = 1; tick <= 123; tick++)
			{
				float physicalDepth = GetLegacyExitState(tick).PlayerDepth;
				SetPlayerDepth(game, physicalDepth);
				ExitZoomPresentationSample sample =
					ExitZoomPresentationProgress.FromPlayerDepth(physicalDepth);
				Projection.K = sample.ProjectionK;
				Projection.ZOffset = sample.ProjectionZOffset;
				TubeLine[] current = CaptureTube(candidate);
				AssertNear(GetOpening(game.CurrentLevel.Definition, onset),
					GetOpening(game.CurrentLevel.Definition, current), .01f);
				AssertTubeLinesFinite(current);
			}
		});
	}

	[Theory]
	[InlineData(12)]
	[InlineData(13)]
	[InlineData(14)]
	public void PrimaryTargetsHaveMeaningfulCandidateBaselineSeparation(int displayedLevel)
	{
		PreserveProjection(() =>
		{
			TempestGame game = new(
				startingProductionLevel: displayedLevel, random: new Random(1));
			game.CurrentLevel.State = LevelState.ExitZoom;
			VectorRenderer candidate = new(game, atariPresentationEnabled: true);

			foreach (int tick in new[] { 0, 23, 63, 123 })
			{
				LegacyExitState baseline = GetLegacyExitState(tick);
				ExitZoomPresentationSample presentation =
					ExitZoomPresentationProgress.FromPlayerDepth(baseline.PlayerDepth);
				SetPlayerDepth(game, baseline.PlayerDepth);
				Projection.K = presentation.ProjectionK;
				Projection.ZOffset = presentation.ProjectionZOffset;

				float baselineProjectedDepth =
					50 + Level.Depth - baseline.PlayerDepth;
				float candidateProjectedDepth = rendererDepth(candidate);
				Assert.True(float.IsFinite(candidateProjectedDepth));
				if (tick == 0)
				{
					Assert.Equal(baseline.ProjectedDepth, candidateProjectedDepth);
					Assert.Equal(baseline.ProjectionK, Projection.K);
					Assert.Equal(baseline.ProjectionZOffset, Projection.ZOffset);
				}
				else
				{
					Assert.NotEqual(baselineProjectedDepth, candidateProjectedDepth);
					if (tick > 23)
						Assert.NotEqual(baseline.ProjectionK, presentation.ProjectionK);
				}
				AssertPlayerLinesFinite(candidate, game.CurrentLevel.Definition.Points);
			}
		});

		static float rendererDepth(VectorRenderer renderer) =>
			renderer.PlayerProjectedDepth;
	}

	[Fact]
	public void OrdinaryPlayingProjectionDoesNotUseExitProgress()
	{
		PreserveProjection(() =>
		{
			Projection.K = 70;
			Projection.ZOffset = 5;
			TempestGame game = new(startingProductionLevel: 13, random: new Random(1));
			VectorRenderer renderer = new(game, atariPresentationEnabled: true);
			TubeLine[] before = CaptureTube(renderer);

			TubeLine[] after = CaptureTube(renderer);
			AssertTubeEqual(before, after);
			Assert.Equal(
				game.CurrentLevel.Configuration.Position, renderer.PlayerProjectedDepth);
		});
	}

	private static void SetPlayerDepth(TempestGame game, float depth)
	{
		game.Player.ResetDepth();
		if (depth < Level.Depth)
			game.Player.AdvanceExit(Level.Depth - depth);
	}

	private static LegacyExitState GetLegacyExitState(int tickCount)
	{
		float playerDepth = ExitStartDepth;
		float k = 70;
		float zOffset = 5;
		for (int tick = 0; tick < tickCount; tick++)
		{
			if (zOffset >= -40)
			{
				zOffset -= 2;
				playerDepth = MathF.Max(0, playerDepth - 3);
			}
			else
			{
				k += 2;
				if (k > 100)
					k += 2;
				playerDepth = MathF.Max(0, playerDepth - 3.2f);
			}
		}

		return new(playerDepth, k, zOffset, 50 + Level.Depth - playerDepth);
	}

	private static void AssertPlayerLinesFinite(
		VectorRenderer renderer, IReadOnlyList<Vector2> points)
	{
		int lineCount = 0;
		renderer.DrawPlayer(points, (start, end, _) =>
		{
			AssertFinite(start);
			AssertFinite(end);
			lineCount++;
		});
		Assert.Equal(6, lineCount);
	}

	private static void AssertTubeLinesFinite(VectorRenderer renderer)
	{
		foreach (TubeLine line in CaptureTube(renderer))
			AssertFinite(line);
	}

	private static void AssertTubeLinesFinite(IReadOnlyList<TubeLine> lines)
	{
		foreach (TubeLine line in lines)
			AssertFinite(line);
	}

	private static TubeLine[] CaptureTube(VectorRenderer renderer)
	{
		List<TubeLine> lines = [];
		renderer.DrawTube((start, end, _) => lines.Add(new TubeLine(start, end)));
		return lines.ToArray();
	}

	private static Vector2 GetOpening(
		LevelDefinition definition, IReadOnlyList<TubeLine> lines)
	{
		int count = definition.Points.Count;
		Vector2[] far = lines.Take(count).Select(line => line.End).ToArray();
		if (definition.Continuous)
		{
			Vector2 sum = Vector2.Zero;
			foreach (Vector2 point in far)
				sum += point;
			return sum / far.Length;
		}

		return FindRailConvergence(lines, count);
	}

	private static Vector2 FindRailConvergence(
		IReadOnlyList<TubeLine> lines, int count)
	{
		double a00 = 0;
		double a01 = 0;
		double a11 = 0;
		double b0 = 0;
		double b1 = 0;
		for (int index = 0; index < count; index++)
		{
			Vector2 direction = lines[index].End - lines[index].Start;
			float length = direction.Length();
			double normalX = -direction.Y / length;
			double normalY = direction.X / length;
			double distance = normalX * lines[index].Start.X +
				normalY * lines[index].Start.Y;
			a00 += normalX * normalX;
			a01 += normalX * normalY;
			a11 += normalY * normalY;
			b0 += normalX * distance;
			b1 += normalY * distance;
		}

		double determinant = a00 * a11 - a01 * a01;
		return new Vector2(
			(float)((b0 * a11 - b1 * a01) / determinant),
			(float)((a00 * b1 - a01 * b0) / determinant));
	}

	private static void AssertTubeEqual(
		IReadOnlyList<TubeLine> expected, IReadOnlyList<TubeLine> actual)
	{
		Assert.Equal(expected.Count, actual.Count);
		for (int index = 0; index < expected.Count; index++)
		{
			AssertNear(expected[index].Start, actual[index].Start);
			AssertNear(expected[index].End, actual[index].End);
		}
	}

	private static void AssertSampleFinite(ExitZoomPresentationSample sample)
	{
		Assert.True(float.IsFinite(sample.NormalizedProgress));
		Assert.True(float.IsFinite(sample.AcceleratedProgress));
		Assert.True(float.IsFinite(sample.PlayerDepth));
		Assert.True(float.IsFinite(sample.ProjectionK));
		Assert.True(float.IsFinite(sample.ProjectionZOffset));
	}

	private static void AssertFinite(Vector2 point)
	{
		Assert.True(float.IsFinite(point.X));
		Assert.True(float.IsFinite(point.Y));
	}

	private static void AssertFinite(TubeLine line)
	{
		AssertFinite(line.Start);
		AssertFinite(line.End);
	}

	private static void AssertNear(Vector2 expected, Vector2 actual, float tolerance = .001f) =>
		Assert.InRange(Vector2.Distance(expected, actual), 0, tolerance);

	private static void PreserveProjection(Action action)
	{
		float originalK = Projection.K;
		float originalZOffset = Projection.ZOffset;
		float originalPerspective = Projection.PortraitPerspective;
		try
		{
			Projection.PortraitPerspective = Projection.PortraitPerspectiveDefault;
			action();
		}
		finally
		{
			Projection.K = originalK;
			Projection.ZOffset = originalZOffset;
			Projection.PortraitPerspective = originalPerspective;
		}
	}

	private readonly record struct TubeLine(Vector2 Start, Vector2 End);
	private readonly record struct LegacyExitState(
		float PlayerDepth,
		float ProjectionK,
		float ProjectionZOffset,
		float ProjectedDepth);
}
