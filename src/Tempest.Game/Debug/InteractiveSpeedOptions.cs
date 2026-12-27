using System.Diagnostics.CodeAnalysis;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public sealed record InteractiveSpeedOptions
{
	public const int NormalTargetFramesPerSecond = 60;
	public const double MinimumMultiplier = 0.25;
	public const double MaximumMultiplier = 4.0;
	public const int PercentagePointsPerAdjustment = 1;

	public static InteractiveSpeedOptions Normal { get; } =
		new(100m, NormalTargetFramesPerSecond);

	public decimal Percentage { get; }
	public int DisplayPercentage => (int)Math.Round(
		Percentage, 0, MidpointRounding.AwayFromZero);
	public double Multiplier => (double)(Percentage / 100m);
	public int TargetFramesPerSecond { get; }

	private InteractiveSpeedOptions(decimal percentage, int targetFramesPerSecond)
	{
		Percentage = percentage;
		TargetFramesPerSecond = targetFramesPerSecond;
	}

	public static bool TryCreate(
		double multiplier,
		[NotNullWhen(true)] out InteractiveSpeedOptions? options)
	{
		options = null;
		if (!double.IsFinite(multiplier) ||
			multiplier < MinimumMultiplier ||
			multiplier > MaximumMultiplier)
			return false;

		decimal percentage = (decimal)multiplier * 100m;
		options = Create(percentage);
		return true;
	}

	public InteractiveSpeedOptions AdjustByPercentagePoints(int percentagePoints)
	{
		decimal adjusted = Math.Clamp(
			Percentage + percentagePoints,
			(decimal)MinimumMultiplier * 100m,
			(decimal)MaximumMultiplier * 100m);
		return adjusted == Percentage ? this : Create(adjusted);
	}

	private static InteractiveSpeedOptions Create(decimal percentage)
	{
		// Raylib requires integer FPS; the explicit tie rule makes conversion predictable.
		int targetFramesPerSecond = (int)Math.Round(
			NormalTargetFramesPerSecond * percentage / 100m,
			MidpointRounding.AwayFromZero);
		return new InteractiveSpeedOptions(percentage, targetFramesPerSecond);
	}
}

public sealed class InteractiveSpeedController
{
	public InteractiveSpeedController(InteractiveSpeedOptions options)
	{
		Options = options ?? throw new ArgumentNullException(nameof(options));
	}

	public InteractiveSpeedOptions Options { get; private set; }

	public bool ProcessControls(SpeedControlInput controls)
	{
		int adjustment =
			((controls.IncreasePressed ? 1 : 0) -
			(controls.DecreasePressed ? 1 : 0)) *
			InteractiveSpeedOptions.PercentagePointsPerAdjustment;
		InteractiveSpeedOptions adjusted =
			Options.AdjustByPercentagePoints(adjustment);
		if (adjusted == Options)
			return false;

		Options = adjusted;
		return true;
	}
}
