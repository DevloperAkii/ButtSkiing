using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CharacterCustomizer : MonoBehaviour
{
    [SerializeField]
    private CinemachineCamera customizationCamera;
    [SerializeField]
    private CinemachineCamera mainCamera;

    [SerializeField]
    private GameObject menuUI;
    [SerializeField]
    private GameObject CharacterSelectionUI;

    [SerializeField]
    private List<TMP_Dropdown> m_CustomizationsColors;
    [SerializeField]
    private List<Material> m_ModelMaterials;

    private bool m_inCustomization = false;

    private void Start()
    {
        menuUI.SetActive(true);
        mainCamera.gameObject.SetActive(true);
        customizationCamera.gameObject.SetActive(false);
        CharacterSelectionUI.SetActive(false);
    }

    private void Update()
    {
        Ray cameraRay = Camera.main.ScreenPointToRay(Mouse.current.position.value);
        if(!m_inCustomization)
        {
            if (Physics.Raycast(cameraRay, out RaycastHit hitInfo))
            {
                if (Mouse.current.leftButton.value > 0 && hitInfo.collider.CompareTag("Player"))
                {
                    menuUI.SetActive(false);
                    mainCamera.gameObject.SetActive(false);
                    customizationCamera.gameObject.SetActive(true);
                    CharacterSelectionUI.SetActive(true);
                    m_inCustomization = true;
                }
            }
        }
        else if(Keyboard.current.escapeKey.value > 0){
            ExitCustomiztion();
        }

        if (m_inCustomization){
            foreach(var customizationColor in m_CustomizationsColors)
            {
                switch (customizationColor.name)
                {
                    case "HairColors":
                        m_ModelMaterials[0].color = customizationColor.options[customizationColor.value].color;
                        break;
                    case "SkinColors":
                        m_ModelMaterials[1].color = customizationColor.options[customizationColor.value].color;
                        break;
                    case "ShirtColors":
                        m_ModelMaterials[2].color = customizationColor.options[customizationColor.value].color;
                        break;
                    case "JeansColors":
                        m_ModelMaterials[3].color = customizationColor.options[customizationColor.value].color;
                        break;
                    case "ShoeColors":
                        m_ModelMaterials[4].color = customizationColor.options[customizationColor.value].color;
                        break;
                }
            }
        }
    }

    public void ExitCustomiztion()
    {
        menuUI.SetActive(true);
        mainCamera.gameObject.SetActive(true);
        customizationCamera.gameObject.SetActive(false);
        CharacterSelectionUI.SetActive(false);
        m_inCustomization = false;
    }
}
