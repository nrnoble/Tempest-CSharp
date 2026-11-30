using System.Numerics;
using Tempest.Game.Levels;

namespace Tempest.Game.Rendering;

public readonly record struct AtariModelFrameMapping
{
	public float XUnitsPerAtariUnit { get; }
	public float YUnitsPerAtariUnit { get; }
	public float XReference { get; }
	public float YReference { get; }
	public int XOrientation { get; }
	public int YOrientation { get; }

	public AtariModelFrameMapping(
		float xUnitsPerAtariUnit,
		float yUnitsPerAtariUnit,
		float xReference,
		float yReference,
		int xOrientation,
		int yOrientation)
	{
		ValidateScale(xUnitsPerAtariUnit, nameof(xUnitsPerAtariUnit));
		ValidateScale(yUnitsPerAtariUnit, nameof(yUnitsPerAtariUnit));
		ValidateReference(xReference, nameof(xReference));
		ValidateReference(yReference, nameof(yReference));
		ValidateOrientation(xOrientation, nameof(xOrientation));
		ValidateOrientation(yOrientation, nameof(yOrientation));

		XUnitsPerAtariUnit = xUnitsPerAtariUnit;
		YUnitsPerAtariUnit = yUnitsPerAtariUnit;
		XReference = xReference;
		YReference = yReference;
		XOrientation = xOrientation;
		YOrientation = yOrientation;
	}

	internal void Validate()
	{
		ValidateScale(XUnitsPerAtariUnit, nameof(XUnitsPerAtariUnit));
		ValidateScale(YUnitsPerAtariUnit, nameof(YUnitsPerAtariUnit));
		ValidateReference(XReference, nameof(XReference));
		ValidateReference(YReference, nameof(YReference));
		ValidateOrientation(XOrientation, nameof(XOrientation));
		ValidateOrientation(YOrientation, nameof(YOrientation));
	}

	private static void ValidateScale(float scale, string parameterName)
	{
		if (!float.IsFinite(scale) || scale <= 0)
			throw new ArgumentOutOfRangeException(parameterName,
				"Model-frame scales must be positive and finite.");
	}

	private static void ValidateReference(float reference, string parameterName)
	{
		if (!float.IsFinite(reference))
			throw new ArgumentOutOfRangeException(parameterName,
				"Model-frame references must be finite.");
	}

	private static void ValidateOrientation(int orientation, string parameterName)
	{
		if (orientation is not (1 or -1))
			throw new ArgumentOutOfRangeException(parameterName,
				"Model-frame orientations must be +1 or -1.");
	}
}

public readonly record struct AtariPresentationProjection(Vector2 Position, float LocalScale)
{
	public float LocalScaleX { get; init; } = LocalScale;
	public float LocalScaleY { get; init; } = LocalScale;
}

