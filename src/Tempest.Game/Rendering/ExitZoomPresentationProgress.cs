using Tempest.Game.Levels;

namespace Tempest.Game.Rendering;

internal readonly record struct ExitZoomPresentationSample(
	float NormalizedProgress,
	float AcceleratedProgress,
	float PlayerDepth,
	float ProjectionK,
	float ProjectionZOffset);

// ROM-backed exit travel uses one accelerating zoom speed for player depth and global projection
// depth. This project translation retains the accepted simulation duration and host coordinates
// while normalizing that coordinated acceleration into presentation-only output.
internal static class ExitZoomPresentationProgress
{
	private const float CompletionPlayerDepth = 10;
	private const float FinalProjectionK = 442;
	private const float FinalProjectionZOffset = -41;
	// PROJECT TRANSLATION: split the existing ZOffset/K presentation sequence at the midpoint of
	// the shared accelerated progress so both camera phases consume the same exit clock.
	private const float CameraPhaseBoundary = .5f;

	// The ROM starts zoom speed at $0200 and adds $50 per update for these shared-level ranges.
	// Normalizing the cumulative fixed-step curve preserves an accelerating shape without copying
	// the 6502 timing or changing C# exit duration.
	private const float AccelerationRatio = 2.5f;

	public static ExitZoomPresentationSample FromPlayerDepth(float playerDepth)
	{
		if (!float.IsFinite(playerDepth))
			throw new ArgumentOutOfRangeException(
				nameof(playerDepth), "ExitZoom player depth must be finite.");
		float normalizedProgress = Math.Clamp(
			(Level.Depth - playerDepth) / (Level.Depth - CompletionPlayerDepth), 0, 1);
		float acceleratedProgress = Accelerate(normalizedProgress);

		float projectionK;
		float projectionZOffset;
		if (acceleratedProgress <= CameraPhaseBoundary)
		{
			projectionK = Projection.PortraitPerspectiveBaselineK;
			float zPhaseProgress = acceleratedProgress / CameraPhaseBoundary;
			projectionZOffset =
				Projection.PortraitPerspectiveBaselineZOffset +
				(FinalProjectionZOffset - Projection.PortraitPerspectiveBaselineZOffset) *
				zPhaseProgress;
		}
		else
		{
			projectionZOffset = FinalProjectionZOffset;
			float kPhaseProgress =
				(acceleratedProgress - CameraPhaseBoundary) / (1 - CameraPhaseBoundary);
			projectionK =
				Projection.PortraitPerspectiveBaselineK +
				(FinalProjectionK - Projection.PortraitPerspectiveBaselineK) *
				kPhaseProgress;
		}

		float presentationPlayerDepth =
			Level.Depth - (Level.Depth - CompletionPlayerDepth) * acceleratedProgress;
		return new(
			normalizedProgress,
			acceleratedProgress,
			presentationPlayerDepth,
			projectionK,
			projectionZOffset);
	}

	private static float Accelerate(float progress) =>
		(progress + AccelerationRatio * progress * progress) /
		(1 + AccelerationRatio);
}
