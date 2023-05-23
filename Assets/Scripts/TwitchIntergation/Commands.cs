using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Commands : MonoBehaviour
{
    public UnityEvent<int> OnPollCodeMessage;

    public GameObject ChatMessageUI;
    public GameObject TextUI;
    public GameObject ChatTextMessageUI;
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
        ChatTextMessageUI = Instantiate(TextUI, ChatMessageUI.transform);
        ChatTextMessageUI.transform.GetComponent<Text>().text = pChatter + " : " + pMessage;

        if (player.tag == "PollTrigger")
        {
            //-------------------------------------------------------------------
            if (pMessage.Contains("!Code"))
            {
                codeValue = int.Parse(Regex.Match(pMessage, @"\d+").Value);

                OnPollCodeMessage?.Invoke(codeValue);
                print(codeValue);
            }
            //--------------------------------------------------------------------
            if (pMessage.Contains("!LightUp"))
            {
                door.GetComponent<TutorialDoor>().doorUp = true;
            }
        }
    }
}
