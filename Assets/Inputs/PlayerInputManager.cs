using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInputManager : MonoBehaviour
{
    //input fields
    [Header("Script references")]
    [SerializeField] NewTPSController newTPSController;
    private PlayerActionAsset playerActionAsset;
    private PlayerActionAsset.PlayerActionsActions movement;

    private Vector2 horizontalInput;
    private Vector2 mouseInput;

    private void Awake()
    {
        playerActionAsset = new PlayerActionAsset();
        movement = playerActionAsset.PlayerActions;

        movement.Move.performed += context => horizontalInput = context.ReadValue<Vector2>();

        movement.Jump.started += _nothing => newTPSController.OnJumpPressed(); // the "_nothing" is just a discard variable, because we do not need anything here

        movement.Run.started += _nothing => newTPSController.OnRunPressed(); // the "_nothing" is just a discard variable, because we do not need anything here

        movement.Look.performed += context => mouseInput = context.ReadValue<Vector2>(); //method with the mouseX and mouse Y action map (should work with a controller)
    }
    private void Update()
    {
        newTPSController.ReceiveInput(horizontalInput);
    }
    private void OnEnable()
    {
        playerActionAsset.Enable();
    }

    private void OnDisable()
    {
        playerActionAsset.Disable();
    }
}
