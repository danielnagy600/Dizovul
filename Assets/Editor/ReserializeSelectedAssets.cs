using System.Linq;
using UnityEditor;
using UnityEngine;

// Tools > Dizovul > Kijelölt assetek újramentése
// A Project ablakban kijelölt asseteket a Unity aktuális formátumában menti újra
// (pl. "Material object at version 5, below the supported minimum (6)" figyelmeztetésnél).
public static class ReserializeSelectedAssets
{
    [MenuItem("Tools/Dizovul/Kijelölt assetek újramentése")]
    static void Reserialize()
    {
        string[] paths = Selection.assetGUIDs
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => !string.IsNullOrEmpty(p) && !AssetDatabase.IsValidFolder(p))
            .ToArray();
        if (paths.Length == 0)
        {
            EditorUtility.DisplayDialog("Újramentés", "Jelölj ki egy vagy több assetet a Project ablakban.", "OK");
            return;
        }
        AssetDatabase.ForceReserializeAssets(paths);
        Debug.Log("Újramentve: " + string.Join(", ", paths));
    }
}
