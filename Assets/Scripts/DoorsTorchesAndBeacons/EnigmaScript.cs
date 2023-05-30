using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnigmaScript : MonoBehaviour
{

    public List<GameObject> torches = new List<GameObject>();
    public List<int> order = new List<int>();
    public List<int> rightOrder = new List<int>();

    public List<GameObject> enigmasAlreadyTriggered = new List<GameObject>();

    public GameObject door;

    public int activationOrder;
    public int rightOrderCheck;

    public void Start()
    {
        this.gameObject.GetComponent<DoorSystem>().enabled = false;
    }

    public void Initialize()
    {

        this.gameObject.GetComponent<DoorSystem>().activate = false;

        for (int i = 0; i < torches.Count; i++)
        {
            torches[i].transform.GetChild(1).gameObject.SetActive(false);
            torches[i].transform.GetChild(0).gameObject.SetActive(false);
            order[i] = 0;
        }

        activationOrder = 1;
    }

    public void nextEnigmaHasTriggered(GameObject enigmaTrigger, List<GameObject> newTorches, List<int> newOrder, GameObject endDoor)
    {
        if (!enigmasAlreadyTriggered.Contains(enigmaTrigger) && rightOrderCheck == torches.Count)
        {
            enigmasAlreadyTriggered.Add(enigmaTrigger);
            torches = newTorches;
            rightOrder = newOrder;
            door = endDoor;

            this.gameObject.GetComponent<DoorSystem>().movingDoor = endDoor;
            this.gameObject.GetComponent<DoorSystem>().enabled = true;
            this.gameObject.GetComponent<DoorSystem>().Initialize();

            Initialize();
        }
    }

    public void Update()
    {
        for (int i = 0; i < torches.Count; i++)
        {
            if (torches[i].transform.GetChild(0).gameObject.activeInHierarchy && order[i] == 0)
            {
                order[i] = activationOrder;
                activationOrder++;
            }
        }

        if (activationOrder > torches.Count)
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
            }
        }
    }
}
