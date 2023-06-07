using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.ProBuilder.Shapes;

public class Interaction : MonoBehaviour
{
    public UnityEvent<bool> OnInteractAction;

    public UnityEvent<GameObject> CanInteractUI;

    private ThirdPersonActionsAsset playerActionsAsset;

    public float interactionMaxDistance;
    public LayerMask layerMask;
    public bool inTrigger;
    public int pollAnswer;
    public Text interactUI;

    public Collider[] hitColliders;
    public Vector3 pos;
    public Quaternion rot;
    public Vector3 sca;
    public float rotato;
    public Rigidbody rb;

    public float rangeInteractionModifier;

    public GameObject dddd;
    private void Awake()
    {
        playerActionsAsset = new ThirdPersonActionsAsset();
        rb = this.gameObject.GetComponent<Rigidbody>();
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
                CanInteractUI?.Invoke(hitColliders[0].gameObject);
                interactUI.enabled = true;
                interactUI.text = "Permet de tourner la plateforme pour acceder a la torche" + "\n" +
                                  "Active un strawpoll, le chat doit voter le bon code a la majorite";
            }

            if (hitColliders[0].transform.tag == "Torch" && !hitColliders[0].transform.GetChild(0).gameObject.activeInHierarchy)
            {
                CanInteractUI?.Invoke(hitColliders[0].gameObject);
                interactUI.enabled = true;
                interactUI.text = "Permet d'allumer la torche" + "\n" +
                                  "Les torches ont un ordre d'activation pour resoudre l'enigme";
            }
        }
    }

    private void Interact(InputAction.CallbackContext obj)
    {
        Debug.Log("Interact");


        if (hitColliders[0].transform.tag == "PollTrigger")
        {
            OnInteractAction?.Invoke(true);
            pollAnswer = int.Parse(hitColliders[0].transform.name);
        }

        if (hitColliders[0].transform.tag == "Torch")
        {
            hitColliders[0].transform.GetChild(0).gameObject.SetActive(true);
            hitColliders[0].transform.GetChild(1).gameObject.SetActive(true);
        }

    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Respawn" && rb.velocity.y < -11f)
        {
            this.gameObject.transform.position = other.transform.GetChild(0).position;
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(this.gameObject.transform.position + pos, rot, sca);
        Gizmos.DrawWireCube(Vector3.zero, sca * 2);
    }
}
