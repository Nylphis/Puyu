using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Interaction : MonoBehaviour
{
    //input field
    private ThirdPersonActionsAsset playerActionsAsset;

    public float interactionMaxDistance;
    public LayerMask layerMask;
    public bool inTrigger;
    public int pollAnswer;
    public RaycastHit objectHit;
    public Text interactUI;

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

    public void Update()
    {
        interactUI.enabled = false;

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out objectHit, interactionMaxDistance, layerMask))
        {
            if (objectHit.transform.tag == "PollTrigger" && inTrigger)
            {
                interactUI.enabled = true;
                interactUI.text = "Interagir avec:" + "\n" +
                                  "terminal de controle" + "\n" +
                                  "(permet par vote chat de faire bouger la plateforme par commande)" + "\n" +
                                  "[!Code *inserer code*]";
            }

            if (objectHit.transform.tag == "Torch")
            {
                interactUI.enabled = true;
                interactUI.text = "Interagir avec:" + "\n" +
                                  "torche" + "\n" +
                                  "(permet d'allumer la torche)" + "\n" +
                                  "(allume les torches dans le bon ordre";
            }
        }
    }

    private void Interact(InputAction.CallbackContext obj)
    {
        Debug.Log("Interact");


        if (objectHit.transform.tag == "PollTrigger")
        {
            if (inTrigger)
            {
                pollAnswer = int.Parse(objectHit.transform.name);
                this.gameObject.tag = "PollTrigger";
            }
        }

        if (objectHit.transform.tag == "Torch")
        {
            objectHit.transform.GetChild(0).gameObject.SetActive(true);
            objectHit.transform.GetChild(1).gameObject.SetActive(true);
        }

    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Respawn")
        {
            this.gameObject.transform.position = other.transform.GetChild(0).position;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "PollTrigger")
        {
            inTrigger = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        inTrigger = false;
    }
}
