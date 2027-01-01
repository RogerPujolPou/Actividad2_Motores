using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Progression Settings")]
    [SerializeField] int requiredButtons = 5;

    [Header("Checkpoint Settings")]
    [SerializeField] Transform startCheckpoint;
    [SerializeField] Transform playerTransform;
    [SerializeField] Transform playerFeetPoint;

    [Header("Input Settings")]
    [SerializeField] InputActionReference restartAction;

    private int activatedButtons = 0;
    private bool gameOver = false;
    private bool hasChapelKey = false;
    private bool isRestarting = false;

    public bool AllButtonsActivated
    {
        get { return activatedButtons >= requiredButtons; }
    }

    public bool HasChapelKey
    {
        get { return hasChapelKey; }
    }

    private void Awake()
    {
        activatedButtons = CheckpointManager.ActivatedButtonCount;
    }

    private void OnEnable()
    {
        if (restartAction == null)
            return;

        restartAction.action.Enable();
        restartAction.action.performed += OnRestart;
    }

    private void OnDisable()
    {
        if (restartAction == null)
            return;

        restartAction.action.performed -= OnRestart;
        restartAction.action.Disable();
    }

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

    private void RespawnPlayer()
    {
        Vector3 offset =
            playerTransform.position - playerFeetPoint.position;

        Vector3 respawnPosition =
            CheckpointManager.RespawnPosition + offset;

        respawnPosition.z = playerTransform.position.z;

        playerTransform.position = respawnPosition;

        Physics2D.SyncTransforms();

        Debug.Log("Jugador situado en el checkpoint");
    }

    public void RegisterButtonActivation()
    {
        if (gameOver || AllButtonsActivated)
            return;

        activatedButtons++;

        Debug.Log("Botones activados: " +
            activatedButtons + "/" + requiredButtons);

        if (AllButtonsActivated)
        {
            Debug.Log("Primera puerta desbloqueada");
        }
    }

    public void CollectChapelKey()
    {
        if (gameOver || hasChapelKey)
            return;

        hasChapelKey = true;

        Debug.Log("Llave de la capilla recogida");
    }

    public void WinGame()
    {
        if (gameOver || !AllButtonsActivated || !HasChapelKey)
            return;

        gameOver = true;

        Debug.Log("¡VICTORIA! Has completado la partida.");

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        if (gameOver || isRestarting)
            return;

        Debug.Log("Jugador capturado. Reiniciando partida.");

        ReloadScene();
    }

    private void OnRestart(InputAction.CallbackContext context)
    {
        RestartFromBeginning();
    }

    public void RestartFromBeginning()
    {
        if (isRestarting)
            return;

        CheckpointManager.ResetProgress();

        Debug.Log("Reinicio manual. Progreso eliminado.");

        ReloadScene();
    }

    private void ReloadScene()
    {
        isRestarting = true;
        gameOver = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}