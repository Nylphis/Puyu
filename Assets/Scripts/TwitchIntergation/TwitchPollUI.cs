using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TwitchPollUI : MonoBehaviour
{
    public GameObject player;
    public CanvasGroup UI;
    public GameObject pollSticker;
    public GameObject pollTimerUI;
    public GameObject pollTimerNeedleUI;

    public Color baseColor;

    public float pollBaseTime;
    public float pollTimer;
    public float pollTimerSpeed;


    public bool pollIsUp;
    public bool pollTimerIsUp;

    public void Start()
    {
        UI.alpha = 0f;
        alpha = 0f;
        intensity = 0f;
        pollTimer = pollBaseTime;
        pollTimerIsUp = false;
        baseColor = new Color(127 / 255, 127 / 255, 127 / 255);
        StartTimer();
    }

    public void Update()
    {
        if(player.tag == "PollTrigger")
        {
            pollIsUp = true;

            if (UI.alpha < 1f)
            {
                UI.alpha += 0.05f * Time.deltaTime;
            }

            if (alpha >= 1f)
            {
                pollTimerIsUp = true;
                PollTimerInAction();
            }

            PollSticker();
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
        pollTimerIsUp = true;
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
            pollTimerUI.GetComponent<Image>().color -= new Color(0, Time.deltaTime, Time.deltaTime, 1f);
        }
    }
}
