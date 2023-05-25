using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnigmaScript : MonoBehaviour
{

    public List<GameObject> torches = new List<GameObject>();
    public List<int> order = new List<int>();
    public List<int> rightOrder = new List<int>();

    public GameObject door;

    public int activationOrder;
    public int rightOrderCheck;

    public void Start()
    {
        for(int i = 0; i < torches.Count; i++)
        {
            torches[i].transform.GetChild(1).gameObject.SetActive(false);
            torches[i].transform.GetChild(0).gameObject.SetActive(false);
            order[i] = 0;
        }

        activationOrder = 1;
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

        if(activationOrder > torches.Count)
        {
            activationOrder = 0;
            for(int j = 0; j < torches.Count; j++)
            {
                if (order[j] == rightOrder[j])
                {
                    rightOrderCheck++;
                }
            }

            if(rightOrderCheck == torches.Count)
            {
                door.GetComponent<DoorSystem>().activate = true;
            }

            if (rightOrderCheck != torches.Count)
            {
                for (int k = 0; k < torches.Count; k++)
                {
                    torches[k].transform.GetChild(0).gameObject.SetActive(false);
                    torches[k].transform.GetChild(1).gameObject.SetActive(false);
                    order[k] = 0;
                }
            }
        }
    }

    //purpleTorch = purpleTorch.transform.GetChild(0).gameObject;
}
