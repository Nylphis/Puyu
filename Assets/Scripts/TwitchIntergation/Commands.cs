using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

public class Commands : MonoBehaviour
{

    public UnityEvent<int> OnPollCodeMessage;

    public GameObject player;
    public GameObject cubePrefab;
    public GameObject cubeSpawned;

    public int codeValue;

    public void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0];
    }

    public void OnChatMessage(string pChatter, string pMessage)
    {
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
}
