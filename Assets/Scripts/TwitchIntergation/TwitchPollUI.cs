using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class TwitchPollUI : MonoBehaviour
{
    public UnityEvent<bool> OnPollTimerGoing;

    public GameObject player;
    public CanvasGroup UI;

    public GameObject ChatMessageUI;
    public GameObject TextUI;
    public GameObject ChatTextMessageUI;

    public GameObject pollSticker;
    public GameObject pollTimerUI;
    public GameObject pollTimerNeedleUI;

    public GameObject winnersUsernameUI;

    public Color baseColor;

    public float pollBaseTime;
    public float pollTimer;
    public float pollTimerSpeed;

    public bool pollIsUp;
    public bool pollTimerIsUp;

    public float winnersBaseTimeOnUI;
    public float winnersTimeOnUI;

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
        winnersUsernameUI.SetActive(false);
    }

    public void OnChatPollMessage(string pChatter, string pMessage)
    {
        if (player.tag == "PollTrigger" && !pollTimerIsUp)
        {
            ChatTextMessageUI = Instantiate(TextUI, ChatMessageUI.transform);
            ChatTextMessageUI.transform.GetComponent<Text>().text = pChatter + " : " + pMessage;
        }
    }

    public void Update()
    {
        if(player.tag == "PollTrigger")
        {
            pollIsUp = false;

            if (UI.alpha < 1f)
            {
                UI.alpha += 0.05f * Time.deltaTime;
                winnersTimeOnUI = winnersBaseTimeOnUI;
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

        if (pollTimerIsUp && winnersTimeOnUI > 0)
        {
            winnersTimeOnUI -= Time.deltaTime;
        }

        if (pollTimerIsUp && winnersTimeOnUI <= 0)
        {
            player.tag = "Player";
            InitializePoll();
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

        if (alpha > 0.5f && intensity < 5)
        {
            intensity += 0.25f * Time.deltaTime;

            baseColor = new Color(alpha + 127f / 255f, alpha + 127f / 255f, alpha + 127f / 255f, alpha);
            pollSticker.GetComponent<Image>().color = baseColor;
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

    public void HasChatWon(bool hasWon, List<string> namesOfWinners)
    {
        if (!hasWon)
        {
            winnersUsernameUI.SetActive(true);

            winnersUsernameUI.GetComponent<Text>().text = "Sadly, you didn't manage to find the solution" + "\n" + "Better luck next time!";
        }

        if (hasWon)
        {
            winnersUsernameUI.SetActive(true);

            winnersUsernameUI.GetComponent<Text>().text = "Congratulations for finding the solution!" + "\n" + "Here are the winners:" + "\n";

            for (int i = 0; i < namesOfWinners.Count; i++)
            {
                winnersUsernameUI.GetComponent<Text>().text += " | " + namesOfWinners[i];
            }
        }
    }
}
