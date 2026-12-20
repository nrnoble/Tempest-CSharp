using Tempest.Game.Levels;
using Tempest.Game.Gameplay;
using Tempest.Game.Systems;

namespace Tempest.Game.Debug;

public sealed record GameplayStartupConfiguration
{
	public const float MinimumLevel7SpikerSpeedOverride = 1.0f;
	public const float MaximumLevel7SpikerSpeedOverride = 3.0f;
	public const float MinimumLevel9SpikerSpeedOverride = 1.0f;
	public const float MaximumLevel9SpikerSpeedOverride = 2.75f;
	public const double DefaultEnemyFiringOpportunityHz =
		EnemyFiringOpportunityScheduler.DefaultOpportunityHz;

	public int StartingDisplayedLevel { get; }
	public int StartingLives { get; }
	public double RimSpeedMultiplier { get; }
	public int RandomSeed { get; }
	public float? Level7SpikerSpeedOverride { get; }
	// DEVELOPMENT ONLY: optional Level 9 calibration override, persisted for deterministic playback.
	public float? Level9SpikerSpeedOverride { get; }
	public int? PulsarCycleUpdates { get; }
	public int? PulsarHazardUpdates { get; }
	public float PulsarPulseAudioRate { get; }
	public double EnemyFiringOpportunityHz { get; init; }
	public int BonusLifeInterval { get; init; }
	// DEVELOPMENT ONLY: opt-in Level 14 ROM-shaped Tanker firing governor.
	public bool Level14RomEnemyFiring { get; }
	public float? Level14EnemyShotHoldoffRequestedMilliseconds { get; }
	public int? Level14EnemyShotHoldoffUpdates { get; }
	// Legacy version-2 recording metadata; true now matches normal Level 7 behavior.
	public bool Level7SpikerMatchesTankerSpeed { get; }

