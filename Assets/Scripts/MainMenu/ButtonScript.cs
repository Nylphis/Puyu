using System.Collections;
using System.Diagnostics;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;
using Debug = UnityEngine.Debug;
using System;

public class ButtonScript : MonoBehaviour
{
    /*
        This script is made to be generic for every button, feel free to modify it as your wish and even change the structure of the code if you've found a better solution or 
        if it doesn't please you.
    */

    /// <summary>
    /// Main menu level string used for loading the main menu. This means you'll need to type in the editor text box, the name of the main menu level, ie: "mainmenu";
    /// </summary>
    public String mainScene;
    public GameObject levelLoader;

    private Animator animator;      //Get the animator of this button
    private bool disableOnce;       //Prevent sounds from other animations to play if it's the the right animation (like selected animation sounds that play when you play the press animation)
    private bool isAPanelSelected=false;      //To prevent the button animation to return to "deselected" when we press a settings button and have the settings menu's name highlighted when we are in the settings of this menu
    private Coroutine fadeoutCoroutine;
    private Coroutine selectedGOCoroutine;
    private Coroutine deactivatePanelCoroutine; 
    [SerializeField] private GameObject linkedPanel;

    //You can add more button type if needed, just don't forget to add cases in the SwitchMenu function and references in the MainMenuManager script if you need them to launch a new menu screen
    public enum ButtonType 
    {
        NewGame,
        Continue,
        Settings,
        Credits,
        Back,
        SelectionButton,        //Don't really need it but just in case
        Quit
    }
    
    [Tooltip("The type of button you want this button to be")]
    public ButtonType buttonType;       //Need to choose which type of button this button will be in the editor

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    
    void Update()
    {
        bool isCurrentSelectedObject = EventSystem.current.currentSelectedGameObject == gameObject;

        if (!isAPanelSelected)
        {
            animator.SetBool("selected", isCurrentSelectedObject);
            transform.GetChild(1).gameObject.SetActive(isCurrentSelectedObject);
        }

        if (!isCurrentSelectedObject)
        {
            if (buttonType == ButtonType.SelectionButton) //TODO - if the selected panel is the one attached to the button then it needs prevent the de-activation // && !linkedPanel.activeSelf good idea but problematic
            {
                DeActivatePanel();
            }
            return;
        }
        
        if (buttonType == ButtonType.SelectionButton)//TODO - Find something to prevent this to be called every frame // && !linkedPanel.activeSelf good idea but problematic
        {
            ActivatePanel();
        }
        
        if (Input.GetAxis ("Submit") == 1 || Input.GetMouseButtonUp(0))     //Using old Input System because I don't know how to do it with the new one
        {
            animator.SetBool("pressed", true);
        }
        else if (animator.GetBool ("pressed"))
        {
            animator.SetBool ("pressed", false);
            disableOnce = true;
        }
        
    }
    
    //TODO - Create function to be called in Update


    /// <summary>
    /// Play the sound passed in parameter. Here it's called in the animator
    /// </summary>
    /// <param name="whichSound"></param>
    public void PlaySound(AudioClip whichSound){
        if(disableOnce)
        {
            disableOnce = false;
        }
        else
        {
            GetComponentInParent<AudioSource>().PlayOneShot(whichSound);
        }
    }

