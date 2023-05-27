using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using UnityEditor.U2D;

public class TwitchPollUI : MonoBehaviour
{
    public UnityEvent<bool> OnPollTimerGoing;
    public UnityEvent<int> pollAnwerReceiver;

    public GameObject player;
    public CanvasGroup UI;

    public GameObject ChatMessageUI;
    public GameObject TextUI;
    public GameObject ChatTextMessageUI;

    public GameObject pollSticker;
    public GameObject pollTimerUI;
    public GameObject pollTimerNeedleUI;

    public GameObject winnerPrompt;
    public GameObject UsernameTextUI;
    public GameObject winnersUsernameUI;

    public GameObject bridge;

    public Color baseColor;

    public float pollBaseTime;
    public float pollTimer;
    public float pollTimerSpeed;

    public bool pollIsUp;
    public bool pollTimerIsUp;

    public float winnersBaseTimeOnUI;
    public float winnersTimeOnUI;

    public float bridgeRotation;

    public int j;

    public void Start()
    {
        InitializePoll();
    }

    public void InitializePoll()
    {
        UI.alpha = 0f;
        alpha = 0f;
        intensity = 0f;
        pollTimer = pollBaseTime;
        pollIsUp = true;
        pollTimerIsUp = true;
        baseColor = new Color(127 / 255, 127 / 255, 127 / 255);
        pollSticker.GetComponent<Image>().color = baseColor;
        pollSticker.GetComponent<Image>().material.SetColor("_EmissionColor", baseColor * intensity);
        StartTimer();
        winnersTimeOnUI = winnersBaseTimeOnUI;
        winnerPrompt.SetActive(false);
        j = 0;
    }

    public void OnChatPollMessage(string pChatter, string pMessage)
    {
        if (player.tag == "PollTrigger" && !pollTimerIsUp)
        {
            ChatTextMessageUI = Instantiate(TextUI, ChatMessageUI.transform);
            ChatTextMessageUI.transform.GetComponent<Text>().text = pChatter.Substring(0, pChatter.Length - 1) + " : " + pMessage;
        }
    }

    public void Update()
    {
        if (player.tag == "PollTrigger")
        {
            if (pollIsUp)
            {
                pollAnwerReceiver?.Invoke(player.GetComponent<Interaction>().pollAnswer);
            }

            pollIsUp = false;

            if (UI.alpha < 1f)
            {
                UI.alpha += 0.05f * Time.deltaTime;
            }

            if (alpha >= 1f)
            {
                pollTimerIsUp = false;
                PollTimerInAction();

                if (pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(false);
                }

                if (!pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(true);
                }

            }

            PollSticker();
        }

        try
        {
            bridge.transform.rotation = Quaternion.RotateTowards(bridge.transform.rotation, Quaternion.Euler(0, bridgeRotation, 0), 5);
        }
        catch (UnassignedReferenceException) { }

        if (player.tag == "Player" && pollIsUp)
        {
            if (winnersTimeOnUI >= 0)
            {
                winnersTimeOnUI -= Time.deltaTime;

            }

            if (winnersTimeOnUI <= 0 && UI.alpha > 0.1f)
            {
                UI.alpha -= 0.1f * Time.deltaTime;
            }

            if (UI.alpha <= 0.15f && UI.alpha > 0)
            {
                InitializePoll();
            }
        }
    }

    float alpha;
    float intensity;
    public void PollSticker()
    {

        pollSticker.SetActive(true);

        if(alpha < 1) 
        {
            alpha += 0.15f * Time.deltaTime;
        }

        baseColor = new Color(alpha + 127f / 255f, alpha + 127f / 255f, alpha + 127f / 255f, alpha);
        pollSticker.GetComponent<Image>().color = baseColor;

        if (alpha > 0.5f && intensity < 5)
        {
            intensity += 0.25f * Time.deltaTime;

            pollSticker.GetComponent<Image>().material.SetColor("_EmissionColor", baseColor * intensity);
        }
    }

    public void StartTimer()
    {
        pollTimerIsUp = false;
        pollTimerSpeed = 360 / pollBaseTime;
        pollTimer = pollBaseTime;
    }

    public void PollTimerInAction()
    {
        if (pollTimer > 0)
        {
            pollTimer -= Time.deltaTime;

            pollTimerNeedleUI.transform.localRotation = Quaternion.AngleAxis(pollTimer * pollTimerSpeed, Vector3.forward);
        }

        if (pollTimer <= pollBaseTime / 4)
        {
            pollTimerUI.GetComponent<Image>().color = new Color(1, 1f - pollTimer/ (pollBaseTime / 4f), 1f - pollTimer / (pollBaseTime / 4f));
        }

        if(pollTimer < 0)
        {
            pollTimerIsUp = true;
        }
    }

    public void HasChatWon(bool hasWon, List<string> namesOfWinners, int codeWinner, float percentageOfVotes)
    {
        player.tag = "Player";
        pollIsUp = true;
        winnerPrompt.SetActive(true);
        if (!hasWon)
        {
            winnerPrompt.GetComponent<Text>().text = (int)percentageOfVotes + "% of the chat has voted for the Code :" + codeWinner + "\n"
                                                        + "Sadly, you didn't manage to find the solution" + "\n"
                                                        + "Better luck next time!";
            winnersTimeOnUI = winnersBaseTimeOnUI;
        }

        if (hasWon)
        {
            winnerPrompt.GetComponent<Text>().text = (int)percentageOfVotes + "% of the chat has voted for the Code :" + codeWinner + "\n"
                                                        + "Congratulations for finding the solution!" + "\n"
                                                        + "Here are the " + namesOfWinners.Count +" winners who voted for the right answer:" + "\n";

            for (int i = 0; i < namesOfWinners.Count; i++)
            {
                winnersUsernameUI = Instantiate(UsernameTextUI, winnerPrompt.transform);
                winnersUsernameUI.GetComponent<Text>().text = namesOfWinners[i].Substring(0, namesOfWinners[i].Length - 1) +" [n°" + (i + 1) + "]";
                winnersUsernameUI.GetComponent<WinnerUsernameMessage>().speed = namesOfWinners.Count + 10;
                if ( i < 7)
                {
                    j = 6 - i;
                }

                winnersUsernameUI.GetComponent<Text>().fontSize = 12 + j;
            }
            bridge = GameObject.Find(player.GetComponent<Interaction>().pollAnswer.ToString()).transform.GetChild(0).gameObject;
            bridgeRotation = bridge.transform.rotation.y * 127 - 90;

            winnersTimeOnUI = winnersBaseTimeOnUI + (2 * namesOfWinners.Count / (namesOfWinners.Count + 10));
        }
    }
}
