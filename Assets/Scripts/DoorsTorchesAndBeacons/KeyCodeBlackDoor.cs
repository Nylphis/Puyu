using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCodeBlackDoor : MonoBehaviour
{

    public GameObject BlackTorch;
    public GameObject FogDome;

    public GameObject purpleTorch;
    public GameObject greenTorch;
    public GameObject redTorch;
    public GameObject orangeTorch;
    public GameObject blueTorch;

    public bool isPurpleActive;
    public bool isGreenActive;
    public bool isRedActive;
    public bool isOrangeActive;
    public bool isBlueActive;

    public float speed;

    private void Start()
    {
        purpleTorch = purpleTorch.transform.GetChild(0).gameObject;
        greenTorch = greenTorch.transform.GetChild(0).gameObject;
        redTorch = redTorch.transform.GetChild(0).gameObject;
        orangeTorch = orangeTorch.transform.GetChild(0).gameObject;
        blueTorch = blueTorch.transform.GetChild(0).gameObject;

        RenderSettings.fog = true;
        RenderSettings.fogDensity = 0;
    }

    void Update()
    {
        if (purpleTorch.activeInHierarchy == isPurpleActive &&
            greenTorch.activeInHierarchy == isGreenActive &&
            redTorch.activeInHierarchy == isRedActive &&
            orangeTorch.activeInHierarchy == isOrangeActive &&
            blueTorch.activeInHierarchy == isBlueActive)
        {
            BlackTorch.SetActive(false);
            FogDome.SetActive(true);
            if(RenderSettings.fogDensity < 0.1f)
            {
                RenderSettings.fogDensity += Time.deltaTime * speed * 0.01f;
                RenderSettings.fogDensity *= speed;
            }
        }
        else
        {
            BlackTorch.SetActive(true);

            if (RenderSettings.fogDensity > 0)
            {
                RenderSettings.fogDensity -= Time.deltaTime * speed * 0.01f;
                RenderSettings.fogDensity *= 1/speed;
            }
            else
            {
                RenderSettings.fogDensity = 0;
                FogDome.SetActive(false);
            }
        }
    }
}
