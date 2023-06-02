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

    public Collider[] hitColliders;
    public Vector3 pos;
    public Quaternion rot;
    public Vector3 sca;
    public float rotato;

    public float rangeInteractionModifier;

    private void Awake()
    {
        playerActionsAsset = new ThirdPersonActionsAsset();
        sca = new Vector3(2, 1, 2);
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
        rotato = Quaternion.ToEulerAngles(this.gameObject.transform.rotation).y;

        pos = new Vector3(Mathf.Sin(rotato) * rangeInteractionModifier, 0, Mathf.Cos(rotato) * rangeInteractionModifier);
        rot = Quaternion.Euler(0, rotato / Mathf.PI * 180 + 45, 0);

        hitColliders = Physics.OverlapBox(this.gameObject.transform.position + pos, sca, rot, layerMask, QueryTriggerInteraction.Collide);
        interactUI.enabled = false;

        if (hitColliders.Length > 0)
        {
            if (hitColliders[0].transform.tag == "PollTrigger")
            {
                interactUI.enabled = true;
                interactUI.text = "Interagir avec:" + "\n" +
                                  "terminal de controle" + "\n" +
                                  "(permet par vote chat de faire bouger la plateforme par commande)" + "\n" +
                                  "[!Code *inserer code*]";
            }

            if (hitColliders[0].transform.tag == "Torch")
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


        if (hitColliders[0].transform.tag == "PollTrigger")
        {
            if (inTrigger)
            {
                pollAnswer = int.Parse(objectHit.transform.name);
                this.gameObject.tag = "PollTrigger";
            }
        }

        if (hitColliders[0].transform.tag == "Torch")
        {
            objectHit.transform.GetChild(0).gameObject.SetActive(true);
            objectHit.transform.GetChild(1).gameObject.SetActive(true);
        }

    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Respawn")
        {
            this.gameObject.transform.position = collision.transform.GetChild(0).position;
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

    public void OnDrawGizmos()
    {
        Debug.Log(pos);

        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(this.gameObject.transform.position + pos, rot, sca);
        Gizmos.DrawWireCube(Vector3.zero, sca * 2);
    }
}
