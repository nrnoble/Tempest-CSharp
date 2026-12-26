using System.Numerics;
using Raylib_cs;
using Tempest.Game.Levels;

namespace Tempest.Game.Rendering;

public sealed class TransitionStarfield
{
    public const int MaximumStars = 168;
    public const int SlotCount = 8;
    public const byte InitialActiveDepth = 0xF0;
    public const byte DepthDecrement = 7;
    public const byte ExpirationDepth = 0x10;
    public const byte PropagationThreshold = 0xD5;
    public const int ExitActivationPlayerAlong = 0x50;
    public const int RomPlayerAlongMaximum = 0xFF;
    // PROJECT TRANSLATION of the ROM star projection: its $FFE8 camera depth becomes
    // a 24-unit positive distance, and scale 70 fits the programs in the existing logical playfield.
    public const float StarProjectionScale = 70;
    public const float StarCameraDepth = 24;

    // ROM-BACKED cumulative points from graphics $3628/$36DE/$3780/$382A. The ROM
    // encodes relative beam-off moves; these arrays preserve the resulting point locations.
    private static readonly Vector2[][] CloudPrograms =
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

    private static readonly int[] CloudProgramIndices = [0, 1, 2, 3, 0, 1, 2, 3];
    private readonly byte[] depths =
        [0, 0, 0, 0, 0, 0, 0, InitialActiveDepth];
    private bool active = true;

    public TransitionStarfield(int exitedLevel, int destinationLevel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(exitedLevel);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(destinationLevel);
        ExitedLevel = exitedLevel;
        DestinationLevel = destinationLevel;
    }

    public int ExitedLevel { get; }
    public int DestinationLevel { get; }
    public bool IsActive => active;
    public IReadOnlyList<byte> Depths => Array.AsReadOnly(depths);
    public int SubmittedPointCount =>
        depths.Select((depth, slot) => depth == 0
            ? 0
            : CloudPrograms[CloudProgramIndices[slot]].Length).Sum();
    public static IReadOnlyList<int> PointCounts =>
        Array.AsReadOnly(CloudPrograms.Select(program => program.Length).ToArray());
    public static IReadOnlyList<int> SlotPatternSequence => Array.AsReadOnly(CloudProgramIndices);
    internal ArcadeTransitionClock Clock { get; } = new();

    public static bool IsExitActivationDepth(float playerDepth, float tubeDepth)
    {
        if (!float.IsFinite(playerDepth) || playerDepth < 0)
            throw new ArgumentOutOfRangeException(nameof(playerDepth));
        if (!float.IsFinite(tubeDepth) || tubeDepth <= 0)
            throw new ArgumentOutOfRangeException(nameof(tubeDepth));

        float activationFraction =
            1 - ExitActivationPlayerAlong / (float)RomPlayerAlongMaximum;
        return playerDepth <= tubeDepth * activationFraction;
    }

    public static IReadOnlyList<Vector2> GetCloudProgram(int patternIndex)
    {
        if ((uint)patternIndex >= (uint)CloudPrograms.Length)
            throw new ArgumentOutOfRangeException(nameof(patternIndex));
        return Array.AsReadOnly(CloudPrograms[patternIndex]);
    }

    public void AdvancePresentationTick(bool recycling)
    {
        if (!active || !Clock.AdvancePresentationTick())
            return;
        AdvanceLogicalUpdate(recycling);
    }

    public void AdvanceLogicalUpdate(bool recycling)
    {
        if (!active)
            return;

        int activeDepths = 0;
        for (int slot = SlotCount - 1; slot >= 0; slot--)
        {
            byte depth = depths[slot];
            if (depth != 0)
            {
                int remaining = depth - DepthDecrement;
                if (remaining < ExpirationDepth)
                    depth = recycling ? InitialActiveDepth : (byte)0;
                else
                    depth = (byte)remaining;
            }
            else if (recycling)
            {
                int followingSlot = slot + 1 == SlotCount ? 0 : slot + 1;
                byte followingDepth = depths[followingSlot];
                if (followingDepth != 0 && followingDepth < PropagationThreshold)
                    depth = InitialActiveDepth;
            }

            depths[slot] = depth;
            activeDepths |= depth;
        }

        if (!recycling && activeDepths == 0)
            active = false;
    }

    public void Draw(Action<Vector2, Color> drawPoint)
    {
        ArgumentNullException.ThrowIfNull(drawPoint);
        if (!active)
            return;

        Vector2 center = new(DisplayConfiguration.LogicalWidth / 2f,
            DisplayConfiguration.LogicalHeight / 2f);
        for (int slot = SlotCount - 1; slot >= 0; slot--)
        {
            byte depth = depths[slot];
            if (depth == 0)
                continue;

            float scale = StarProjectionScale / (depth + StarCameraDepth);
            Color color = ResolveCloudColor(slot);
            foreach (Vector2 point in CloudPrograms[CloudProgramIndices[slot]])
                drawPoint(center + point * scale, color);
        }
    }

    private Color ResolveCloudColor(int slot)
    {
        if (ExitedLevel <= 4)
            return Color.Blue;

        int paletteRole = slot == 7 ? 4 : slot;
        return CyclePaletteResolver.ResolvePaletteRoleColor(DestinationLevel, paletteRole);
    }
}
