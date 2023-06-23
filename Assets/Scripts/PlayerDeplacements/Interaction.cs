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

    public UnityEvent<bool> IsRespawning;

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

    public GameObject outlinedGameObject;
    public Material[] materials;
    public Material outlineMaterial;
    public Material replacementMaterial;
    public bool isOutlined;
    public bool isTorch;

    public float followerBaseTime;
    public float followerTimer;

    public AudioClip torchInteract;
    public AudioClip platformInteract;
    public AudioClip fountainInteract;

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
        rot = Quaternion.Euler(0, rotato / Mathf.PI * 180, 0);

        hitColliders = Physics.OverlapBox(this.gameObject.transform.position + pos, sca, rot, layerMask, QueryTriggerInteraction.Collide);


        if (outlinedGameObject != null)
        {
            OutlineUpdate();
        }

        if (outlinedGameObject == null || hitColliders.Length == 0)
        {
            isOutlined = false;
            interactUI.enabled = false;
        }

        if (hitColliders.Length > 0)
        {
            OnInteractUI();
        }

        followerTimer -= Time.deltaTime;
    }

    public void OutlineUpdate()
    {
        if (hitColliders.Length == 0)
        {
            isOutlined = false;
            interactUI.enabled = false;
        }

        materials = new Material[2];

        replacementMaterial = null;

        if (hitColliders.Length > 0)
        {
            if (outlinedGameObject != hitColliders[0].gameObject)
            {
                isOutlined = false;
                interactUI.enabled = false;
            }

            if (outlinedGameObject == hitColliders[0].gameObject)
            {
                if (hitColliders[0].transform.tag == "PollTrigger") replacementMaterial = outlineMaterial;
                if (hitColliders[0].transform.tag == "Torch" && !hitColliders[0].transform.GetChild(0).gameObject.activeInHierarchy) replacementMaterial = outlineMaterial;
                if (hitColliders[0].transform.tag == "Fountain" && followerTimer <= 0) replacementMaterial = outlineMaterial;
            }
        }

        if (isTorch && !isOutlined)
        {
            for (int i = 0; i < 2; i++)
            {
                if (replacementMaterial == null) materials = new Material[1];
                materials[0] = outlinedGameObject.transform.GetChild(2).transform.GetChild(i).GetComponent<Renderer>().material;
                if (replacementMaterial != null) materials[1] = replacementMaterial;
                outlinedGameObject.transform.GetChild(2).transform.GetChild(i).GetComponent<Renderer>().materials = materials;
            }
        }

        if (!isTorch && !isOutlined)
        {
            for(int i = 0; i < 2; i++)
            {
                if (replacementMaterial == null) materials = new Material[1];
                materials[0] = outlinedGameObject.transform.GetChild(i).GetComponent<Renderer>().material;
                if (replacementMaterial != null) materials[1] = replacementMaterial;
                outlinedGameObject.transform.GetChild(i).GetComponent<Renderer>().materials = materials;
            }
        }

        if (isOutlined) interactUI.enabled = true;
        if (!isOutlined) interactUI.enabled = false;
    }

    public void OnInteractUI()
    {
        if (hitColliders[0].transform.tag == "PollTrigger")
        {
            if (hitColliders[0].gameObject != outlinedGameObject)
            {
                interactUI.text = "Maintenir la touche [i] pour plus d'informations" + "\n" +
                                  "\n" +
                                  "Permet d'activer la plateforme pour accéder à la torche" + "\n" +
                                  "Interagir permet d'activer un sondage" + "\n" +
                                  "Les Esprits doivent voter le bon code à la majorité";

                outlinedGameObject = hitColliders[0].gameObject;
                isTorch = false;
            }

            CanInteractUI?.Invoke(hitColliders[0].gameObject);
        }

        if (hitColliders[0].transform.tag == "Torch" && !hitColliders[0].transform.GetChild(0).gameObject.activeInHierarchy)
        {
            if (hitColliders[0].gameObject != outlinedGameObject)
            {
                interactUI.text = "Maintenir la touche [i] pour plus d'informations" + "\n" +
                                  "\n" +
                                  "Permet d'allumer la torche | Appuyez sur R pour éteindre toutes les torches" + "\n" +
                                  "Les torches ont un ordre d'activation pour résoudre l'énigme" + "\n" +
                                  "Demandez aux Esprits dans quel ordre les torches doivent être allumées selon le symbole lumineux";

                outlinedGameObject = hitColliders[0].gameObject;
                isTorch = true;
            }

            CanInteractUI?.Invoke(hitColliders[0].gameObject);
        }

        if (hitColliders[0].transform.tag == "Fountain" && followerTimer <= 0)
        {
            if (hitColliders[0].gameObject != outlinedGameObject)
            {
                interactUI.text = "Maintenir la touche [i] pour plus d'informations" + "\n" +
                                  "\n" +
                                  "Permet d'invoquer des petites fées qui vous guident aux cristaux" + "\n" +
                                  "Activer la fontaine envoie les fées uniquement sur les cristaux liés à cet étage" + "\n" +
                                  "Cependant, après activation, les fontaines ont un temps pendant lequel vous ne pouvez plus les réactiver";

                outlinedGameObject = hitColliders[0].gameObject;
                isTorch = false;
            }

            CanInteractUI?.Invoke(hitColliders[0].gameObject);
        }
    }

    private void Interact(InputAction.CallbackContext obj)
    {
        Debug.Log("Interact");


        if (hitColliders[0].transform.tag == "PollTrigger")
        {
            OnInteractAction?.Invoke(true);
            pollAnswer = int.Parse(hitColliders[0].transform.name);
            isOutlined = false;
            interactUI.enabled = false;
            AudioSource.PlayClipAtPoint(platformInteract, outlinedGameObject.transform.position);
        }

        if (hitColliders[0].transform.tag == "Torch")
        {
            hitColliders[0].transform.GetChild(0).gameObject.SetActive(true);
            hitColliders[0].transform.GetChild(1).gameObject.SetActive(true);
            isOutlined = false;
            interactUI.enabled = false;
            AudioSource.PlayClipAtPoint(torchInteract, outlinedGameObject.transform.position);
        }

        if (hitColliders[0].transform.tag == "Fountain")
        {
            for (int i = 0; i < hitColliders[0].transform.GetChild(1).transform.childCount; i++)
            {
                hitColliders[0].transform.GetChild(1).GetChild(i).GetComponent<InstanciateFollower>().SpawnFollower();
            }

            isOutlined = false;
            interactUI.enabled = false;
            followerTimer = followerBaseTime;
            AudioSource.PlayClipAtPoint(fountainInteract, outlinedGameObject.transform.position);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Respawn")
        {
            this.gameObject.GetComponent<CharacterController>().enabled = false;
            this.gameObject.transform.position = other.transform.GetChild(0).transform.position;
            IsRespawning?.Invoke(true);
            this.gameObject.GetComponent<CharacterController>().enabled = true;
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(this.gameObject.transform.position + pos, rot, sca);
        Gizmos.DrawWireCube(Vector3.zero, sca * 2);
    }
}
