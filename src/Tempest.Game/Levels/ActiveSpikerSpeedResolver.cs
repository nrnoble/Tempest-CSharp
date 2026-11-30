namespace Tempest.Game.Levels;

public static class ActiveSpikerSpeedResolver
{
    public static float Resolve(bool eligible, byte rawRomSpeed, float projectTranslation)
    {
        if (!eligible)
            return 0f;

        float romMagnitude = CrackSpeedMagnitude(rawRomSpeed);
        if (!float.IsFinite(romMagnitude) || romMagnitude <= 0)
            throw new InvalidOperationException(
                $"ROM Spiker speed $0x{rawRomSpeed:X2} did not produce positive active movement.");
        if (!float.IsFinite(projectTranslation) || projectTranslation <= 0)
            throw new ArgumentOutOfRangeException(nameof(projectTranslation),
                "An eligible production Spiker requires a positive finite host speed.");

        return projectTranslation;
    }

    public static float CrackSpeedMagnitude(byte rawRomSpeed)
    {
        ushort crackedPair = rawRomSpeed switch
        {
            0x00 => 0xF800,
            0xD0 => 0xFE80,
            0xD8 => 0xFED0,
            0xC0 => 0xFE00,
            _ => throw new ArgumentOutOfRangeException(nameof(rawRomSpeed),
                "No supported ROM Spiker speed row maps to the requested raw value.")
        };

        short signedFixed = unchecked((short)crackedPair);
        return MathF.Abs(signedFixed / 256f);
    }
}
