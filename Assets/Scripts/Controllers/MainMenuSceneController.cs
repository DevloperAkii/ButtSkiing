using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuSceneController : MonoBehaviour
{
    [SerializeField]
    private Button start_button;
    [SerializeField]
    private Button settings_button;
    [SerializeField]
    private Button quit_button;

    [Header("Additional References")]
    [SerializeField]
    private GameObject settings_menu;

    [Header("Additional Settings")]
    [SerializeField]
    private int sceneIndex = 1;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnEnable(){
        start_button.onClick.AddListener(OnStartButtonClicked);
        settings_button.onClick.AddListener(OnSettingsButtonClicked);
        quit_button.onClick.AddListener(OnQuitButtonClicked);
    }

    private void OnDisable(){
        start_button.onClick.RemoveListener(OnStartButtonClicked);
        settings_button.onClick.RemoveListener(OnSettingsButtonClicked);
        quit_button.onClick.RemoveListener(OnQuitButtonClicked);
    }

    private void OnStartButtonClicked(){
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);
    }
    private void OnSettingsButtonClicked(){
        // pop the settings menu
        if(!settings_menu.activeInHierarchy){
            settings_menu.SetActive(true);
        } else {
            settings_menu.SetActive(false);
        }
    }
    private void OnQuitButtonClicked(){
        // maybe save some game data before quitting
        Application.Quit();
    }
}
