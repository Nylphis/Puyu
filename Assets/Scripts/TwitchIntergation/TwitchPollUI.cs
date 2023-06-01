using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
//using UnityEditor.U2D;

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

    public int i;
    public int j;
    public int w;
    public int state;

    public bool chatWon;

    public float waitTimeBetweenUsernames;
    float alpha;
    float intensity;

    public List<string> winnersUsernames = new List<string>();

    public void Start()
    {
        pollTimerSpeed = 360 / pollBaseTime;
        InitializePoll();
    }

    public void InitializePoll()
    {
        state = 0;
        UI.alpha = 0f;
        alpha = 0f;
        intensity = 0f;
        pollTimer = pollBaseTime;
        pollIsUp = true;
        pollTimerIsUp = true;
        winnersTimeOnUI = winnersBaseTimeOnUI;
        winnerPrompt.SetActive(false);
        i = 0;
        j = 0;
        w = 0;
    }

    public void OnChatPollMessage(string pChatter, string pMessage)
    {
        if (player.tag == "PollTrigger" && !pollTimerIsUp && pMessage.Contains("!Code"))
        {
            ChatTextMessageUI = Instantiate(TextUI, ChatMessageUI.transform);
            ChatTextMessageUI.transform.GetComponent<Text>().text = pChatter.Substring(0, pChatter.Length - 1) + " : " + pMessage;
        }
    }

    public void Update()
    {
        switch (state)
        {
            case 0:
                if (player.tag == "PollTrigger")
                {
                    state++;
                }
                break;

            case 1:
                PollSticker();
                if (pollIsUp)
                {
                    pollAnwerReceiver?.Invoke(player.GetComponent<Interaction>().pollAnswer);
                    pollIsUp = false;

                    state++;
                }
                break;

            case 2:
                PollSticker();
                UI.alpha += 0.1f * Time.deltaTime;

                if (UI.alpha >= 1f)
                {
                    state++;
                    pollTimerIsUp = false;
                }
                break;

            case 3:
                PollSticker();
                PollTimerInAction();

                if (pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(false);
                    pollTimerIsUp = true;
                    pollIsUp = true;
                    state++;
                }

                if (!pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(true);
                }
                break;

            case 4:
                try
                {
                    bridge.transform.localRotation = Quaternion.RotateTowards(bridge.transform.localRotation, Quaternion.Euler(0, bridgeRotation, 0), 5);
                }
                catch (UnassignedReferenceException) { }

                winnersTimeOnUI -= Time.deltaTime;
                waitTimeBetweenUsernames -= Time.deltaTime;

                if (waitTimeBetweenUsernames < 0 && chatWon)
                {
                    waitTimeBetweenUsernames = (10 + winnersUsernames.Count) / (winnersUsernames.Count * 2 + 1);
                    if(winnersUsernames.Count > w)
                    {
                        w++;
                        WinnersUsernameScrolling();
                    }

                }

                if (winnersTimeOnUI <= 0)
                {
                    state++;
                }

                break;

            case 5:
                UI.alpha -= 0.25f * Time.deltaTime;

                if (UI.alpha <= 0)
                {
                    state++;
                }
                break;

            case 6:
                InitializePoll();
                break;

            default:
                break;
        }
    }


    public void PollSticker()
    {
        pollSticker.SetActive(true);

        if(alpha < 1) 
        {
            alpha += 0.15f * Time.deltaTime;

            baseColor = new Color(alpha + 127f / 255f, alpha + 127f / 255f, alpha + 127f / 255f, alpha);
            pollSticker.GetComponent<Image>().color = baseColor;

            pollSticker.GetComponent<Image>().material.SetColor("_EmissionColor", baseColor * intensity);
        }

        if (alpha > 0.5f && intensity < 5)
        {
            intensity += 0.25f * Time.deltaTime;

            pollSticker.GetComponent<Image>().material.SetColor("_EmissionColor", baseColor * intensity);
        }
    }

    public void PollTimerInAction()
    {
        pollTimer -= Time.deltaTime;

        pollTimerNeedleUI.transform.localRotation = Quaternion.AngleAxis(pollTimer * pollTimerSpeed, Vector3.forward);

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

        winnersUsernames = namesOfWinners;
        chatWon = hasWon;

        if (!hasWon)
        {
            winnerPrompt.GetComponent<Text>().text = (int)percentageOfVotes + "% du chat ont voté pour le !Code :" + codeWinner + "\n"
                                                        + "Malheureusement, vous n'avez pas reussi a trouver la solution" + "\n"
                                                        + "Essayer encore une fois!";
            winnersTimeOnUI = winnersBaseTimeOnUI;
        }

        if (hasWon)
        {
            winnerPrompt.GetComponent<Text>().text = (int)percentageOfVotes + "% du chat ont voté pour le !Code :" + codeWinner + "\n"
                                                        + "Bravo, vous avez reussi a trouver la solution!" + "\n"
                                                        + "Voici les " + namesOfWinners.Count + " gangnants qui ont voté pour la bonne solution" + "\n";


            bridge = GameObject.Find(player.GetComponent<Interaction>().pollAnswer.ToString()).transform.GetChild(0).gameObject;
            bridgeRotation = bridge.transform.localRotation.y * 127 - 90;

            winnersTimeOnUI = winnersBaseTimeOnUI + (10 + winnersUsernames.Count) / (winnersUsernames.Count * 2 + 1);
        }
    }

    public void WinnersUsernameScrolling()
    {
        winnersUsernameUI = Instantiate(UsernameTextUI, winnerPrompt.transform);
        winnersUsernameUI.GetComponent<Text>().text = winnersUsernames[i].Substring(0, winnersUsernames[i].Length - 1) + " [n°" + (i + 1) + "]";
        winnersUsernameUI.GetComponent<WinnerUsernameMessage>().speed = winnersUsernames.Count + 10;
        if (i < 7)
        {
            j = 6 - i;
        }

        winnersUsernameUI.GetComponent<Text>().fontSize = 12 + j;

        i++;
    }
}
