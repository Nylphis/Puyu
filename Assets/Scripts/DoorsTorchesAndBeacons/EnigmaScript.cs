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
    public GameObject thisSymbol;

    public int activationOrder;
    public int rightOrderCheck;
    public bool hasFailed;
    public float baseIntensity;
    public float intensity;
    public float speed;
    public void Start()
    {
        this.gameObject.GetComponent<DoorSystem>().enabled = false;

        torchBaseColor = torchMaterial.GetColor("_EmissionColor");
        intensity = baseIntensity;
        torchColor = new Vector4(torchBaseColor.r, torchBaseColor.g, torchBaseColor.b);
        torchMaterial.SetColor("_EmissionColor", torchBaseColor * intensity);


    }

    public void Initialize()
    {
        order.Clear();
        activatedTorches.Clear();

        this.gameObject.GetComponent<DoorSystem>().activate = false;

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
        if (!enigmasAlreadyTriggered.Contains(enigmaTrigger[0]) && this.gameObject.GetComponent<DoorSystem>().activate)
        {
            enigmasAlreadyTriggered.Add(enigmaTrigger[0]);
            torches = newTorches;
            symbols= newSymbols;
            rightOrder = newOrder;
            door = enigmaTrigger[1];

            this.gameObject.GetComponent<DoorSystem>().movingDoor = enigmaTrigger[1];
            this.gameObject.GetComponent<DoorSystem>().enabled = true;
            this.gameObject.GetComponent<DoorSystem>().Initialize();

            Initialize();

            hasFailed = false;
            intensity = baseIntensity;
            torchMaterial.SetColor("_EmissionColor", torchColor * intensity);
            torchColor = new Vector4(torchBaseColor.r, torchBaseColor.g, torchBaseColor.b);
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

                thisSymbol = Instantiate(tccp[symbols[i] - 1], torches[i].transform.position + Vector3.up * 8, torches[i].transform.rotation, this.transform);
                thisSymbol.transform.GetChild(0).GetComponent<TextMeshPro>().text = activationOrder.ToString();
            }
        }

        if (activationOrder == torches.Count)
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
                this.gameObject.GetComponent<DoorSystem>().activate = true;
            }

            if (rightOrderCheck != torches.Count)
            {
                hasFailed = true;
            }
        }

        if(hasFailed)
        {
            if (intensity == baseIntensity) { SymbolRigidbody(); }

            LightsFadingAnimation();
        }

        if (intensity == 0)
        {
            for (int k = 0; k < torches.Count; k++)
            {
                torches[k].transform.GetChild(0).gameObject.SetActive(false);
                torches[k].transform.GetChild(1).gameObject.SetActive(false);
                order[k] = 0;
                rightOrderCheck = 0;
            }

            activatedTorches.Clear();
            hasFailed = false;
            intensity = baseIntensity;
            torchColor = new Vector4(torchBaseColor.r, torchBaseColor.g, torchBaseColor.b);
            torchMaterial.SetColor("_EmissionColor", torchBaseColor);

            for(int i = 0; i < this.transform.childCount; i++)
            {
                Destroy(this.transform.GetChild(i).gameObject);
            }
        }
    }

    public void SymbolRigidbody()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            this.transform.GetChild(i).gameObject.GetComponent<Rigidbody>().isKinematic = false;
            this.transform.GetChild(i).gameObject.transform.Rotate(Random.Range(-15f, 15f), Random.Range(-15f, 15f), Random.Range(-15f, 15f), Space.Self);
            this.transform.GetChild(i).gameObject.GetComponent<Rigidbody>().AddRelativeForce(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f), ForceMode.VelocityChange);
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
