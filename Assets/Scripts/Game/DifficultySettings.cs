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
    private static readonly int[] GazorDamage = { 1, 1, 2 };
    private static readonly int[] GazorHits   = { 3, 4, 5 }; // Gazor egy ütéssel többet bír, mint Zorwi
    private static readonly int[] MuccerPunch = { 1, 2, 2 }; // a főellenség ütése
    private static readonly int[] MuccerMagic = { 1, 1, 2 }; // a főellenség varázslövedéke
    private static readonly int[] MuccerHits  = { 6, 8, 10 };
    private static readonly int[] SpearDamage = { 1, 1, 2 }; // a lándzsacsapda egy találata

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
    public static int GazorDamagePerHit => GazorDamage[Current];
    public static int GazorHitsToDie => GazorHits[Current];
    public static int MuccerPunchDamage => MuccerPunch[Current];
    public static int MuccerMagicDamage => MuccerMagic[Current];
    public static int MuccerHitsToDie => MuccerHits[Current];
    public static int SpearTrapDamage => SpearDamage[Current];
}
