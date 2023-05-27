using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class TwitchPollSystem : MonoBehaviour
{
    public UnityEvent<bool, List<string>, int, float> HasChatWon;

    public GameObject TextPlacement;
    public List<Text> votePlacementText = new List<Text>();

    public List<int> voteValue = new List<int>();
    public List<int> voteCount = new List<int>();
    public List<int> votePlace = new List<int>();

    public List<string> namePodium = new List<string>();

    public int voteIndex;

    public int pollAnswer;
    public bool isTimerGoing;

    public int numberOfMessagesGotten;

    public void Awake()
    {
        votePlace = new List<int>() {};

        for(int i = 0; i < 5; i++)
        {
            votePlacementText.Add(TextPlacement.transform.GetChild(i).GetComponent<Text>());
        }
    }

    public void OnPollActivation()
    {
        votePlacementText[0].gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.right * 190;
        votePlacementText[1].gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.right * 210;
        votePlacementText[2].gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.right * 220;
        votePlacementText[3].gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.right * 230;
        votePlacementText[4].gameObject.GetComponent<RectTransform>().anchoredPosition += Vector2.right * 240;

        voteValue = new List<int>();
        voteCount = new List<int>();
        votePlace = new List<int>();

        namePodium = new List<string>();
        UIUpdate();
    }

    public void OnPollCodeMessage(int voteGotten, string pChatter)
    {
        Debug.Log(voteGotten);

        if(!isTimerGoing)
        {
            OnPollActivation();
        }

        if (isTimerGoing)
        {
            numberOfMessagesGotten++;
            RegisterVote(voteGotten, pChatter);
            PollSystem(voteGotten);
        }
    }

    public void RegisterVote(int voteGotten, string pChatter)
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

        if(voteGotten == pollAnswer)
        {
            if(!namePodium.Contains(pChatter))
            {
                namePodium.Add(pChatter);
            }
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
                votePlacementText[i].gameObject.GetComponent<RectTransform>().anchoredPosition -= Vector2.up * 5;
                votePlacementText[i].gameObject.GetComponent<RectTransform>().localRotation = Quaternion.Euler(15, 0, 0);
            }

            if (voteValue[votePlace[i]] == voteValue[voteIndex])
            {
                Debug.Log("Same Value");
            }
        }
        votePlace[j] = voteIndex;
        UIUpdate();
    }

    public void OnPollTimerGoing(bool timer)
    {
        isTimerGoing = timer;

        if (!isTimerGoing)
        {
            try
            {
                if (voteValue[votePlace[0]] == pollAnswer)
                {
                    HasChatWon?.Invoke(true, namePodium, voteValue[votePlace[0]], (float)(voteCount[votePlace[0]] / (float)numberOfMessagesGotten) * 100);
                }

                if (voteValue[votePlace[0]] != pollAnswer)
                {
                    HasChatWon?.Invoke(false, namePodium, voteValue[votePlace[0]], (float)(voteCount[votePlace[0]] / (float)numberOfMessagesGotten) * 100);
                }
            }
            catch (ArgumentOutOfRangeException) { }
        }
    }

    public void UIUpdate()
    {
        for(int i = 0; i < 5; i++)
        {
            try
            {
                votePlacementText[i].gameObject.GetComponent<RectTransform>().localRotation *= Quaternion.Euler(1, 1, 5);
                votePlacementText[i].text = i + 1 + ".Code : " + voteValue[votePlace[i]] + " (" + voteCount[votePlace[i]] + ")";
            }
            catch(ArgumentOutOfRangeException)
            {
                votePlacementText[i].text = i + 1 + ".              ";
            }
        }     
    }

    public void pollAnswerReceiver(int answer)
    {
        pollAnswer = answer;
        OnPollActivation();
    }
}
