using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnigmaScript : MonoBehaviour
{

    public List<GameObject> torches = new List<GameObject>();
    public List<int> symbols = new List<int>();

    public List<int> order = new List<int>();
    public List<int> rightOrder = new List<int>();

    public List<GameObject> enigmasAlreadyTriggered = new List<GameObject>();
    public List<GameObject> activatedTorches = new List<GameObject>();
    public GameObject door;

    public Material torchMaterial;

    public Color torchBaseColor;
    public Vector4 torchColor;

    public List<GameObject> tccp;
    public GameObject enigmaGarbageCollector;
    public GameObject thisSymbol;
    public int count;

    public int activationOrder;
    public int rightOrderCheck;
    public bool hasFailed;
    public float baseIntensity;
    public float intensity;
    public float speed;

    public float timer;

    public GameObject player;

    public AudioClip enigmaSuccess;
    public AudioClip enigmaFail;
    public AudioClip torchDeactivate;

    public void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").gameObject;
    }

    public void Initialize()
    {
        timer = 5;
        order.Clear();
        activatedTorches.Clear();

        hasFailed = false;
        intensity = baseIntensity;
        torchColor = new Vector4(torchBaseColor.r, torchBaseColor.g, torchBaseColor.b);
        torchMaterial.SetColor("_EmissionColor", torchBaseColor * intensity * 8);

        for (int i = 0; i < torches.Count; i++)
        {
            torches[i].transform.GetChild(1).gameObject.SetActive(false);
            torches[i].transform.GetChild(0).gameObject.SetActive(false);
            order.Add(0);
        }

        activationOrder = 0;
    }

    public void nextEnigmaHasTriggered(List<GameObject> enigmaTrigger, List<GameObject> newTorches, List<int> newSymbols, List<int> newOrder)
    {
        if (!enigmasAlreadyTriggered.Contains(enigmaTrigger[0]))
        {
            Initialize();

            enigmasAlreadyTriggered.Add(enigmaTrigger[0]);
            torches = newTorches;
            symbols = newSymbols;
            rightOrder = newOrder;
            door = enigmaTrigger[1];

            Initialize();
        }
    }

    public void Update()
    {
        for (int i = 0; i < torches.Count; i++)
        {
            if (torches[i].transform.GetChild(0).gameObject.activeInHierarchy && !activatedTorches.Contains(torches[i]))
            {
                order[activationOrder] = symbols[i];
                activationOrder++;
                activatedTorches.Add(torches[i]);

                thisSymbol = Instantiate(tccp[symbols[i] - 1], torches[i].transform.position + Vector3.up * 5.5f, torches[i].transform.rotation, this.transform);
                thisSymbol.transform.GetChild(0).GetComponent<TextMeshPro>().text = activationOrder.ToString();
            }
        }

        if (activationOrder == torches.Count || Input.GetKeyDown(KeyCode.R))
        {
            activationOrder = 0;
            for (int j = 0; j < torches.Count; j++)
            {
                if (order[j] == rightOrder[j])
                {
                    rightOrderCheck++;
                }
            }

            if (rightOrderCheck == torches.Count)
            {
                hasFailed = false;
                if (door != null && timer > 0)
                {
                    timer -= Time.deltaTime;
                    door.gameObject.GetComponent<Animator>().enabled = true;

                    AudioSource.PlayClipAtPoint(enigmaSuccess, player.transform.position);

                }
            }

            if (rightOrderCheck != torches.Count)
            {
                hasFailed = true;
            }
        }

        if(hasFailed)
        {
            TextSymbolPlacementUpdate();
            LightsFadingAnimation();
        }

        if (intensity == 0)
        {
            AudioSource.PlayClipAtPoint(enigmaFail, player.transform.position);

            for (int k = 0; k < torches.Count; k++)
            {
                AudioSource.PlayClipAtPoint(torchDeactivate, torches[k].transform.position);
                torches[k].transform.GetChild(0).gameObject.SetActive(false);
                torches[k].transform.GetChild(1).gameObject.SetActive(false);
                order[k] = 0;
                rightOrderCheck = 0;
            }

            TextParentingUpdate();
            SymbolRigidbody();
            GarbageCollectorCleanUp();

            activatedTorches.Clear();
            hasFailed = false;
            intensity = baseIntensity;
            torchColor = new Vector4(torchBaseColor.r, torchBaseColor.g, torchBaseColor.b);
            torchMaterial.SetColor("_EmissionColor", torchBaseColor * intensity * 8);
        }
    }

    public void TextSymbolPlacementUpdate()
    {
        count = this.transform.childCount;
        for (int i = count - activatedTorches.Count; i < count; i ++)
        {
            thisSymbol = this.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject;
            thisSymbol.GetComponent<TextMeshPro>().color = new Color(baseIntensity / (intensity + 1) - 1, 0, 0);
            thisSymbol.transform.localPosition = new Vector3(baseIntensity / (intensity + 1) - 1, thisSymbol.transform.localPosition.y, 0);
        }
    }

    public void TextParentingUpdate()
    {
        count = this.transform.childCount;
        for (int i = count - activatedTorches.Count; i < count; i++)
        {
            this.transform.GetChild(i).transform.GetChild(0).transform.SetParent(this.transform, true);
        }
    }

    public void SymbolRigidbody()
    {
        for (int i = 0; i < this.transform.childCount - activatedTorches.Count; i += 0)
        {
            thisSymbol = this.transform.GetChild(0).gameObject;

            thisSymbol.GetComponent<Rigidbody>().isKinematic = false;
            thisSymbol.transform.Rotate(Random.Range(-15f, 15f), Random.Range(-15f, 15f), Random.Range(-15f, 15f), Space.Self);
            thisSymbol.GetComponent<Rigidbody>().AddRelativeForce(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f), ForceMode.VelocityChange);
            thisSymbol.transform.SetParent(enigmaGarbageCollector.transform);
        }
    }

    public void GarbageCollectorCleanUp()
    {
        for(int i = torches.Count * 4; i < enigmaGarbageCollector.transform.childCount; i++)
        {
            Destroy(enigmaGarbageCollector.transform.GetChild(0).gameObject);
        }
    }

    public void LightsFadingAnimation()
    {
        if (intensity > 0)
        {
            intensity -= Time.deltaTime * speed;
            torchColor = new Vector4(torchBaseColor.r - intensity / baseIntensity, torchBaseColor.g - intensity / baseIntensity, torchBaseColor.b - intensity / baseIntensity);
            torchMaterial.SetColor("_EmissionColor", torchColor * intensity);
        }
        if (intensity < 0) intensity = 0;
    }
}
