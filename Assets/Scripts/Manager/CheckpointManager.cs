using UnityEngine;
using System.Collections.Generic;

// Mantiene en memoria los checkpoints, los botones activados y el estado de la primera puerta entre recargas de escena.
public static class CheckpointManager
{
    // Las propiedades estáticas conservan sus valores entre recargas de escena. Guardamos el punto de reaparición y si existe un checkpoint válido.
    public static Vector3 RespawnPosition { get; private set; }

    public static bool HasCheckpoint { get; private set; }

    // Un HashSet guarda identificadores únicos: evita contabilizar el mismo botón más de una vez.
    private static HashSet<int> activatedButtons = new HashSet<int>();

    // Estado persistente de la puerta intermedia durante la partida.
    public static bool FirstDoorOpened { get; private set; }

    // El número de botones únicos activados se obtiene del conjunto.
    public static int ActivatedButtonCount
    {
        get { return activatedButtons.Count; }
    }

    // Reiniciamos el estado estático al iniciar una nueva sesión de juego, incluso si se desactiva la recarga de dominio en el editor.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]

    // Borra toda la información guardada. También lo utiliza el reinicio manual.
    public static void ResetProgress()
    {
        RespawnPosition = Vector3.zero;
        HasCheckpoint = false;

        activatedButtons.Clear();

        FirstDoorOpened = false;
    }

    // Actualiza el punto de reaparición y marca que existe un checkpoint válido.
    public static void SaveCheckpoint(Vector3 position)
    {
        RespawnPosition = position;
        HasCheckpoint = true;

        Debug.Log("Checkpoint guardado: " + position);
    }

    // Registra el botón mediante su identificador y guarda su posición si se activa por primera vez.
    public static void SaveButton(int buttonID, Vector3 position)
    {
        // Add devuelve true solo cuando el identificador aún no estaba guardado.
        if (activatedButtons.Add(buttonID))
        {
            SaveCheckpoint(position);
        }
    }

    // Permite a cada botón consultar si ya se activó antes de la recarga de escena.
    public static bool IsButtonActivated(int buttonID)
    {
        return activatedButtons.Contains(buttonID);
    }

    // Al abrir la puerta intermedia conservamos su estado y guardamos el checkpoint correspondiente.
    public static void SaveFirstDoor(Vector3 position)
    {
        FirstDoorOpened = true;

        SaveCheckpoint(position);
    }
}