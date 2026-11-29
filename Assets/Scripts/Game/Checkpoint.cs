using UnityEngine;

/// <summary>
/// Egyszerű mentési pont: halál után a Game jelenet újratöltődik, és Dizovul az utolsó
/// mentési pontra kerül (nem a pálya elejére). A teleporter (2. pálya) és a CheckpointTrigger
/// állítja be; új játék indításakor és a Menübe lépéskor törlődik.
/// </summary>
public static class Checkpoint
{
    public static bool HasPosition { get; private set; }
    public static Vector3 Position { get; private set; }
    public static Quaternion Rotation { get; private set; } = Quaternion.identity;

    public static void Set(Vector3 position, Quaternion rotation)
    {
        HasPosition = true;
        Position = position;
        Rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f); // csak a vízszintes irány számít
    }

    public static void Clear()
    {
        HasPosition = false;
        Position = Vector3.zero;
        Rotation = Quaternion.identity;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => Clear();

    /// <summary>
    /// Áthelyez egy CharacterControllerrel mozgó karaktert. A CharacterController bekapcsolt
    /// állapotban felülírná a transform.position-t, ezért az áthelyezés idejére kikapcsoljuk.
    /// </summary>
    public static void PlaceAt(Transform character, Vector3 position, Quaternion rotation)
    {
        CharacterController cc = character.GetComponent<CharacterController>();
        bool wasEnabled = cc != null && cc.enabled;
        if (wasEnabled) cc.enabled = false;
        character.SetPositionAndRotation(position, rotation);
        Physics.SyncTransforms();
        if (wasEnabled) cc.enabled = true;
    }
}