/// <summary>
/// Presentation-only adapter for the opt-in candidate. Levels 1-3 retain the C# reciprocal
/// camera progression; Level 4 uses an approximate independent-axis frame with that same depth
/// progression; Level 6 fits the normalized near rim in its current C# projection; and Levels 7-9
/// use the recovered Atari reciprocal-depth equation. Level 10 projects its own
/// ROM-backed open geometry through the existing raw-shape mapping; the placement remains
/// accepted and frozen. Level 3's signed ROM Y2D is not a C# placement value. Projection never changes
/// model geometry or gameplay state.
/// </summary>
public static class AtariPresentationAdapter
{
	private const float AtariCenter = 128;
	private const float LogicalCenterX = 400;
	// PROJECT TRANSLATION: center Level 8's projected envelope in the portrait playfield below the HUD.
	public const float Level8VerticalPlacement = 212.28139f;
	// PROJECT TRANSLATION: center Level 9's projected envelope in the portrait playfield below the HUD.
	public const float Level9VerticalPlacement = 180.96825f;
	// PROJECT TRANSLATION: center the shared production Level 7 envelope below the portrait HUD.
	public const float Level7VerticalPlacement = 228.99702f;
	public const float DefaultTubeYGain = 1f;
	public const float DefaultTubeDepthYGain = 1f;
	// PROJECT TRANSLATION: Level 10 final screen-space Y offset. Applied after
	// projection so the existing horizontal mapping, scale, and depth response stay unchanged.
	public const float Level10VerticalPlacement = 50;
	// PROJECT TRANSLATION: +122 logical pixels moves Level 1 down about 154 host pixels at 1.26x.
	private const float Level1VerticalPlacement = 122;
	// PROJECT TRANSLATION: +114 nearly centers the unchanged Level 2 tube in the portrait viewport.
	private const float Level2VerticalPlacement = 114;
	// PROJECT VISUAL CALIBRATION FROM AUTHORIZED MAME REFERENCE: first-pass Level 2 vertical aspect.
	public const float Level2VerticalAspectFactor = 1.314f;
	// PROJECT TRANSLATION FOR PRESENTATION COMPOSITION: derived from Level 3's 70/55 near-rim
	// envelope and the portrait camera, centering its complete tube envelope in the 960px viewport.
	private const float Level3VerticalPlacement = 114.29437f;
	// PROJECT TRANSLATION: align Level 4's near-rim model origin with the portrait viewport
	// center used by Levels 2-3; Level 1's accepted origin is approximately 10 host pixels lower.
	private const float Level4VerticalPlacement = 115.20346f;
	// REFERENCE-DERIVED APPROXIMATION: record-03 correspondence only; coefficients are not presentation gains.
	private static readonly AtariModelFrameMapping Level4ModelFrame = new(
		2.081778520f, 2.231150659f, 128f, 121.501111f, 1, 1);
	// PROJECT VISUAL CALIBRATION FROM THE AUTHORIZED MAME REFERENCE: rounded net X/Y
	// extent gains and the Level 5 near-rim placement exception.
	public const float Level5HorizontalPresentationScale = .670f;
	public const float Level5VerticalPresentationScale = .880f;
	public const float Level5VerticalPlacement = 136.4026f;
	// PROJECT TRANSLATION: fit the reconciled C# near rim to MAME's normalized .625 x .6141 extent;
	// these are presentation candidates, not Atari constants or coordinate-correspondence gains.
	public const float Level6HorizontalPresentationScale = .820504f;
	public const float Level6VerticalPresentationScale = 1.012678f;
	// PROJECT TRANSLATION: place the scaled near rim beneath the HUD about its near-origin anchor.
	public const float Level6VerticalPlacement = 177.21448f;

	public static bool HasModelFrameMapping(int displayedLevel)
	{
		if (displayedLevel < 1)
			return false;

		int canonicalOwner =
			RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(displayedLevel);
		// Shape 6 has no scalar model-frame mapping. Its accepted repeated-cycle
		// renderer path uses the separate Level 6 projection while direct Level 6
		// remains on its explicit opt-in path.
		if (canonicalOwner == 6)
			return displayedLevel != canonicalOwner;

		return canonicalOwner == 4 ||
			TryGetModelFrameMappingForCanonicalOwner(canonicalOwner, out _);
	}

	public static AtariPresentationProjection ProjectLevel5(
		float x,
		float y,
		float depth,
		float centerY,
		float yOffset,
		float position,
		float levelDepth,
		float approachDepthOffset,
		float approachVerticalOffset,
		float? projectionK = null,
		float? projectionZOffset = null)
	{
		ValidateLevel5Scale(Level5HorizontalPresentationScale,
			nameof(Level5HorizontalPresentationScale));
		ValidateLevel5Scale(Level5VerticalPresentationScale,
			nameof(Level5VerticalPresentationScale));

		float projectedDepth = depth + approachDepthOffset;
		float nearDepth = position + approachDepthOffset;
		float farDepth = position + levelDepth + approachDepthOffset;
		float projectedYOffset = yOffset + approachVerticalOffset;
		float k = projectionK ?? Projection.K;
		float zOffset = projectionZOffset ?? Projection.ZOffset;
		Vector2 projected = Projection.Project(
			x, y, projectedDepth, centerY, projectedYOffset, nearDepth, farDepth,
			k, zOffset);
		Vector2 nearAnchor = Projection.Project(
			0, 0, nearDepth, centerY, projectedYOffset, nearDepth, farDepth,
			k, zOffset);
		Vector2 presentationAnchor = nearAnchor + new Vector2(0, Level5VerticalPlacement);
		Vector2 displacement = projected - nearAnchor;
		Vector2 positionOnScreen = presentationAnchor + new Vector2(
			displacement.X * Level5HorizontalPresentationScale,
			displacement.Y * Level5VerticalPresentationScale);
		float localScale = k / (projectedDepth + zOffset);
		float localScaleX = localScale * Level5HorizontalPresentationScale;
		float localScaleY = localScale * Level5VerticalPresentationScale;
		EnsureFinite(positionOnScreen.X, "Level 5 screen X");
		EnsureFinite(positionOnScreen.Y, "Level 5 screen Y");
		EnsureFinite(localScale, "Level 5 local scale");
		EnsureFinite(localScaleX, "Level 5 horizontal local scale");
		EnsureFinite(localScaleY, "Level 5 vertical local scale");

		// Screen-aligned artwork uses a uniform scale; tube-oriented glyphs read both axes.
		return new AtariPresentationProjection(positionOnScreen, localScaleY)
		{
			LocalScaleX = localScaleX,
			LocalScaleY = localScaleY
		};
	}

