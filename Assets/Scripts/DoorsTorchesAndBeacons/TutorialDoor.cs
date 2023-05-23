using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class TutorialDoor : MonoBehaviour
{
    public GameObject player;
    public GameObject pressurePlate;
    public Vector3 pressurePlateStartPos;
    public GameObject pressurePlateEndPos;
    public GameObject door;
    public Vector3 doorStartPos;
    public GameObject textChat;
    public GameObject beaconTutorial;
    public BeaconFadeInAndOut beacon;
    public GameObject torch;

    public bool doorUp;

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").gameObject;
        pressurePlateStartPos = pressurePlate.transform.position;
        beacon = beaconTutorial.GetComponent<BeaconFadeInAndOut>();
        doorStartPos = door.transform.position;
    }

    public void Update()
    {
        if (player.tag == "PollTrigger")
        {
            pressurePlate.transform.position = Vector3.RotateTowards(pressurePlate.transform.position, pressurePlateEndPos.transform.position, 1 * 0.001f, 5);
            textChat.SetActive(true);
        }

        if (player.tag == "Player")
        {
            pressurePlate.transform.position = Vector3.RotateTowards(pressurePlate.transform.position, pressurePlateStartPos, 1 * 0.001f, 5);
            textChat.SetActive(false);
        }

        if (!torch.activeInHierarchy)
        {
            if (doorUp)
            {
                beacon.intensity += 0.25f;
                doorUp = false;
            }
            else
            {
                if (door.transform.position.y - doorStartPos.y > 0)
                {
                    door.transform.position -= Vector3.up * Time.deltaTime;
                }
            }
            door.transform.position = Vector3.MoveTowards(door.transform.position, door.transform.position + new Vector3(0, 2, 0), beacon.intensity * 32 * Time.deltaTime);
        }

        if(door.transform.position.y - doorStartPos.y > 10)
        {
            torch.SetActive(true);
        }
    }

}
