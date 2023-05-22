using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Commands : MonoBehaviour
{
    public UnityEvent<int> OnPollCodeMessage;

    public GameObject TextUI;

    public GameObject player;
    public GameObject cubePrefab;
    public GameObject cubeSpawned;

    float y;

    public int codeValue;

    public void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
    }

    public void OnChatMessage(string pChatter, string pMessage)
    {
        TextUI.transform.GetComponent<Text>().text = pChatter + " : " + pMessage;
        y = 127;

        if (pMessage.Contains("!Cube"))
        {
            cubeSpawned = Instantiate(cubePrefab, player.transform);
            print(pChatter);
            print(pMessage);
        }

        if (pMessage.Contains("!Code"))
        {
            codeValue = int.Parse(Regex.Match(pMessage, @"\d+").Value);

            OnPollCodeMessage?.Invoke(codeValue);
            print(codeValue);
        }
    }

    public void Update()
    {
        TextUI.transform.GetComponent<Text>().color = new Color(255 / 255, 200 / 255, 200 / 255, y/255);
        y -= Time.deltaTime * 50;
    }
}
