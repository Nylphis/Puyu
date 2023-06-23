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

    public string cheatString;

    public void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
    }
    /*  -----------------D E B U G----------------------
    public void Update()
    {
        if (Input.GetKey(KeyCode.G))
        {
            foreach (char c in Input.inputString)
            {
                cheatString += c;
            }
        }

        if (Input.GetKeyUp(KeyCode.G))
        {
            OnChatMessage("xXxDarkSasukexXx", "!Code" + cheatString);
            cheatString = null;
        }
    }
    */
    public void OnChatMessage(string pChatter, string pMessage)
    {

        //-------------------------------------------------------------------
        if (pMessage.Contains("!Code"))
        {
            codeValue = int.Parse(Regex.Match(pMessage, @"\d+").Value);

            OnPollCodeMessage?.Invoke(codeValue, pChatter);

            OnChatPollMessage?.Invoke(pChatter, pMessage);
        }
    }
}
