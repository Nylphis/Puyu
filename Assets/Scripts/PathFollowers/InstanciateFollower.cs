using PathCreation;
using PathCreation.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstanciateFollower : MonoBehaviour
{
    public GameObject follower;
    public float followerSpeed;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            SpawnFollower();
        }
    }

    public void SpawnFollower()
    {
        Instantiate(follower);
        follower.GetComponent<PathFollower>().endOfPathInstruction = EndOfPathInstruction.Destroy;
        follower.GetComponent<PathFollower>().speed = followerSpeed;
        follower.GetComponent<PathFollower>().pathCreator = gameObject.GetComponent<PathCreator>();
    }
}
