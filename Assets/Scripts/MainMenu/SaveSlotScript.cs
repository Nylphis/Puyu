using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SaveSlotScript : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float animationDuration;
    public bool playAnimation = false;

    private float elapsedTime;
    private float centerYPos;
    private float originYPos;
    [HideInInspector] public bool isSelected;
    [HideInInspector] public Animator animator;
    private List<SaveSlotScript> saveSlotList = new List<SaveSlotScript>();
    private Button button;
    private Navigation originalNav;
    Navigation customNav = new Navigation();

    private void Awake()
    {
        button = GetComponent<Button>();
        originalNav = button.navigation;
    }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        originYPos = transform.localPosition.y;
        centerYPos = -14f; //It's the position of the second SaveSlot which is approximately in the center
    }

    // Update is called once per frame
    void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            animator.SetBool("selected", true);
        }
        else
        {
            animator.SetBool("selected", false);
        }
        
        ExpandSaveSlotAnimation(); //In the update because of the Lerp
        RetractSaveSlotAnimation(); //In the update because of the Lerp
        
        Debug.Log(InputManager.instance.navigate.enabled); 
    }
    
    /// <summary>
    /// Animate with code the movement of the save slot from it's original position to the center of the screen
    /// </summary>
    private void ExpandSaveSlotAnimation()
    {
        if (!playAnimation)
        {
            elapsedTime = 0f;
            return;
        }

        if (isSelected)
            return;

        if (transform.localPosition.y == centerYPos)
        {
            playAnimation = false;
            isSelected = true;
            animator.SetBool("pressed", true);
            button.navigation = customNav;
            return;
        }
        elapsedTime += Time.deltaTime;
        transform.localPosition = new Vector3(transform.localPosition.x,Mathf.Lerp(originYPos, centerYPos, elapsedTime/animationDuration),transform.localPosition.z);
    }

    /// <summary>
    /// Animate with code the movement of the save slot from the center of the screen to it's original position
    /// </summary>
    private void RetractSaveSlotAnimation()
    {
        if (!playAnimation)
        {
            elapsedTime = 0f;
            return;
        }

        if (!isSelected)
            return;

        if (transform.localPosition.y == originYPos)
        {
            playAnimation = false;
            isSelected = false;
            return;
        }
        elapsedTime += Time.deltaTime;
        transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Lerp(centerYPos, originYPos, elapsedTime/animationDuration), transform.localPosition.z);
        button.navigation = originalNav;
    }

    /// <summary>
    /// Start the Expand animation with the movement of the save slot to the center. Also make all other SaveSlots Disappear.
    /// </summary>
    public void Expand() //We don't set the pressed bool in the animator because we want the save slot to move in the center before it expand
    {
        if (isSelected) //TODO - Will launch the game when we press it another time
            return;
        
        //TODO - Prevent from clicking on another save slot if the expand animation is playing

        playAnimation = true;
        
        saveSlotList.Clear();
        
        foreach (var saveSlotScript in transform.parent.GetComponentsInChildren<SaveSlotScript>())
        {
            saveSlotList.Add(saveSlotScript);
        }

        saveSlotList.Remove(this);
        
        foreach (var saveSlot in saveSlotList)
        {
            saveSlot.animator.SetTrigger("Disappear");
        }
        
        InputManager.instance.navigate.Disable(); //BUG - Doesn't work - Maybe create a pool of Save Slot and make this script a manager
    }

    /// <summary>
    /// Start the Retract animation
    /// </summary>
    public void Retract() //The playAnimation will be set to false at the end of the SlotRetract animation
    {
        animator.SetBool("pressed", false);
    }

    public void Select()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    /// <summary>
    /// Is called at the end of the SlotRetract animation. Make all other SaveSlots ReAppear
    /// </summary>
    public void SetPlayAnimation()
    {
        playAnimation = true;
        
        saveSlotList.Clear();
        
        foreach (var saveSlotScript in transform.parent.GetComponentsInChildren<SaveSlotScript>())
        {
            saveSlotList.Add(saveSlotScript);
        }

        saveSlotList.Remove(this);
        
        foreach (var saveSlot in saveSlotList)
        {
            saveSlot.animator.SetTrigger("Appear");
        }
        
        InputManager.instance.navigate.Enable(); //BUG - Doesn't work
        
    }
}