	public static AtariPresentationProjection ProjectLevel6(
		float x,
		float y,
		float depth,
		float centerY,
		float yOffset,
		float position,
		float levelDepth,
		float approachDepthOffset,
		float approachVerticalOffset,
		float? projectionK = null,
		float? projectionZOffset = null)
	{
		ValidateLevel6Scale(Level6HorizontalPresentationScale,
			nameof(Level6HorizontalPresentationScale));
		ValidateLevel6Scale(Level6VerticalPresentationScale,
			nameof(Level6VerticalPresentationScale));

		float projectedDepth = depth + approachDepthOffset;
		float nearDepth = position + approachDepthOffset;
		float farDepth = position + levelDepth + approachDepthOffset;
		float projectedYOffset = yOffset + approachVerticalOffset;
		float k = projectionK ?? Projection.K;
		float zOffset = projectionZOffset ?? Projection.ZOffset;
		Vector2 projected = Projection.Project(
			x, y, projectedDepth, centerY, projectedYOffset, nearDepth, farDepth,
			k, zOffset);
		Vector2 nearAnchor = Projection.Project(
			0, 0, nearDepth, centerY, projectedYOffset, nearDepth, farDepth,
			k, zOffset);
		Vector2 presentationAnchor = nearAnchor + new Vector2(0, Level6VerticalPlacement);
		Vector2 displacement = projected - nearAnchor;
		Vector2 positionOnScreen = presentationAnchor + new Vector2(
			displacement.X * Level6HorizontalPresentationScale,
			displacement.Y * Level6VerticalPresentationScale);
		// Keep screen-oriented artwork uniform; tube-oriented artwork consumes both local axes.
		float localScale = k / (projectedDepth + zOffset);
		float localScaleX = localScale * Level6HorizontalPresentationScale;
		float localScaleY = localScale * Level6VerticalPresentationScale;
		EnsureFinite(positionOnScreen.X, "Level 6 screen X");
		EnsureFinite(positionOnScreen.Y, "Level 6 screen Y");
		EnsureFinite(localScale, "Level 6 local scale");
		EnsureFinite(localScaleX, "Level 6 horizontal local scale");
		EnsureFinite(localScaleY, "Level 6 vertical local scale");

		return new AtariPresentationProjection(positionOnScreen, localScale)
		{
			LocalScaleX = localScaleX,
			LocalScaleY = localScaleY
		};
	}