	public GameplayStartupConfiguration(
		int startingDisplayedLevel, int startingLives, double rimSpeedMultiplier, int randomSeed,
		float? level7SpikerSpeedOverride = null,
		bool level7SpikerMatchesTankerSpeed = false,
		float? level9SpikerSpeedOverride = null,
		int? pulsarCycleUpdates = null,
		int? pulsarHazardUpdates = null,
		float pulsarPulseAudioRate = 1.0f,
		bool level14RomEnemyFiring = false,
		float? level14EnemyShotHoldoffRequestedMilliseconds = null,
		int? level14EnemyShotHoldoffUpdates = null,
		double enemyFiringOpportunityHz = DefaultEnemyFiringOpportunityHz,
		int bonusLifeInterval = BonusLifeConfiguration.DefaultInterval)
	{
		if (LevelProgression.GetDirectStartLevel(startingDisplayedLevel) is null)
			throw new ArgumentOutOfRangeException(nameof(startingDisplayedLevel),
				"The starting level must be an implemented production level.");
		if (startingLives <= 0)
			throw new ArgumentOutOfRangeException(nameof(startingLives),
				"Starting lives must be positive.");
		if (!double.IsFinite(rimSpeedMultiplier) || rimSpeedMultiplier <= 0)
			throw new ArgumentOutOfRangeException(nameof(rimSpeedMultiplier),
				"The rim-speed multiplier must be positive and finite.");
		if (randomSeed < 0)
			throw new ArgumentOutOfRangeException(nameof(randomSeed),
				"The random seed must be non-negative.");
		if (level7SpikerSpeedOverride is float fixedSpikerSpeed &&
			(!float.IsFinite(fixedSpikerSpeed) ||
			 fixedSpikerSpeed < MinimumLevel7SpikerSpeedOverride ||
			 fixedSpikerSpeed > MaximumLevel7SpikerSpeedOverride))
			throw new ArgumentOutOfRangeException(nameof(level7SpikerSpeedOverride),
				$"The Level 7 Spiker speed override must be between " +
				$"{MinimumLevel7SpikerSpeedOverride:0.000} and {MaximumLevel7SpikerSpeedOverride:0.000}.");
		if (level7SpikerSpeedOverride is not null && level7SpikerMatchesTankerSpeed)
			throw new ArgumentException(
				"The Level 7 Spiker numeric override and Tanker-speed match are mutually exclusive.",
				nameof(level7SpikerMatchesTankerSpeed));
		if (level9SpikerSpeedOverride is float level9Speed &&
			(!float.IsFinite(level9Speed) ||
			 level9Speed < MinimumLevel9SpikerSpeedOverride ||
			 level9Speed > MaximumLevel9SpikerSpeedOverride))
			throw new ArgumentOutOfRangeException(nameof(level9SpikerSpeedOverride),
				$"The Level 9 Spiker speed override must be between " +
				$"{MinimumLevel9SpikerSpeedOverride:0.000} and {MaximumLevel9SpikerSpeedOverride:0.000}.");
		if (level9SpikerSpeedOverride is not null && startingDisplayedLevel != 9)
			throw new ArgumentException(
				"The Level 9 Spiker speed override is only valid for a Level 9 recording.",
				nameof(level9SpikerSpeedOverride));
		if (level7SpikerSpeedOverride is not null &&
			level9SpikerSpeedOverride is not null)
			throw new ArgumentException(
				"Level 7 and Level 9 Spiker speed overrides are mutually exclusive.",
				nameof(level9SpikerSpeedOverride));
		if (pulsarCycleUpdates is int cycleUpdates &&
			(!DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel) ||
			 cycleUpdates < 1))
			throw new ArgumentOutOfRangeException(nameof(pulsarCycleUpdates),
				"The Pulsar total-cycle duration must be positive.");
		if (pulsarHazardUpdates is int hazardUpdates &&
			(!DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel) ||
			 hazardUpdates < 1))
			throw new ArgumentOutOfRangeException(nameof(pulsarHazardUpdates),
				"The Pulsar destructive duration must be positive.");
		int effectiveCycleUpdates = pulsarCycleUpdates ??
			DebugController.PulsarDefaultCycleUpdates(startingDisplayedLevel);
		int effectiveHazardUpdates = pulsarHazardUpdates ??
			DebugController.PulsarDefaultHazardUpdates(startingDisplayedLevel);
		if (effectiveHazardUpdates >= effectiveCycleUpdates)
			throw new ArgumentOutOfRangeException(nameof(pulsarHazardUpdates),
				"Pulsar destructive duration must be less than the total cycle duration.");
		if (!float.IsFinite(pulsarPulseAudioRate) || pulsarPulseAudioRate <= 0)
			throw new ArgumentOutOfRangeException(nameof(pulsarPulseAudioRate),
				"The Pulsar pulse audio rate must be finite and positive.");
		if (pulsarPulseAudioRate != 1.0f &&
			!DebugController.IsSupportedPulsarDiagnosticLevel(startingDisplayedLevel))
			throw new ArgumentException(
				"The Pulsar pulse audio-rate override is only valid for production Levels 17-99 or Level 200.",
				nameof(pulsarPulseAudioRate));
		if (level14RomEnemyFiring && startingDisplayedLevel != 14)
			throw new ArgumentException(
				"The Level 14 ROM enemy-firing diagnostic is only valid for direct Level 14 startup.",
				nameof(level14RomEnemyFiring));
		if (!level14RomEnemyFiring &&
			(level14EnemyShotHoldoffRequestedMilliseconds is not null ||
			 level14EnemyShotHoldoffUpdates is not null))
			throw new ArgumentException(
				"Level 14 enemy-shot holdoff metadata requires the ROM enemy-firing diagnostic.",
				nameof(level14EnemyShotHoldoffUpdates));
		if (level14EnemyShotHoldoffRequestedMilliseconds is float requested &&
			(!float.IsFinite(requested) || requested <= 0))
			throw new ArgumentOutOfRangeException(nameof(level14EnemyShotHoldoffRequestedMilliseconds),
				"The requested Level 14 enemy-shot holdoff must be finite and positive.");
		if (level14EnemyShotHoldoffUpdates is int updates && updates < 1)
			throw new ArgumentOutOfRangeException(nameof(level14EnemyShotHoldoffUpdates),
				"The effective Level 14 enemy-shot holdoff must contain at least one update.");
		if (!double.IsFinite(enemyFiringOpportunityHz) || enemyFiringOpportunityHz <= 0)
			throw new ArgumentOutOfRangeException(nameof(enemyFiringOpportunityHz),
				"The enemy-firing opportunity cadence must be finite and positive.");
		BonusLifeConfiguration.Validate(bonusLifeInterval);
		if (level14RomEnemyFiring)
		{
			level14EnemyShotHoldoffRequestedMilliseconds ??=
				(float)DebugController.Level14RomEnemyFiringRequested683Milliseconds;
			level14EnemyShotHoldoffUpdates ??=
				DebugController.Level14RomEnemyFiringDefaultHoldoffUpdates;
		}

		StartingDisplayedLevel = startingDisplayedLevel;
		StartingLives = startingLives;
		RimSpeedMultiplier = rimSpeedMultiplier;
		RandomSeed = randomSeed;
		Level7SpikerSpeedOverride = level7SpikerSpeedOverride;
		Level9SpikerSpeedOverride = level9SpikerSpeedOverride;
		Level7SpikerMatchesTankerSpeed = level7SpikerMatchesTankerSpeed;
		PulsarCycleUpdates = pulsarCycleUpdates;
		PulsarHazardUpdates = pulsarHazardUpdates;
		PulsarPulseAudioRate = pulsarPulseAudioRate;
		Level14RomEnemyFiring = level14RomEnemyFiring;
		Level14EnemyShotHoldoffRequestedMilliseconds =
			level14EnemyShotHoldoffRequestedMilliseconds;
		Level14EnemyShotHoldoffUpdates = level14EnemyShotHoldoffUpdates;
		EnemyFiringOpportunityHz = enemyFiringOpportunityHz;
		BonusLifeInterval = bonusLifeInterval;
	}

	public LevelConfiguration ResolveStartingConfiguration() =>
		LevelProgression.GetDirectStartLevel(StartingDisplayedLevel) ??
		throw new InvalidOperationException(
			$"Direct-start Level {StartingDisplayedLevel} is no longer available.");
}
