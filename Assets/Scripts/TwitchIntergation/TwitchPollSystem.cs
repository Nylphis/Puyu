using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TwitchPollSystem : MonoBehaviour
{
    public List<int> voteValue = new List<int>();
    public List<int> voteCount = new List<int>();
    public List<int> votePlace = new List<int>();

    public int voteIndex;

    public void Awake()
    {
        votePlace= new List<int>(5) { 0, 0, 0, 0, 0 };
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

        for (int j = votePlace.Count - 1; j >= 0; j--)
        {
            Debug.Log(j);

            if (voteCount[voteIndex] < voteCount[votePlace[j]])
            {
                Debug.Log("Count isn't bigger");

                if(j + 1 < votePlace.Count)
                {
                    PollUpdate(j + 1);
                }

                j = -1;
            }

            if (voteCount[voteIndex] >= voteCount[votePlace[j]])
            {
                Debug.Log("Count goes forward");
                if (j == 0)
                {
                    Debug.Log("Count is first");
                    PollUpdate(j);
                }
            }
        }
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
    }
}
