using TMPro;
using UnityEngine;

public class SettingsMenuScreenController : MonoBehaviour{
    [SerializeField]
    private TMP_Dropdown modeDropdown;

    private void OnEnable(){
        modeDropdown.onValueChanged.AddListener(OnModeChanged);
        
    }
    private void OnDisable(){
        modeDropdown.onValueChanged.RemoveListener(OnModeChanged);
    }

    private void OnModeChanged(int index){
        switch (modeDropdown.options[index].text)
        {
            case "Fullscreen":
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.ExclusiveFullScreen);
                break;
            case "Windowed Borderless":
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
                break;
            case "Windowed":
                Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                break;
        }
    }
}
