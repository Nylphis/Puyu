using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TwitchPollSystem : MonoBehaviour
{
    public GameObject TextPlacement;
    public List<Text> votePlacementText = new List<Text>();

    public List<int> voteValue = new List<int>();
    public List<int> voteCount = new List<int>();
    public List<int> votePlace = new List<int>();

    public int voteIndex;

    public void Awake()
    {
        votePlace = new List<int>() {};

        for(int i = 0;i < 5; i++)
        {
            votePlacementText.Add(TextPlacement.transform.GetChild(i).GetComponent<Text>());
        }

    }

    public void OnPollCodeMessage(int voteGotten)
    {
        Debug.Log(voteGotten);
        RegisterVote(voteGotten);
        PollSystem(voteGotten);
    }

    public void RegisterVote(int voteGotten)
    {
        if (voteValue.Contains(voteGotten))
        {
            voteIndex = voteValue.IndexOf(voteGotten);

            voteCount[voteIndex] += 1;
        }

        if (!voteValue.Contains(voteGotten))
        {
            voteValue.Add(voteGotten);
            voteCount.Add(1);
        }
    }

    public void PollSystem(int voteGotten)
    {

        Debug.Log("PollingVote");
        voteIndex = voteValue.IndexOf(voteGotten);



        if (votePlace.Count < 5)
        {
            Debug.Log("PlacesLeft");

            if (votePlace.Count == 0)
            {
                votePlace.Add(voteIndex);
            }

            if (!votePlace.Contains(voteIndex))
            {
                Debug.Log("Isn't Taken");
                votePlace.Add(voteIndex);
                UIUpdate();
            }
        }

        for (int j = votePlace.Count - 1; j >= 0; j--)
        {
            Debug.Log(j);

            if (voteCount[voteIndex] < voteCount[votePlace[j]])
            {
                Debug.Log("Count isn't bigger");

                if (j < votePlace.Count && voteValue[voteIndex] != voteValue[votePlace[j + 1]])
                {
                    PollUpdate(j + 1);
                }

                j = -1;
            }

            if (voteCount[voteIndex] >= voteCount[votePlace[j]])
            {
                Debug.Log("Count goes forward");
                if (j == 0 && voteValue[voteIndex] != voteValue[votePlace[j]])
                {
                    Debug.Log("Count is first");
                    PollUpdate(j);
                }
            }
        }

        UIUpdate();
    }

    public void PollUpdate(int j)
    {
        for (int i = votePlace.Count - 2; i >= j; i--)
        {
            if (voteValue[votePlace[i]] != voteValue[voteIndex])
            {
                votePlace[i + 1] = votePlace[i];
            }

            if (voteValue[votePlace[i]] == voteValue[voteIndex])
            {
                Debug.Log("Same Value");
            }
        }
        votePlace[j] = voteIndex;
        UIUpdate();
    }

    public void UIUpdate()
    {
        for(int i = 0; i < 5; i++)
        {
            votePlacementText[i].text = i + 1 + ".Code : " + voteValue[votePlace[i]] + " (" + voteCount[votePlace[i]] + ")";
        }
    }
}
