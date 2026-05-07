using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameFinishScreenController : MonoBehaviour {
    [Header("Button References")]
    [SerializeField]
    private Button RestartButton;
    [SerializeField]
    private Button MainMenuButton;

    private void OnEnable()
    {
        RestartButton.onClick.AddListener(OnRestartButtonClicked);
        MainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
    }
    private void OnDisable()
    {
        RestartButton.onClick.RemoveListener(OnRestartButtonClicked);
        MainMenuButton.onClick.RemoveListener(OnMainMenuButtonClicked);
    }
    private void OnRestartButtonClicked()
    {
        // Resume the game
        Time.timeScale = 1f; // Resume time
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single); // Reload the current scene
    }
    private void OnMainMenuButtonClicked()
    {
        MainGameSceneController.GotoMainMenu.Invoke();
    }
}
