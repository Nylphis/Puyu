using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager instance; //Created a singleton to avoid messy references in the inspector. There's inspector references only on this script and every other script can access it

    public GameObject titleScreen;
    public GameObject newGameScreen;
    public GameObject continueScreen;
    public GameObject settingsScreen;
    public GameObject creditsScreen;

    void Awake()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
