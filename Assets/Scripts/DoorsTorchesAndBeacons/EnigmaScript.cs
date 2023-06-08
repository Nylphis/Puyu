using System.Collections;
using System.Collections.Generic;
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

    public int activationOrder;
    public int rightOrderCheck;

    public void Start()
    {
        this.gameObject.GetComponent<DoorSystem>().enabled = false;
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
                this.gameObject.GetComponent<DoorSystem>().activate = true;
            }

            if (rightOrderCheck != torches.Count)
            {
                for (int k = 0; k < torches.Count; k++)
                {
                    torches[k].transform.GetChild(0).gameObject.SetActive(false);
                    torches[k].transform.GetChild(1).gameObject.SetActive(false);
                    order[k] = 0;
                    rightOrderCheck = 0;
                }
                activatedTorches.Clear();
            }
        }
    }
}