	public static AtariPresentationProjection Project(
		int displayedLevel,
		float x,
		float y,
		float depth,
		float centerY,
		float yOffset,
		float position,
		float levelDepth,
		float approachDepthOffset,
		float approachVerticalOffset,
		float k,
		float zOffset,
		RomPresentationMetadata metadata,
		float level2VerticalAspectFactor = Level2VerticalAspectFactor,
		float tubeYGain = DefaultTubeYGain,
		float tubeDepthYGain = DefaultTubeDepthYGain)
	{
		ArgumentNullException.ThrowIfNull(metadata);
		int canonicalOwner =
			RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(displayedLevel);
		if (!float.IsFinite(level2VerticalAspectFactor) || level2VerticalAspectFactor <= 0)
			throw new ArgumentOutOfRangeException(nameof(level2VerticalAspectFactor),
				"The Level 2 vertical aspect factor must be positive and finite.");
		if (!float.IsFinite(tubeYGain) || tubeYGain <= 0)
			throw new ArgumentOutOfRangeException(nameof(tubeYGain),
				"The development tube Y gain must be positive and finite.");
		if (!float.IsFinite(tubeDepthYGain))
			throw new ArgumentOutOfRangeException(nameof(tubeDepthYGain),
				"The development tube depth Y gain must be finite.");
		(float unitsPerRawUnit, int yOrientation) = canonicalOwner == 4
			? (1, 1)
			: GetModelFrameMapping(displayedLevel);
		ValidateMetadata(displayedLevel, metadata);
		ValidateFinite(x, nameof(x));
		ValidateFinite(y, nameof(y));
		ValidateFinite(depth, nameof(depth));
		ValidateFinite(centerY, nameof(centerY));
		ValidateFinite(yOffset, nameof(yOffset));
		ValidateFinite(position, nameof(position));
		ValidateFinite(levelDepth, nameof(levelDepth));
		ValidateFinite(approachDepthOffset, nameof(approachDepthOffset));
		ValidateFinite(approachVerticalOffset, nameof(approachVerticalOffset));
		if (!float.IsFinite(unitsPerRawUnit) || unitsPerRawUnit <= 0)
			throw new InvalidOperationException("The Atari model-frame scale must be positive and finite.");
		if (yOrientation is not (1 or -1))
			throw new InvalidOperationException("The Atari model-frame Y orientation must be +1 or -1.");
		if (!float.IsFinite(k) || k <= 0)
			throw new InvalidOperationException("Projection K must be positive and finite.");
		ValidateFinite(zOffset, nameof(zOffset));

		float verticalOffset = yOffset + approachVerticalOffset;
		float zNear = position + approachDepthOffset;
		float zFar = position + levelDepth + approachDepthOffset;
		float z = depth + approachDepthOffset;
		EnsureFinite(verticalOffset, "combined vertical offset");
		EnsureFinite(zNear, "near depth");
		EnsureFinite(zFar, "far depth");
		EnsureFinite(z, "point depth");

		float depthInterval = zFar - zNear;
		EnsureFinite(depthInterval, "depth interval");
		if (depthInterval == 0)
			throw new InvalidOperationException("The Atari presentation depth interval must be non-zero.");
		float nearDenominator = zNear + zOffset;
		EnsureFinite(nearDenominator, "near camera denominator");
		if (nearDenominator == 0)
			throw new InvalidOperationException("The Atari near camera denominator must be non-zero.");

		if (canonicalOwner == 4)
		{
			float denominator = z + zOffset;
			EnsureFinite(denominator, "Level 4 camera denominator");
			if (denominator == 0)
				throw new InvalidOperationException(
					"The Level 4 camera denominator must be non-zero.");
			float depthScale = k / denominator;
			EnsureFinite(depthScale, "Level 4 depth scale");
			if (depthScale == 0)
				throw new InvalidOperationException("The Level 4 depth scale must be non-zero.");

			// The affine fit relates C# coordinates to Atari comparison coordinates. The renderer
			// consumes C# model units, so correspondence coefficients must not become screen gains.
			float level4ScreenX = LogicalCenterX + x * depthScale;
			float level4ScreenY = centerY + (y * tubeYGain + verticalOffset) * depthScale +
				Level4VerticalPlacement;
			float level4LocalScaleY = depthScale * tubeYGain;
			EnsureFinite(level4ScreenX, "Level 4 screen X");
			EnsureFinite(level4ScreenY, "Level 4 screen Y");
			EnsureFinite(level4LocalScaleY, "Level 4 vertical local Jacobian");
			return new AtariPresentationProjection(
				new Vector2(level4ScreenX, level4ScreenY), depthScale)
			{
				LocalScaleY = level4LocalScaleY
			};
		}

		if (metadata.TubeTableIndex == 0)
		{
			// Shape 1 retains the established C# depth progression. Repeated cycle geometry
			// (including Level 17) must use this branch rather than a displayed-level-specific copy.
			float denominator = z + zOffset;
			EnsureFinite(denominator, "Level 1 camera denominator");
			if (denominator == 0)
				throw new InvalidOperationException(
					"The Level 1 camera denominator must be non-zero.");
			float depthScale = denominator / k;
			EnsureFinite(depthScale, "Level 1 depth scale");
			if (depthScale == 0)
				throw new InvalidOperationException("The Level 1 depth scale must be non-zero.");
			float level1LocalScale = 1 / depthScale;
			float level1ScreenX = LogicalCenterX + x / depthScale;
			float level1ScreenY = centerY +
				(tubeYGain * y + verticalOffset) / depthScale +
				Level1VerticalPlacement;
			float level1LocalScaleY = level1LocalScale * tubeYGain;
			EnsureFinite(level1LocalScale, "Level 1 local Jacobian");
			EnsureFinite(level1LocalScaleY, "Level 1 vertical local Jacobian");
			EnsureFinite(level1ScreenX, "Level 1 screen X");
			EnsureFinite(level1ScreenY, "Level 1 screen Y");
			return new AtariPresentationProjection(
				new Vector2(level1ScreenX, level1ScreenY), level1LocalScale)
			{
				LocalScaleY = level1LocalScaleY
			};
		}

		if (canonicalOwner == 2)
		{
			// Preserve Level 2's C# depth and shape; ROM reciprocal depth and signed Y2D would
			// alter the established presentation frame.
			float denominator = z + zOffset;
			EnsureFinite(denominator, "Level 2 camera denominator");
			if (denominator == 0)
				throw new InvalidOperationException(
					"The Level 2 camera denominator must be non-zero.");
			float depthScale = denominator / k;
			EnsureFinite(depthScale, "Level 2 depth scale");
			if (depthScale == 0)
				throw new InvalidOperationException("The Level 2 depth scale must be non-zero.");
			float level2LocalScale = 1 / depthScale;
			float level2ScreenX = LogicalCenterX + x / depthScale;
			float level2ProjectedCenterY = centerY + verticalOffset / depthScale;
			float level2ProjectedY = level2ProjectedCenterY +
				level2VerticalAspectFactor * tubeYGain * y / depthScale;
			// PROJECT TRANSLATION: move the complete Level 2 candidate after projection.
			float level2ScreenY = level2ProjectedY + Level2VerticalPlacement;
			float level2LocalScaleY =
				level2LocalScale * level2VerticalAspectFactor * tubeYGain;
			EnsureFinite(level2LocalScale, "Level 2 local Jacobian");
			EnsureFinite(level2LocalScaleY, "Level 2 vertical local Jacobian");
			EnsureFinite(level2ProjectedCenterY, "Level 2 projected tube center");
			EnsureFinite(level2ScreenX, "Level 2 screen X");
			EnsureFinite(level2ScreenY, "Level 2 screen Y");
			return new AtariPresentationProjection(
				new Vector2(level2ScreenX, level2ScreenY), level2LocalScale)
			{
				LocalScaleY = level2LocalScaleY
			};
		}

		if (canonicalOwner == 3)
		{
			// Preserve the canonical Shape 3 production composition for every repeated cycle.
			// The Atari reciprocal and signed Y2D terms would clip the near rim and reverse
			// its near-to-far center progression for this shape owner.
			float denominator = z + zOffset;
			EnsureFinite(denominator, "Level 3 camera denominator");
			if (denominator == 0)
				throw new InvalidOperationException(
					"The Level 3 camera denominator must be non-zero.");
			float depthScale = denominator / k;
			EnsureFinite(depthScale, "Level 3 depth scale");
			if (depthScale == 0)
				throw new InvalidOperationException("The Level 3 depth scale must be non-zero.");
			float level3LocalScale = 1 / depthScale;
			float level3ScreenX = LogicalCenterX + x / depthScale;
			float level3ScreenY = centerY + (tubeYGain * y + verticalOffset) / depthScale +
				Level3VerticalPlacement;
			float level3LocalScaleY = level3LocalScale * tubeYGain;
			EnsureFinite(level3LocalScale, "Level 3 local Jacobian");
			EnsureFinite(level3LocalScaleY, "Level 3 vertical local Jacobian");
			EnsureFinite(level3ScreenX, "Level 3 screen X");
			EnsureFinite(level3ScreenY, "Level 3 screen Y");
			return new AtariPresentationProjection(
				new Vector2(level3ScreenX, level3ScreenY), level3LocalScale)
			{
				LocalScaleY = level3LocalScaleY
			};
		}

		float normalizedDepth = (z - zNear) / depthInterval;
		EnsureFinite(normalizedDepth, "normalized depth");
		float reciprocalDepth = 16 + 224 * normalizedDepth;
		EnsureFinite(reciprocalDepth, "reciprocal depth");

		float scaleRaw = metadata.ScaleRaw;
		float pointDenominator = reciprocalDepth + scaleRaw;
		EnsureFinite(pointDenominator, "point reciprocal denominator");
		if (pointDenominator == 0)
			throw new InvalidOperationException("The Atari point reciprocal denominator must be non-zero.");
		float logicalScaleNumerator = unitsPerRawUnit * k * (16 + scaleRaw);
		float logicalScaleDenominator = 256 * nearDenominator;
		EnsureFinite(logicalScaleNumerator, "logical scale numerator");
		EnsureFinite(logicalScaleDenominator, "logical scale denominator");
		if (logicalScaleDenominator == 0)
			throw new InvalidOperationException("The Atari logical scale denominator must be non-zero.");
		float logicalScale = logicalScaleNumerator / logicalScaleDenominator;
		EnsureFinite(logicalScale, "logical scale");

		float xRawDelta = x / unitsPerRawUnit;
		float yRawDelta = yOrientation * (tubeYGain * y + verticalOffset) / unitsPerRawUnit +
			AtariCenter - metadata.CameraHeightRaw;
		EnsureFinite(xRawDelta, "raw X displacement");
		EnsureFinite(yRawDelta, "raw Y displacement");

		float yOriginDelta = yOrientation * verticalOffset / unitsPerRawUnit +
			AtariCenter - metadata.CameraHeightRaw;
		EnsureFinite(yOriginDelta, "near-origin Y displacement");
		float yOriginProjection = ReciprocalProjection(yOriginDelta, 16, scaleRaw);
		float baseline = centerY + verticalOffset * k / nearDenominator -
			yOrientation * logicalScale * yOriginProjection;
		EnsureFinite(baseline, "host vertical baseline");

		float screenX = LogicalCenterX +
			logicalScale * ReciprocalProjection(xRawDelta, reciprocalDepth, scaleRaw);
		float screenY = baseline + yOrientation * logicalScale *
			(metadata.ScreenYOffsetSigned +
				ReciprocalProjection(yRawDelta, reciprocalDepth, scaleRaw));
		if (tubeDepthYGain != DefaultTubeDepthYGain)
		{
			double drift;
			if (canonicalOwner == 16)
			{
				// PROJECT TRANSLATION: Level 16's ROM camera height equals AtariCenter,
				// so camera-origin drift is zero. Scale model-Y depth displacement instead.
				drift = yOrientation * (double)logicalScale *
					(ReciprocalProjection(yRawDelta, reciprocalDepth, scaleRaw) -
					 ReciprocalProjection(yRawDelta, 16, scaleRaw));
			}
			else
			{
				// Scale only the camera-origin drift relative to the near plane, not model Y or Y2D.
				float cameraOrigin = AtariCenter - metadata.CameraHeightRaw;
				drift = yOrientation * (double)logicalScale *
					(ReciprocalProjection(cameraOrigin, reciprocalDepth, scaleRaw) -
					 ReciprocalProjection(cameraOrigin, 16, scaleRaw));
			}
			screenY = (float)(screenY + ((double)tubeDepthYGain - 1) * drift);
		}
		if (canonicalOwner == 8)
			screenY += Level8VerticalPlacement;
		if (canonicalOwner == 9)
			screenY += Level9VerticalPlacement;
		// PROJECT TRANSLATION: repeated Shape 7 uses its canonical Level 7 placement.
		if (canonicalOwner == 7)
			screenY += Level7VerticalPlacement;
		if (canonicalOwner == 10)
			screenY += Level10VerticalPlacement;

		float localScaleDenominator = unitsPerRawUnit * pointDenominator;
		EnsureFinite(localScaleDenominator, "local Jacobian denominator");
		if (localScaleDenominator == 0)
			throw new InvalidOperationException("The Atari local Jacobian denominator must be non-zero.");
		float localScale = logicalScale * 256 / localScaleDenominator;
		float localScaleY = localScale * tubeYGain;
		EnsureFinite(screenX, "screen X");
		EnsureFinite(screenY, "screen Y");
		EnsureFinite(localScale, "local Jacobian");
		EnsureFinite(localScaleY, "vertical local Jacobian");
		return new AtariPresentationProjection(new Vector2(screenX, screenY), localScale)
		{
			LocalScaleY = localScaleY
		};
	}

