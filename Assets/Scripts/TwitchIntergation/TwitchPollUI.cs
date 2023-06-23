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

    public RectTransform backgroundImage;
    public Vector3 baseImagePosition;
    public GameObject ChatMessageUI;
    public GameObject TextUI;
    public GameObject ChatTextMessageUI;

    public Image pollSticker;
    public Image pollTimerUI;
    public Image pollTimerNeedleUI;

    public Text winnerPrompt;
    public Image promptBackground;
    public Text UsernameTextUI;
    public Text winnersUsernameUI;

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

    public float timer;

    public bool chatWon;

    public float waitTimeBetweenUsernames;
    float alpha;
    float intensity;

    bool triggered;

    public float speed;
    public bool animStarted;

    public List<string> winnersUsernames = new List<string>();

    public GameObject ready;
    public GameObject go;

    public AudioClip bridgeApearingAudio;

    public void Start()
    {
        pollTimerSpeed = 360 / pollBaseTime;
        baseImagePosition = backgroundImage.anchoredPosition3D;
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        InitializePoll();
    }

    public void InitializePoll()
    {
        timer = 5;
        animStarted = false;
        state = 0;
        UI.alpha = 0f;
        alpha = 0f;
        intensity = 0f;
        pollTimer = pollBaseTime;
        pollIsUp = true;
        pollTimerIsUp = true;
        winnersTimeOnUI = winnersBaseTimeOnUI;
        winnerPrompt.enabled = false;
        promptBackground.enabled = false;
        backgroundImage.anchoredPosition3D = baseImagePosition;
        pollTimerUI.gameObject.SetActive(true);
        ready.SetActive(false);
        go.SetActive(false);
        i = 0;
        j = 0;
        w = 0;

        try
        {
            bridge = GameObject.Find(player.GetComponent<Interaction>().pollAnswer.ToString()).transform.GetChild(0).gameObject;
        } 
        catch(NullReferenceException) { }

    }

    public void OnInteractAction(bool isTriggered)
    {
        triggered = isTriggered;
    }

    public void OnChatPollMessage(string pChatter, string pMessage)
    {
        if (triggered && !pollTimerIsUp && pMessage.Contains("!Code"))
        {
            ChatTextMessageUI = Instantiate(TextUI, ChatMessageUI.transform);
            ChatTextMessageUI.transform.GetComponent<Text>().text = pChatter.Substring(0, pChatter.Length - 1) + "  " + Regex.Match(pMessage, @"\d+").Value;
        }
    }

    public void Update()
    {
        switch (state)
        {
            case 0:
                if (triggered)
                {
                    InitializePoll();
                    ready.SetActive(true);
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
                UI.alpha += 0.2f * Time.deltaTime * speed;
                backgroundImage.anchoredPosition3D += Vector3.forward * Time.deltaTime * 7.5f * speed;

                if (UI.alpha >= 1f && backgroundImage.anchoredPosition3D.z >= 20)
                {
                    backgroundImage.anchoredPosition3D -= Vector3.right * 1000;
                    state++;
                    pollTimerIsUp = false;

                    ready.SetActive(false);
                    go.SetActive(true);
                }
                break;

            case 3:
                PollSticker();
                PollTimerInAction();

                if (!pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(true);
                }

                if (pollTimerIsUp)
                {
                    OnPollTimerGoing?.Invoke(false);
                    pollTimerIsUp = true;
                    pollIsUp = true;

                    ready.SetActive(false);
                    go.SetActive(false);
                    timer = 5;
                    state++;
                    pollTimerUI.gameObject.SetActive(false);
                }
                break;

            case 4:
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

                if (chatWon)
                {
                    timer -= Time.deltaTime;

                    Debug.Log(bridge.transform.childCount);

                    if (timer > 0)
                    {
                        if (bridge.transform.childCount == 0 && !animStarted)
                        {
                            bridge.GetComponent<StartShaderAnimation>().StartAnim();
                            AudioSource.PlayClipAtPoint(bridgeApearingAudio, bridge.transform.position);
                            animStarted = true;
                        }

                        if (bridge.transform.childCount > 0)
                        {
                            bridge.transform.GetChild(0).gameObject.GetComponent<Animator>().enabled = true;
                        }
                    }
                    if (timer <= 0)
                    {
                        if (bridge.transform.childCount == 0 && animStarted)
                        {
                            bridge.GetComponent<StartShaderAnimation>().EndAnim();
                            animStarted = false;
                        }
                        if (bridge.transform.childCount > 0)
                        {
                            bridge.transform.GetChild(0).gameObject.GetComponent<Animator>().enabled = false;
                        }
                    }
                }

                if (!chatWon)
                {
                    winnersTimeOnUI -= Time.deltaTime;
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
                state = 0;
                triggered = false;
                InitializePoll();
                break;

            default:
                break;
        }
    }

    public void PollSticker()
    {
        if(alpha < 1) 
        {
            alpha += 0.15f * Time.deltaTime * speed;

            baseColor = new Color(alpha + 127f / 255f, alpha + 127f / 255f, alpha + 127f / 255f, alpha);
            pollSticker.color = baseColor;

            pollSticker.material.SetColor("_EmissionColor", baseColor * intensity);
        }

        if (alpha > 0.5f && intensity < 5)
        {
            intensity += 0.25f * Time.deltaTime * speed;

            pollSticker.material.SetColor("_EmissionColor", baseColor * intensity);
        }
    }

    public void PollTimerInAction()
    {
        pollTimer -= Time.deltaTime;
        pollTimerNeedleUI.transform.localRotation = Quaternion.AngleAxis(pollTimer * pollTimerSpeed, Vector3.forward);

        if (pollTimer <= pollBaseTime / 4)
        {
            pollTimerUI.color = new Color(1, 1f - pollTimer/ (pollBaseTime / 4f), 1f - pollTimer / (pollBaseTime / 4f));
        }

        if(pollTimer < 0)
        {
            pollTimerIsUp = true;
        }
    }

    public void HasChatWon(bool hasWon, List<string> namesOfWinners, int codeWinner, float percentageOfVotes)
    {
        winnerPrompt.enabled = true;
        promptBackground.enabled = true;
        winnersUsernames = namesOfWinners;
        chatWon = hasWon;

        if (!hasWon)
        {
            winnerPrompt.text = (int)percentageOfVotes + " °/o du chat ont voté pour le code " + codeWinner + "\n"
                                                        + "Malheureusement," + "\n"
                                                        + "vous n'avez pas trouvé la solution" + "\n"
                                                        + "Essayez encore une fois!";

            if(codeWinner < 0 && percentageOfVotes < 0) winnerPrompt.text = "Malheureusement" + "\n" + "personne n'a voté" + "\n" + ":'(";
        }

        if (hasWon)
        {
            winnerPrompt.text = (int)percentageOfVotes + "°/o du chat ont voté pour le code :" + codeWinner + "\n"
                                                        + "Bien joué! " + "\n" 
                                                        + "Vous avez trouvé la bonne solution!" + "\n"
                                                        + "Voici les " + namesOfWinners.Count + "\n" 
                                                        + " personnes qui ont voté pour la solution";

            bridge.transform.parent.tag = "Untagged";
            winnersTimeOnUI = winnersBaseTimeOnUI + (10 + winnersUsernames.Count) / (winnersUsernames.Count * 2 + 1);
        }
    }

    public void WinnersUsernameScrolling()
    {
        winnersUsernameUI = Instantiate(UsernameTextUI, winnerPrompt.transform);
        winnersUsernameUI.enabled = false;
        winnersUsernameUI.text = winnersUsernames[i].Substring(0, winnersUsernames[i].Length - 1) + " [n°" + (i + 1) + "]";
        winnersUsernameUI.GetComponent<WinnerUsernameMessage>().speed = winnersUsernames.Count + 10;
        if (i < 7)
        {
            j = 6 - i;
        }

        winnersUsernameUI.fontSize = 12 + j;
        i++;
    }
}
