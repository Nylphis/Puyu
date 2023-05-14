using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Commands : MonoBehaviour
{
    public GameObject player;
    public GameObject cubePrefab;
    public GameObject cubeSpawned;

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
    }
}
