using UnityEngine;
using System.Collections.Generic;

public static class CheckpointManager
{
    public static Vector3 RespawnPosition { get; private set; }

    public static bool HasCheckpoint { get; private set; }

    private static HashSet<int> activatedButtons = new HashSet<int>();

    public static bool FirstDoorOpened { get; private set; }

    public static int ActivatedButtonCount
    {
        get { return activatedButtons.Count; }
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetProgress()
    {
        RespawnPosition = Vector3.zero;
        HasCheckpoint = false;

        activatedButtons.Clear();

        FirstDoorOpened = false;
    }

    public static void SaveCheckpoint(Vector3 position)
    {
        RespawnPosition = position;
        HasCheckpoint = true;

        Debug.Log("Checkpoint guardado: " + position);
    }

    public static void SaveButton(int buttonID, Vector3 position)
    {
        if (activatedButtons.Add(buttonID))
        {
            SaveCheckpoint(position);
        }
    }

    public static bool IsButtonActivated(int buttonID)
    {
        return activatedButtons.Contains(buttonID);
    }

    public static void SaveFirstDoor(Vector3 position)
    {
        FirstDoorOpened = true;

        SaveCheckpoint(position);
    }
}