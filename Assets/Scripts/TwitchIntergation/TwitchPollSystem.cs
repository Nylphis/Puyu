using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Net.Mail;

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
    public int newVoteIndex;

    public int pollAnswer;
    public bool isTimerGoing;

    public int numberOfMessagesGotten;

    public bool isInFirst;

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
        voteIndex = voteValue.IndexOf(voteGotten);
        newVoteIndex = voteIndex;
        isInFirst = false;

        if (votePlace.Count < 5)
        {
            if (votePlace.Count == 0)
            {
                votePlace.Add(voteIndex);
                UIUpdate();
            }

            if (!votePlace.Contains(voteIndex))
            {
                votePlace.Add(voteIndex);
                UIUpdate();
            }
        }
       //-------------------------------------------------------
        for (int j = votePlace.Count - 1; j >= 0; j--)
        {

            Debug.Log(j);
            Debug.Log(voteValue[voteIndex] + " " + voteCount[voteIndex]);
            Debug.Log(voteValue[votePlace[j]] + " " + voteCount[votePlace[j]]);

            if (j >= votePlace.Count) 
            {
                UIUpdate();
                break;
            }

            if (voteCount[voteIndex] > voteCount[votePlace[j]]) 
            {
                Debug.Log("more than");
                if (j == 0)
                {
                    isInFirst = true;
                    Debug.Log("top");
                    PollUpdate(j);
                    j++;
                }
            }

            if (voteCount[voteIndex] <= voteCount[votePlace[j]] && voteIndex != votePlace[j])
            {
                Debug.Log("less than");


                if (!isInFirst)
                {
                    j++;

                    newVoteIndex = votePlace[j];
                    votePlace[j] = voteIndex;
                    voteIndex = newVoteIndex;

                    for (int k = j; k < votePlace.Count - 1; k++)
                    {
                        j++;
                        PollUpdate(j);
                    }
                    /*
                    j++;
                    Debug.Log(j);

                    newVoteIndex = votePlace[j];
                    votePlace[j] = voteIndex;
                    voteIndex = newVoteIndex;

                    j++;
                    Debug.Log(j);*/
                }
                /*
                if (voteCount[voteIndex] != voteCount[votePlace[j]])
                {
                    PollUpdate(j);
                }*/

                if (isInFirst)
                {
                    PollUpdate(j);
                    for (int k = j; k < votePlace.Count - 1; k++)
                    {
                        j++;
                        PollUpdate(j);
                    }/*
                    //voteIndex = votePlace[j];
                    PollUpdate(j);

                    j++;
                    Debug.Log(j);
                    //voteIndex = votePlace[j];//+2
                    PollUpdate(j);

                    //----
                    j++;
                    Debug.Log(j);
                    //voteIndex = votePlace[j];//+2
                    PollUpdate(j);*/
                }


                break;
            }
        }
        UIUpdate();
    }

    public void PollUpdate(int j)
    {
        if (voteCount[voteIndex] <= voteCount[votePlace[j]] || j == 0 && voteIndex != votePlace[j])
        {
            Debug.Log("hello :)");
            Debug.Log(voteValue[voteIndex] + " " + voteCount[voteIndex]);
            Debug.Log(voteValue[votePlace[j]] + " " + voteCount[votePlace[j]]);
            newVoteIndex = votePlace[j];
            votePlace[j] = voteIndex;
            voteIndex = newVoteIndex;
            //superIndex = newVoteIndex;

            votePlacementText[j].gameObject.GetComponent<RectTransform>().anchoredPosition -= Vector2.up * 5;
            votePlacementText[j].gameObject.GetComponent<RectTransform>().localRotation = Quaternion.Euler(15, 0, 0);

            UIUpdate();
        }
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
            catch (ArgumentOutOfRangeException) 
            {
                numberOfMessagesGotten++;
                voteValue.Add(-1);
                voteCount.Add(0);
                votePlace.Add(0);
                namePodium.Add("");
                OnPollTimerGoing(false);
            }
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
