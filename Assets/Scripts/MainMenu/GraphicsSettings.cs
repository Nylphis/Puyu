using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GraphicsSettings : MonoBehaviour
{
    public TMP_Dropdown resolutionsDropdown; //Drop in here the "Dropdown_Resolution" gameObject
    public TMP_Dropdown windowTypeDropdown; //Drop in here the "Dropdown_WindowType" gameObject

    private Resolution[] resolutions; //Will be used to store every resolutions in Unity
    private Array fullScreenModeValues = System.Enum.GetValues(typeof(FullScreenMode));

    private void Start() //Right at the start we initialize the choices in the Dropdown_Resolution
    {
        SetResolutionDropDown();
        SetScreenModeDropdown();
    }

    /// <summary>
    /// Function used to set or unset the fullscreen -- Used only with the Toggle_Fullscreen
    /// </summary>
    /// <param name="isFullScreen"></param>
    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    /// <summary>
    /// Function used to initialize the Dropdown_WindowType options
    /// </summary>
    /// <param name="screenModeInt"></param>
    public void SetScreenModeDropdown()
    {
        string[] fullScreenModes = System.Enum.GetNames(typeof(FullScreenMode));

        int currentScreenModeIndex = 0;
        windowTypeDropdown.ClearOptions();
        
        List<string> options = new List<string>();

        for (int i = 0; i < fullScreenModes.Length; i++)
        {
            string option = fullScreenModes[i];
            options.Add(option);

            if ((FullScreenMode)fullScreenModeValues.GetValue(i) == Screen.fullScreenMode)
            {
                currentScreenModeIndex = i;
            }
        }
        
        windowTypeDropdown.AddOptions(options);
        windowTypeDropdown.value = currentScreenModeIndex;
        windowTypeDropdown.RefreshShownValue();
    }

    /// <summary>
    /// Function used to set the screen type of the game -- Used only with the Dropdown_WindowType
    /// </summary>
    public void SetScreenMode()
    {
        FullScreenMode fullScreenMode = (FullScreenMode)fullScreenModeValues.GetValue(windowTypeDropdown.value);
        Screen.fullScreenMode = fullScreenMode;
    }
    
    /// <summary>
    /// Function used to initialize the Dropdown_Resolution options
    /// </summary>
    public void SetResolutionDropDown()
    {
        resolutions = Screen.resolutions;

        int currentResolutionIndex = 0;
        resolutionsDropdown.ClearOptions();

        List<string> options = new List<string>();

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionsDropdown.AddOptions(options);
        resolutionsDropdown.value = currentResolutionIndex;
        resolutionsDropdown.RefreshShownValue();
    }

    /// <summary>
    /// Function used to set the chosen resolution
    /// </summary>
    public void SetResolution()
    {
        Resolution resolution = resolutions[resolutionsDropdown.value];
        Screen.SetResolution(resolution.width,resolution.height,Screen.fullScreenMode);
    }
    
}