    /// <summary>
    /// Used in the Event Trigger to select the button whenever it's hovered by the mouse
    /// </summary>
    public void SelectButtonMouse()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }
    
    /// <summary>
    /// Is here only to be called by the Submit and PointerClick event of a EventTrigger
    /// </summary>
    public void FadeOutMenu()
    {
        if (fadeoutCoroutine!=null)
            return;
        
        fadeoutCoroutine = StartCoroutine(FadeOutMenuCoroutine());
    }
    
    /// <summary>
    /// When a button is pressed it triggers all of the disappear animations of every button and fade out the logo and will also initiate menu switch
    /// </summary>
    IEnumerator FadeOutMenuCoroutine()
    {
        yield return new WaitForSeconds(0.2f);      //Little delay to make it smoother and also make the pressed button disappears last 
        transform.parent.GetComponent<Animator>().SetTrigger("exitMenu");        //Triggers the parent animator so that every image or text or everything except button can fade out in one call 
        
        //Find every animator in the actual Screen and then Trigger the exitTitleScreen variable.
        //That way it's called for every button in the screen and the order in the hierarchy doesn't matter anymore
        var buttonList = transform.parent.GetComponentsInChildren<ButtonScript>(); 
        foreach (var button in buttonList)
        {
            button.GetComponent<Animator>().SetTrigger("exitMenu");
            button.GetComponent<Animator>().SetBool("pressed",false);
            button.GetComponent<Animator>().SetBool("selected",false);
        }

        var saveSlotList = transform.parent.GetComponentsInChildren<SaveSlotScript>();
        foreach (var saveSlot in saveSlotList)
        {
            saveSlot.GetComponent<Animator>().SetTrigger("Disappear");
            saveSlot.GetComponent<Animator>().SetBool("selected",false);
            saveSlot.GetComponent<Animator>().SetBool("pressed",false);
        }
        
        yield return new WaitForSeconds(1f);        //Little delay to make it smoother
        SwitchMenu();       //Only call this if the button pressed is going to switch menu
        fadeoutCoroutine = null;
    }

    /// <summary>
    /// Depends on the button you've clicked on but it will start the fade in animation of the corresponding screen (i.e. Click on Settings button will make the Settings Screen appear)
    /// </summary>
    private void SwitchMenu()
    {
        //TODO - Find something better because it's not very generic and kinda make things complex for button that doesn't disappear (Non TitleScreen button like settings choices : audio, video, etc...)
        GameObject nextMenu = null;
        
        switch (buttonType)
        {
            /*case ButtonType.NewGame:
                levelLoader.GetComponent<LevelLoader>().LoadLevel(mainScene);
                break;
            */
            case ButtonType.Continue:
                nextMenu = MainMenuManager.instance.continueScreen;
                break;
            case ButtonType.Settings:
                nextMenu = MainMenuManager.instance.settingsScreen;
                break;
            case ButtonType.Credits:
                nextMenu = MainMenuManager.instance.creditsScreen;
                break;
            case ButtonType.Back:
                nextMenu = MainMenuManager.instance.titleScreen;
                break;
            case ButtonType.Quit:
                Application.Quit();
                break;
            default:
                break;
        }
        
        nextMenu.SetActive(true);       //Activate the next menu to be displayed
        nextMenu.GetComponent<Animator>().SetTrigger("enterMenu");      //Play the Fade In animation of the next screen
        
        var buttonListInNextMenu = nextMenu.GetComponentsInChildren<ButtonScript>();        //Get every buttons of the next screen 
        
        buttonListInNextMenu.First().GetComponent<Animator>().SetTrigger("enterMenu"); //I think it's useless but just in case I will keep this line for the moment //TODO
        EventSystem.current.SetSelectedGameObject(buttonListInNextMenu.First().gameObject);
        transform.parent.gameObject.SetActive(false);       //De-Activate the previous menu
    }


    /// <summary>
    /// Used when the button needs to select another GameObject (i.e. option panel)
    /// </summary>
    /// <param name="o"></param>
    public void SelectGameObject()
    {
        if (selectedGOCoroutine != null)
            return;
        
        
        selectedGOCoroutine = StartCoroutine(SelectGameObjectCoroutine(linkedPanel));       //Forced to do a Coroutine to let the press animation and sound finish themselves
    }

    /// <summary>
    /// Coroutine version of SelectGameObject | Used when the button needs to select another GameObject (i.e. option panel)
    /// </summary>
    /// <param name="o"></param>
    /// <returns></returns>
    IEnumerator SelectGameObjectCoroutine(GameObject o)
    {
        yield return new WaitForSeconds(0.2f);
        EventSystem.current.SetSelectedGameObject(o.transform.GetChild(0).gameObject);
        isAPanelSelected = true;
        selectedGOCoroutine = null;
    }

    /// <summary>
    /// When a button is selected it shows the corresponding option panel
    /// </summary>
    /// <param name="o"></param>
    public void ActivatePanel()
    {
        linkedPanel.SetActive(true);
    }

    /// <summary>
    /// When a button is deselected it hides the corresponding option panel
    /// </summary>
    /// <param name="o"></param>
    public void DeActivatePanel()
    {
        if (deactivatePanelCoroutine != null)
            return;
        
        isAPanelSelected = false;
        deactivatePanelCoroutine = StartCoroutine(DeActivatePanelCoroutine(linkedPanel));        //Forced to do a Coroutine because the test occurs at the same time where I change the current selected object
    }
    
    /// <summary>
    /// Coroutine version of the DeActivatePanel function | When a button is deselected it hides the corresponding option panel
    /// </summary>
    /// <param name="o"></param>
    /// <returns></returns>
    IEnumerator DeActivatePanelCoroutine(GameObject o)
    {
        yield return new WaitForSeconds(0.023f);
        if (EventSystem.current.currentSelectedGameObject != null) //To avoid null references when clicking on something else than the current selected button
        {
            if (EventSystem.current.currentSelectedGameObject.TryGetComponent(typeof(ButtonScript),out var button)) //So that if we select another UI elements that is not a button, it doesn't de-activate (like if we select a slider when when press the Audio button) 
                o.SetActive(false);
        }
        
        deactivatePanelCoroutine = null; 
            
    }
}
