using UnityEngine;
using UnityEngine.InputSystem;

public class GameDirector : MonoBehaviour
{
    public LevelManager levelManager;
    public AudioManager audioManager;
    public FXManager fxManager;
    public Player player;
    public UIManager uIManager;

    public GameState gameState;

    public CameraHolder cameraHolder;

    public static GameDirector instance { get; private set; }
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void LoadPersistanceData()
    {
        
    }

    private void Start()
    {
        uIManager.ShowMainMenu();
    }

    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartLevel();
        }
        /*if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            LoadPreviousLevel();
        }*/
    }
    public void RestartLevel()
    {
        gameState = GameState.GamePlay;
        levelManager.RestartLevelManager();
        player.RestartPlayer();
        audioManager.PlayAmbiance1AS();
        cameraHolder.ResetCameraPosition();    
    }

    public void LoadNextLevel()
    {
        levelManager.levelNo++;
        RestartLevel();
    }
    public void LoadPreviousLevel()
    {
        
    }

    public void LevelCompleted()
    {
        gameState = GameState.Win;
        audioManager.StopAmbiance1AS();
        uIManager.ShowWinUI();
        cameraHolder.ZoomCamera();
    }

    public void LevelFailed()
    {
        gameState = GameState.Lose;
        audioManager.StopAmbiance1AS();
        uIManager.ShowLoseUI();

    }
}

public enum GameState
{
    MainMenu,
    GamePlay,
    Win,
    Lose,
}