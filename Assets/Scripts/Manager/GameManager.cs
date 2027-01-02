using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// Controla el progreso del nivel, la victoria, la reaparición desde checkpoints y el reinicio manual completo.
public class GameManager : MonoBehaviour
{
    // Número de botones necesarios para desbloquear la primera puerta.
    [Header("Progression Settings")]
    [SerializeField] int requiredButtons = 5;

    // Checkpoint inicial, raíz del jugador y punto de los pies para colocarlo correctamente al reaparecer.
    [Header("Checkpoint Settings")]
    [SerializeField] Transform startCheckpoint;
    [SerializeField] Transform playerTransform;
    [SerializeField] Transform playerFeetPoint;

    // Acción del Input System que permite reiniciar manualmente.
    [Header("Input Settings")]
    [SerializeField] InputActionReference restartAction;

    // Estado del progreso, fin de partida, posesión de la llave y bloqueo de reinicios simultáneos.
    private int activatedButtons = 0;
    private bool gameOver = false;
    private bool hasChapelKey = false;
    private bool isRestarting = false;

    // Indica si se ha alcanzado el número de botones requerido sin exponer el contador para escritura.
    public bool AllButtonsActivated
    {
        get { return activatedButtons >= requiredButtons; }
    }

    // Permite a otras clases consultar si el jugador tiene la llave.
    public bool HasChapelKey
    {
        get { return hasChapelKey; }
    }

    // Recuperamos el número de botones guardados en CheckpointManager al cargar la escena.
    private void Awake()
    {
        activatedButtons = CheckpointManager.ActivatedButtonCount;
    }

    // Activamos la acción de reinicio si está asignada y nos suscribimos al evento performed.
    private void OnEnable()
    {
        if (restartAction == null)
            return;

        restartAction.action.Enable();
        restartAction.action.performed += OnRestart;
    }

    // Eliminamos la suscripción y desactivamos la acción cuando el gestor se desactiva.
    private void OnDisable()
    {
        if (restartAction == null)
            return;

        restartAction.action.performed -= OnRestart;
        restartAction.action.Disable();
    }

    // Tras la inicialización, creamos un checkpoint inicial si todavía no existe y colocamos al jugador en el checkpoint activo.
    private void Start()
    {
        if (!CheckpointManager.HasCheckpoint)
        {
            CheckpointManager.SaveCheckpoint(
                startCheckpoint.position
            );
        }

        RespawnPlayer();
    }

    // Mueve la raíz del jugador para que sus pies coincidan con el punto de reaparición.
    private void RespawnPlayer()
    {
        // Calculamos la diferencia entre la posición de la raíz y la posición de sus pies.
        Vector3 offset =
            playerTransform.position - playerFeetPoint.position;

        // Sumamos esa diferencia a la posición guardada para colocar correctamente al personaje.
        Vector3 respawnPosition =
            CheckpointManager.RespawnPosition + offset;

        // Conservamos la profundidad original del jugador, ya que nuestro movimiento es en XY.
        respawnPosition.z = playerTransform.position.z;

        playerTransform.position = respawnPosition;

        // Sincronizamos las nuevas posiciones de los Transform con la física 2D tras el teletransporte.
        Physics2D.SyncTransforms();

        Debug.Log("Jugador situado en el checkpoint");
    }

    // Incrementa el contador de botones si la partida continúa y todavía faltan botones.
    public void RegisterButtonActivation()
    {
        if (gameOver || AllButtonsActivated)
            return;

        activatedButtons++;

        Debug.Log("Botones activados: " +
            activatedButtons + "/" + requiredButtons);

        // Cuando alcanzamos el objetivo, la puerta intermedia ya puede abrirse mediante interacción.
        if (AllButtonsActivated)
        {
            Debug.Log("Primera puerta desbloqueada");
        }
    }

    // Registra la posesión de la llave si la partida sigue activa y aún no se había recogido.
    public void CollectChapelKey()
    {
        if (gameOver || hasChapelKey)
            return;

        hasChapelKey = true;

        Debug.Log("Llave de la capilla recogida");
    }

    // Verifica que se cumplan todas las condiciones antes de declarar la victoria.
    public void WinGame()
    {
        if (gameOver || !AllButtonsActivated || !HasChapelKey)
            return;

        gameOver = true;

        Debug.Log("¡VICTORIA! Has completado la partida.");

        // Detenemos el tiempo del juego al ganar. El reinicio manual puede restaurarlo.
        Time.timeScale = 0f;
    }

    // Reinicio por muerte: recarga la escena sin borrar el progreso que conserva CheckpointManager.
    public void RestartGame()
    {
        if (gameOver || isRestarting)
            return;

        Debug.Log("Jugador capturado. Reiniciando partida.");

        ReloadScene();
    }

    // El evento de entrada llama al reinicio completo, tanto durante la partida como después de ganar.
    private void OnRestart(InputAction.CallbackContext context)
    {
        RestartFromBeginning();
    }

    // A diferencia de morir, el reinicio manual borra los checkpoints y los botones guardados.
    public void RestartFromBeginning()
    {
        if (isRestarting)
            return;

        // Eliminamos el progreso persistente antes de volver a cargar la escena.
        CheckpointManager.ResetProgress();

        Debug.Log("Reinicio manual. Progreso eliminado.");

        ReloadScene();
    }

    // Bloqueamos reinicios repetidos, restauramos el tiempo y recargamos la escena activa mediante su índice.
    private void ReloadScene()
    {
        isRestarting = true;
        gameOver = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Restauramos el tiempo al destruir el gestor para no dejar otras escenas pausadas.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}