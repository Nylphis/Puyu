using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SettingsInputListener : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        InputManager.instance.cancel.started += SelectButton;       //Only with New input System
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SelectButton(InputAction.CallbackContext context)      //Only with New input System
    {
        if (EventSystem.current.currentSelectedGameObject == null)
            return;

        if (!EventSystem.current.currentSelectedGameObject.TryGetComponent(typeof(ButtonScript), out var button) && gameObject.activeSelf)
        {
            string[] stringArray = gameObject.name.Split('_', StringSplitOptions.None);
            string buttonName = stringArray[0];
            EventSystem.current.SetSelectedGameObject(GameObject.Find("Button_"+buttonName));
        }
        
        Debug.Log("BACK");
        
    }
    
}
