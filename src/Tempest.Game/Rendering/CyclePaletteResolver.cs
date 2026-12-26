using Raylib_cs;

namespace Tempest.Game.Rendering;

public readonly record struct PlayerShotPalette(Color RomColor8, Color RomColor1)
{
	public Color ResolveColor(int romColorIndex) => romColorIndex switch
	{
		8 => RomColor8,
		1 => RomColor1,
		_ => throw new ArgumentOutOfRangeException(nameof(romColorIndex))
	};
}

public static class CyclePaletteResolver
{
	public static readonly Color Cyan = new(0, 255, 255, 255);
	// PROJECT DECISION: retain the existing translations in each cycle pending per-cycle arcade research.
	private static readonly PlayerShotPalette Cycle0PlayerShotPalette = new(
		new(255, 176, 0, 255), new(255, 64, 0, 255));
	private static readonly PlayerShotPalette Cycle1PlayerShotPalette = new(
		new(255, 176, 0, 255), new(255, 64, 0, 255));
	private static readonly PlayerShotPalette Cycle2PlayerShotPalette = new(
		new(255, 176, 0, 255), new(255, 64, 0, 255));
	private static readonly PlayerShotPalette Cycle3PlayerShotPalette = new(
		new(255, 176, 0, 255), new(255, 64, 0, 255));
	private static readonly PlayerShotPalette Cycle5PlayerShotPalette = Cycle0PlayerShotPalette;

	// PROJECT TRANSLATION from ARCADE-OBSERVED Level 33 MAME presentation; earlier cycles remain unchanged.
	public static int ResolvePaletteIndex(int displayedLevel)
	{
		if (displayedLevel < 1)
			throw new ArgumentOutOfRangeException(nameof(displayedLevel),
				"Tempest displayed levels start at 1.");
		if (displayedLevel > 99)
			throw new ArgumentOutOfRangeException(nameof(displayedLevel),
				"Only bounded Levels 1-99 cycle palettes are supported.");
		return displayedLevel <= 64
			? (displayedLevel - 1) / 16
			: displayedLevel <= 80 ? 4 : 5;
	}

	public static PlayerShotPalette ResolvePlayerShotPalette(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 => Cycle0PlayerShotPalette,
			1 => Cycle1PlayerShotPalette,
			2 => Cycle2PlayerShotPalette,
			3 => Cycle3PlayerShotPalette,
			4 => Cycle5PlayerShotPalette,
			5 => Cycle5PlayerShotPalette,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolveTubeColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 => Color.Blue,
			1 => Color.Red,
			2 => Color.Yellow,
			3 => Cyan,
			4 => Color.Blue,
			5 => Color.Green,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolveBlasterLaneColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 or 1 => new Color(255, 255, 0, 255),
			2 => Color.Blue,
			3 => Color.Blue,
			4 => new Color(255, 255, 0, 255),
			5 => new Color(255, 255, 0, 255),
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolveFlipperColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 => Color.Red,
			1 => Color.Magenta,
			2 => Color.Green,
			3 => Color.Green,
			4 => Color.Red,
			5 => Color.Red,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolvePulsarColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 or 1 => Cyan,
			2 => Color.Magenta,
			3 => Color.Magenta,
			4 => Cyan,
			5 => Cyan,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolveTankerColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 => Color.Magenta,
			1 => Color.Blue,
			2 => Cyan,
			3 => Color.Red,
			4 => Color.Magenta,
			5 => Color.Magenta,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	public static Color ResolveEggColor(int displayedLevel) =>
		ResolvePaletteIndex(displayedLevel) switch
		{
			0 => Color.Red,
			1 => Color.Yellow,
			2 => Color.Yellow,
			3 => Color.Yellow,
			4 => Color.Red,
			5 => Color.Red,
			_ => throw new InvalidOperationException("Unsupported Tempest palette.")
		};

	// ROM-BACKED role selection with the project's established host RGB translations.
	public static Color ResolvePaletteRoleColor(int displayedLevel, int romColorRole) =>
		romColorRole switch
		{
			0 => Color.White,
			1 => ResolveBlasterLaneColor(displayedLevel),
			2 => ResolveFlipperColor(displayedLevel),
			3 => Color.Red,
			4 => ResolvePulsarColor(displayedLevel),
			5 => ResolveTankerColor(displayedLevel),
			6 => ResolveTubeColor(displayedLevel),
			_ => throw new ArgumentOutOfRangeException(nameof(romColorRole))
		};
}
