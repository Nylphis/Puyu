using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    //input field
    private ThirdPersonActionsAsset playerActionsAsset;

    public float interactionMaxDistance;
    public LayerMask layerMask;

    private void Awake()
    {
        playerActionsAsset = new ThirdPersonActionsAsset();
    }

    private void OnEnable()
    {
        playerActionsAsset.PlayerAction.Interact.started += Interact;
        playerActionsAsset.PlayerAction.Enable();
    }

    private void OnDisable()
    {
        playerActionsAsset.PlayerAction.Interact.started -= Interact;
        playerActionsAsset.PlayerAction.Disable();
    }
    private void Interact(InputAction.CallbackContext obj)
    {
        Debug.Log("Interact");

        // Creates a Ray from the mouse position
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hitObject;
        if (Physics.Raycast(ray, out hitObject, interactionMaxDistance, layerMask))
        {
            // The Ray hit something!
            Debug.Log("Hit!");

            if(hitObject.transform.tag == "Torch")
            {
                Debug.Log("Torch HIT!");

                if(hitObject.transform.GetChild(0).gameObject.activeInHierarchy == true)
                {
                    hitObject.transform.GetChild(0).gameObject.SetActive(false);
                    hitObject.transform.GetChild(1).gameObject.SetActive(false);
                }
                else
                {
                    hitObject.transform.GetChild(0).gameObject.SetActive(true);
                    hitObject.transform.GetChild(1).gameObject.SetActive(true);
                }
            }
        }
    }
}
