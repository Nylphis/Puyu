using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Commands : MonoBehaviour
{
    public UnityEvent<int, string> OnPollCodeMessage;
    public UnityEvent<string, string> OnChatPollMessage;

    public GameObject beaconTutorial;
    public GameObject player;
    public GameObject door;

    public int codeValue;

    public void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
    }

    public void OnChatMessage(string pChatter, string pMessage)
    {
        OnChatPollMessage?.Invoke(pChatter, pMessage);
        //-------------------------------------------------------------------
        if (pMessage.Contains("!Code"))
        {
            codeValue = int.Parse(Regex.Match(pMessage, @"\d+").Value);

            OnPollCodeMessage?.Invoke(codeValue, pChatter);
            print(codeValue);
        }
        //--------------------------------------------------------------------
        if (pMessage.Contains("!LightUp"))
        {
            door.GetComponent<TutorialDoor>().doorUp = true;
        }
    }
}
