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

    public bool yes;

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
            if (j >= votePlace.Count) 
            {
                UIUpdate();
                break;
            }

            if (voteCount[voteIndex] > voteCount[votePlace[j]] || voteIndex == votePlace[j]) 
            {
                if(j == 0)
                {
                    PollUpdate(j);
                }

            }  // moves forward

            Debug.Log("VVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVV");

            if (voteCount[voteIndex] <= voteCount[votePlace[j]] && voteIndex != votePlace[j])
            {
                //faire full update
                // probleme concernant ajouter au 3 eme vote et qu il depasse le 2 eme, le 3 eme vote = 2 eme ce qui n est pas normal

                if (!yes) // faire des test :)
                {

                    PollUpdate(j);

                    voteIndex = votePlace[j];
                }

                PollUpdate(j + 1);

                voteIndex = votePlace[j + 1];
                PollUpdate(j + 1);

                voteIndex = votePlace[j + 2];
                PollUpdate(j + 2);

                if (voteIndex != votePlace[j])
                {

                }
                

                break;
            }
        }
        UIUpdate();
    }

    public void PollUpdate(int j)
    {
        Debug.Log("**********************************************");
        Debug.Log(voteValue[newVoteIndex]);
        Debug.Log(voteValue[votePlace[j]]);
        newVoteIndex = votePlace[j];
        Debug.Log(voteValue[newVoteIndex]);

        Debug.Log("------------------------------------");

        Debug.Log(voteValue[votePlace[j]]);
        Debug.Log(voteValue[voteIndex]);
        votePlace[j] = voteIndex;
        Debug.Log(voteValue[votePlace[j]]);

        Debug.Log("------------------------------------");

        Debug.Log(voteValue[voteIndex]);
        voteIndex = newVoteIndex;
        Debug.Log(voteValue[newVoteIndex]);



        votePlacementText[j].gameObject.GetComponent<RectTransform>().anchoredPosition -= Vector2.up * 5;
        votePlacementText[j].gameObject.GetComponent<RectTransform>().localRotation = Quaternion.Euler(15, 0, 0);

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