	public static void ValidateTopology(RomPresentationMetadata metadata, bool continuous)
	{
		ArgumentNullException.ThrowIfNull(metadata);
		if (metadata.IsOpen == continuous)
			throw new InvalidOperationException(
				$"ROM topology metadata for Level {metadata.DisplayedLevel} conflicts with its C# level definition.");
	}

	public static AtariModelFrameMapping GetAffineModelFrameMapping(int displayedLevel) =>
	RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(displayedLevel) == 4
		? Level4ModelFrame
		: throw new ArgumentOutOfRangeException(nameof(displayedLevel), displayedLevel,
			"No independent-axis Atari model-frame mapping is established for this level.");

	public static (float UnitsPerRawUnit, int YOrientation) GetModelFrameMapping(
	int displayedLevel)
	{
		int canonicalOwner =
			RomTubeMappingCatalog.CanonicalOwnerForDisplayedLevel(displayedLevel);
		if (TryGetModelFrameMappingForCanonicalOwner(canonicalOwner, out var mapping))
			return mapping;

		throw new ArgumentOutOfRangeException(nameof(displayedLevel), canonicalOwner,
			"No Atari presentation model-frame mapping is established for this canonical owner.");
	}

	private static bool TryGetModelFrameMappingForCanonicalOwner(
		int canonicalOwner,
		out (float UnitsPerRawUnit, int YOrientation) mapping)
	{
		switch (canonicalOwner)
		{
			case 1:
				mapping = (25f / 14f, 1);
				return true;
			// Approximate Level 2 fit; comparison index alignment is not production reindexing.
			case 2:
				mapping = (1.436688312f, 1);
				return true;
			// Approximate Level 3 fit; the comparison-only +2 index alignment is not production reindexing.
			case 3:
				mapping = (1.756696429f, 1);
				return true;
			// PROJECT TRANSLATION: Level 7's established model-frame mapping.
			case 7:
				mapping = (1.678958593f, 1);
				return true;
			// Canonical Shape 5 / cross reuse for displayed Level 5 and repeated cycle Level 21.
			case 5:
				mapping = (25f / 14f, -1);
				return true;
			// Reuse established raw-tube normalization. Per-level gains and offsets are applied separately.
			case 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16:
				mapping = (25f / 14f, -1);
				return true;
			default:
				mapping = default;
				return false;
		}
	}

