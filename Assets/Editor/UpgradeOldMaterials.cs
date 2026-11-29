using System.IO;
using UnityEditor;

// Egyszeri, automatikus újramentés a régi formátumú anyagokra
// ("Material object at version 5, below the supported minimum (6)").
// Az Editor indulásakor / újrafordításkor megnézi a listát, és ha valamelyik még régi, újramenti.
[InitializeOnLoad]
static class UpgradeOldMaterials
{
    static readonly string[] Paths =
    {
        "Assets/Wispy Sky/Materials/WispySkyboxMobileMat.mat",
    };

    static UpgradeOldMaterials()
    {
        EditorApplication.delayCall += Run;
    }

    static void Run()
    {
        foreach (string path in Paths)
        {
            if (!File.Exists(path)) continue;
            string text = File.ReadAllText(path);
            if (!text.Contains("Material:\n  serializedVersion: 5") && !text.Contains("Material:\r\n  serializedVersion: 5")) continue;
            AssetDatabase.ForceReserializeAssets(new[] { path });
            UnityEngine.Debug.Log("Régi formátumú anyag újramentve: " + path);
        }
    }
}
