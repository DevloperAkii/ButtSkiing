using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainGameSceneController : MonoBehaviour{

    public static UnityEvent TimerOver = new UnityEvent();
    public static UnityEvent PlayerDied = new UnityEvent();
    public static UnityEvent PlayerFinished = new UnityEvent();
    public static UnityEvent<float> AdditionalTimePickedUp = new UnityEvent<float>();

    public static UnityEvent GotoMainMenu = new UnityEvent();
    public static UnityEvent QuitGame = new UnityEvent();

    [Header("UI References")]
    [SerializeField]
    private GameObject GameOverScreen;
    [SerializeField]
    private GameObject PauseMenuScreen;
    [SerializeField]
    private GameObject GameWinScreen;

    [Header("Input Action Renfrences")]
    [SerializeField]
    private InputActionReference pauseAction;

    [Header("Additiomal Settings")]
    [SerializeField]
    private int mainMenuSceneIndex = 0;

    private bool alreadyInAction = false;

    private void Start(){
        Time.timeScale = 1.0f; // Ensure time scale is normal at the start of the game

        PauseMenuScreen.SetActive(false);
        GameWinScreen.SetActive(false);
        GameOverScreen.SetActive(false);

        alreadyInAction = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable(){
        TimerOver.AddListener(GameOver);
        PlayerDied.AddListener(GameOver);
        GotoMainMenu.AddListener(OnGotoMainMenu);
        PlayerFinished.AddListener(OnPlayerFinish);

        QuitGame.AddListener(GameQuit);

        pauseAction.action.started += OnPauseAction;
    }

    private void OnDisable(){
        TimerOver.RemoveListener(GameOver);
        PlayerDied.RemoveListener(GameOver);
        GotoMainMenu.RemoveListener(OnGotoMainMenu);
        PlayerFinished.RemoveListener(OnPlayerFinish);

        QuitGame.RemoveListener(GameQuit);

        pauseAction.action.started -= OnPauseAction;
    }
    private void OnPlayerFinish(){
        if (!alreadyInAction){
            GameWinScreen.SetActive(true);
            alreadyInAction = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void OnPauseAction(InputAction.CallbackContext obj){
        if (obj.started){
            if (!PauseMenuScreen.activeInHierarchy){
                if(!alreadyInAction) { 
                    Time.timeScale = 0.0f; // Pause the time scale to pause the game
                    PauseMenuScreen.SetActive(true);

                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }
            else{
                Time.timeScale = 1.0f; // Pause the time scale to pause the game
                PauseMenuScreen.SetActive(false);

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
    private void OnGotoMainMenu()
    {
        // Load main menu scene
        Time.timeScale = 1f; // Ensure time is resumed
        SceneManager.LoadScene(mainMenuSceneIndex, LoadSceneMode.Single);
    }

    private void GameOver(){
        if (!alreadyInAction){
            GameOverScreen.SetActive(true);
            alreadyInAction = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void GameQuit(){
        Application.Quit();
    }

}