	private static void ValidateMetadata(int displayedLevel, RomPresentationMetadata metadata)
	{
		RomPresentationMetadata expected = RomPresentationMetadataCatalog.ForDisplayedLevel(displayedLevel);
		if (metadata.DisplayedLevel != displayedLevel ||
			metadata.TubeTableIndex != expected.TubeTableIndex ||
			metadata.ScaleRaw != expected.ScaleRaw ||
			metadata.CameraHeightRaw != expected.CameraHeightRaw ||
			metadata.ScreenYOffsetLowRaw != expected.ScreenYOffsetLowRaw ||
			metadata.ScreenYOffsetHighRaw != expected.ScreenYOffsetHighRaw ||
			metadata.OpenRaw != expected.OpenRaw)
		{
			throw new InvalidOperationException(
				$"ROM presentation metadata for Level {displayedLevel} is missing, inconsistent, or malformed.");
		}
	}

	private static float ReciprocalProjection(float displacement, float depth, float scaleRaw)
	{
		float denominator = depth + scaleRaw;
		EnsureFinite(denominator, "reciprocal denominator");
		if (denominator == 0)
			throw new InvalidOperationException("An Atari reciprocal denominator must be non-zero.");
		float result = 256 * displacement / denominator;
		EnsureFinite(result, "reciprocal projection");
		return result;
	}

	private static void ValidateFinite(float value, string parameterName)
	{
		if (!float.IsFinite(value))
			throw new ArgumentOutOfRangeException(parameterName, "Atari presentation inputs must be finite.");
	}

	private static void ValidateLevel5Scale(float scale, string scaleName)
	{
		if (!float.IsFinite(scale) || scale <= 0)
			throw new InvalidOperationException(
				$"The Level 5 {scaleName} must be positive and finite.");
	}

	private static void ValidateLevel6Scale(float scale, string scaleName)
	{
		if (!float.IsFinite(scale) || scale <= 0)
			throw new InvalidOperationException(
				$"The Level 6 {scaleName} must be positive and finite.");
	}

	private static void EnsureFinite(float value, string valueName)
	{
		if (!float.IsFinite(value))
			throw new InvalidOperationException($"Atari presentation produced a non-finite {valueName}.");
	}
}
