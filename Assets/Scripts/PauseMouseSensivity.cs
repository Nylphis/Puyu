using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseMouseSensivity : MonoBehaviour
{
    public GameObject player;
    public Slider mouseSensivity;

    private void Awake()
    {
        player = GameObject.Find("NewPlayer");
    }
    public void Update()
    {
        if(player == null)
        {

        }
        else
        {
            player.GetComponent<NewTPSController>().mouseSensivityMultiplier = mouseSensivity.value;
            //print(mouseSensivity.value);
        }
    }
}
