// A Beállításokban választott nehézség (0 = Könnyű, 1 = Közepes, 2 = Nehéz) hatása a játékmenetre.
// A Közepes szint az eredeti viselkedés: 4 kezdő élet, Zorwi 1-et sebez, 3 ütéssel hal meg.
public static class DifficultySettings
{
    public const int Easy = 0;
    public const int Medium = 1;
    public const int Hard = 2;

    //                                       Könnyű Közepes Nehéz
    private static readonly int[] StartLives  = { 6, 4, 3 };
    private static readonly int[] ZorwiDamage = { 1, 1, 2 };
    private static readonly int[] ZorwiHits   = { 2, 3, 4 };

    public static int Current
    {
        get
        {
            int d = SettingsController.LoadSavedSettings().Difficulty;
            return d < Easy || d > Hard ? Medium : d;
        }
    }

    public static int PlayerStartLife => StartLives[Current];
    public static int ZorwiDamagePerHit => ZorwiDamage[Current];
    public static int ZorwiHitsToDie => ZorwiHits[Current];
}
