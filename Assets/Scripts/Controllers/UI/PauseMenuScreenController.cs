using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuScreenController : MonoBehaviour{
    [Header("Button References")]
    [SerializeField]
    private Button ResumeButton;
    [SerializeField]
    private Button MainMenuButton;
    [SerializeField]
    private Button QuitButton;

    private void OnEnable(){
        ResumeButton.onClick.AddListener(OnResumeButtonClicked);
        MainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
        QuitButton.onClick.AddListener(OnQuitButtonClicked);
    }
    private void OnDisable(){
        ResumeButton.onClick.RemoveListener(OnResumeButtonClicked);
        MainMenuButton.onClick.RemoveListener(OnMainMenuButtonClicked);
        QuitButton.onClick.RemoveListener(OnQuitButtonClicked);
    }
    private void OnResumeButtonClicked(){
        // Resume the game
        Time.timeScale = 1f; // Resume time
        gameObject.SetActive(false); // Hide pause menu
    }
    private void OnMainMenuButtonClicked(){
        MainGameSceneController.GotoMainMenu.Invoke();
    }
    private void OnQuitButtonClicked(){
        MainGameSceneController.QuitGame.Invoke();
    }
}
