namespace Tempest.Game.Levels;

public static class LevelProgression
{
    // Keep direct-start validation tied to the same chain used by live campaign progression.
    public static LevelConfiguration? GetProductionLevel(int displayedLevel)
    {
        if (displayedLevel < LevelConfiguration.Level1.DisplayedLevel)
            return null;

        LevelConfiguration current = LevelConfiguration.Level1;
        while (current.DisplayedLevel < displayedLevel)
        {
            LevelConfiguration? next = GetNextProductionLevel(current);
            if (next is null)
                return null;
            current = next;
        }

        return current.DisplayedLevel == displayedLevel ? current : null;
    }

    public static LevelConfiguration? GetDirectStartLevel(int displayedLevel) =>
        displayedLevel == 200
            ? LevelConfiguration.Level200PulsarDiagnostic
            : GetProductionLevel(displayedLevel);

    public static LevelConfiguration GetLastProductionLevel()
    {
        LevelConfiguration current = LevelConfiguration.Level1;
        while (GetNextProductionLevel(current) is LevelConfiguration next)
            current = next;
        return current;
    }

    public static LevelConfiguration? GetNextProductionLevel(LevelConfiguration current)
    {
        IReadOnlyList<LevelConfiguration> lateCycle =
            LevelConfiguration.Level81Through96ProductionLevels;
        for (int index = 0; index < lateCycle.Count; index++)
        {
            if (ReferenceEquals(current, lateCycle[index]))
                return index + 1 < lateCycle.Count
                    ? lateCycle[index + 1]
                    : LevelConfiguration.Level97Production;
        }

        if (ReferenceEquals(current, LevelConfiguration.Level97Production))
            return LevelConfiguration.Level98Production;
        if (ReferenceEquals(current, LevelConfiguration.Level98Production))
            return LevelConfiguration.Level99Production;
        if (ReferenceEquals(current, LevelConfiguration.Level99Production))
            return null;
        if (ReferenceEquals(current, LevelConfiguration.Level80Production))
            return LevelConfiguration.Level81Production;

        IReadOnlyList<LevelConfiguration> cycleFive =
            LevelConfiguration.Level65Through80ProductionLevels;
        for (int index = 0; index < cycleFive.Count; index++)
        {
            if (ReferenceEquals(current, cycleFive[index]))
                return index + 1 < cycleFive.Count ? cycleFive[index + 1] : null;
        }

        if (ReferenceEquals(current, LevelConfiguration.Level64Production))
            return LevelConfiguration.Level65Production;

        if (ReferenceEquals(current, LevelConfiguration.Level48Production))
            return LevelConfiguration.Level49Production;

        IReadOnlyList<LevelConfiguration> nextCycle =
            LevelConfiguration.Level49Through64ProductionLevels;
        for (int index = 0; index < nextCycle.Count; index++)
        {
            if (ReferenceEquals(current, nextCycle[index]))
                return index + 1 < nextCycle.Count ? nextCycle[index + 1] : null;
        }

        return ReferenceEquals(current, LevelConfiguration.Level1)
            ? LevelConfiguration.Level2Square
            : ReferenceEquals(current, LevelConfiguration.Level2Square)
                ? LevelConfiguration.Level3Mixed
                : ReferenceEquals(current, LevelConfiguration.Level3Mixed)
                    ? LevelConfiguration.Level4Candidate
                    : ReferenceEquals(current, LevelConfiguration.Level4Candidate)
                        ? LevelConfiguration.Level5Production
                        : ReferenceEquals(current, LevelConfiguration.Level5Production)
                            ? LevelConfiguration.Level6Production
                            : ReferenceEquals(current, LevelConfiguration.Level6Production)
                                ? LevelConfiguration.Level7Production
                                : ReferenceEquals(current, LevelConfiguration.Level7Production)
                                    ? LevelConfiguration.Level8Production
                                    : ReferenceEquals(current, LevelConfiguration.Level8Production)
                                        ? LevelConfiguration.Level9Production
                                        : ReferenceEquals(current, LevelConfiguration.Level9Production)
                                            ? LevelConfiguration.Level10Production
                                            : ReferenceEquals(current, LevelConfiguration.Level10Production)
                                                ? LevelConfiguration.Level11Production
                                                : ReferenceEquals(current, LevelConfiguration.Level11Production)
                                                    ? LevelConfiguration.Level12Production
                                                    : ReferenceEquals(current, LevelConfiguration.Level12Production)
                                                        ? LevelConfiguration.Level13Production
                                                        : ReferenceEquals(current, LevelConfiguration.Level13Production)
                                                            ? LevelConfiguration.Level14Production
                                                            : ReferenceEquals(current, LevelConfiguration.Level14Production)
                                                                ? LevelConfiguration.Level15Production
                                                                : ReferenceEquals(current, LevelConfiguration.Level15Production)
                                                                    ? LevelConfiguration.Level16Production
                                                                    : ReferenceEquals(current, LevelConfiguration.Level16Production)
                                                                        ? LevelConfiguration.Level17Production
                                                                        : ReferenceEquals(current, LevelConfiguration.Level17Production)
                                                                            ? LevelConfiguration.Level18Production
                                                                            : ReferenceEquals(current, LevelConfiguration.Level18Production)
                                                                                ? LevelConfiguration.Level19Production
                                                                                : ReferenceEquals(current, LevelConfiguration.Level19Production)
                                                                                    ? LevelConfiguration.Level20Production
                                                                                    : ReferenceEquals(current, LevelConfiguration.Level20Production)
                                                                                        ? LevelConfiguration.Level21Production
                                                                                        : ReferenceEquals(current, LevelConfiguration.Level21Production)
                                                                                            ? LevelConfiguration.Level22Production
                                                                                            : ReferenceEquals(current, LevelConfiguration.Level22Production)
                                                                                                ? LevelConfiguration.Level23Production
                                                                                                    : ReferenceEquals(current, LevelConfiguration.Level23Production)
                                                                                                        ? LevelConfiguration.Level24Production
                                                                                                        : ReferenceEquals(current, LevelConfiguration.Level24Production)
                                                                                                            ? LevelConfiguration.Level25Production
                                                                                                            : ReferenceEquals(current, LevelConfiguration.Level25Production)
                                                                                                                ? LevelConfiguration.Level26Production
                                                                                                                : ReferenceEquals(current, LevelConfiguration.Level26Production)
                                                                                                                    ? LevelConfiguration.Level27Production
                                                                                                                    : ReferenceEquals(current, LevelConfiguration.Level27Production)
                                                                                                                        ? LevelConfiguration.Level28Production
                                                                                                                        : ReferenceEquals(current, LevelConfiguration.Level28Production)
                                                                                                                            ? LevelConfiguration.Level29Production
                                                                                                                            : ReferenceEquals(current, LevelConfiguration.Level29Production)
                                                                                                                                ? LevelConfiguration.Level30Production
                                                                                                                                : ReferenceEquals(current, LevelConfiguration.Level30Production)
                                                                                                                                    ? LevelConfiguration.Level31Production
                                                                                                                                    : ReferenceEquals(current, LevelConfiguration.Level31Production)
                                                                                                                                        ? LevelConfiguration.Level32Production
                                                                                                                                        : ReferenceEquals(current, LevelConfiguration.Level32Production)
                                                                                                                                            ? LevelConfiguration.Level33Production
                                                                                                                                            : ReferenceEquals(current, LevelConfiguration.Level33Production)
                                                                                                                                                ? LevelConfiguration.Level34Production
                                                                                                                                                : ReferenceEquals(current, LevelConfiguration.Level34Production)
                                                                                                                                                    ? LevelConfiguration.Level35Production
                                                                                                                                                    : ReferenceEquals(current, LevelConfiguration.Level35Production)
                                                                                                                                                        ? LevelConfiguration.Level36Production
                                                                                                                                                        : ReferenceEquals(current, LevelConfiguration.Level36Production)
                                                                                                                                                            ? LevelConfiguration.Level37Production
                                                                                                                                                            : ReferenceEquals(current, LevelConfiguration.Level37Production)
                                                                                                                                                                ? LevelConfiguration.Level38Production
                                                                                                                                                                 : ReferenceEquals(current, LevelConfiguration.Level38Production)
                                                                                                                                                                     ? LevelConfiguration.Level39Production
                                                                                                                                                                     : ReferenceEquals(current, LevelConfiguration.Level39Production)
                                                                                                                                                                         ? LevelConfiguration.Level40Production
                                                                                                                                                                         : ReferenceEquals(current, LevelConfiguration.Level40Production)
                                                                                                                                                                             ? LevelConfiguration.Level41Production
                                                                                                                                                                             : ReferenceEquals(current, LevelConfiguration.Level41Production)
                                                                                                                                                                                 ? LevelConfiguration.Level42Production
                                                                                                                                                                                 : ReferenceEquals(current, LevelConfiguration.Level42Production)
                                                                                                                                                                                     ? LevelConfiguration.Level43Production
                                                                                                                                                                                     : ReferenceEquals(current, LevelConfiguration.Level43Production)
                                                                                                                                                                                         ? LevelConfiguration.Level44Production
                                                                                                                                                                                         : ReferenceEquals(current, LevelConfiguration.Level44Production)
                                                                                                                                                                                             ? LevelConfiguration.Level45Production
                                                                                                                                                                                             : ReferenceEquals(current, LevelConfiguration.Level45Production)
                                                                                                                                                                                                 ? LevelConfiguration.Level46Production
                                                                                                                                                                                                 : ReferenceEquals(current, LevelConfiguration.Level46Production)
                                                                                                                                                                                                     ? LevelConfiguration.Level47Production
                                                                                                                                                                                                     : ReferenceEquals(current, LevelConfiguration.Level47Production)
                                                                                                                                                                                                         ? LevelConfiguration.Level48Production
                                                                                                                                                                                                         : null;
    }
}
