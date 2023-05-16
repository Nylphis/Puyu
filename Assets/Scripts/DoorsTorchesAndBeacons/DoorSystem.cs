using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{


    public GameObject movingDoor;
    public GameObject positionChanger;

    private Vector3 originalPosition;
    public Vector3 targetPosition;

    private Vector3 originalRotation;
    public Vector3 targetRotation;


    public float speed;
    public float maxDelta;

    private void Start()
    {
        positionChanger = positionChanger.transform.GetChild(0).gameObject;

        originalPosition = movingDoor.transform.position;
        targetPosition += originalPosition;

        originalRotation = new Vector3(movingDoor.transform.rotation.eulerAngles.x, movingDoor.transform.rotation.eulerAngles.y, movingDoor.transform.rotation.eulerAngles.z);
        targetRotation += originalRotation;
    }


    void Update()
    {
        if (positionChanger.activeInHierarchy == true && movingDoor.transform.position != originalPosition)
        {
            movingDoor.transform.position = Vector3.RotateTowards(movingDoor.transform.position, originalPosition, speed * 0.001f, maxDelta);
            movingDoor.transform.rotation = Quaternion.RotateTowards(movingDoor.transform.rotation, Quaternion.Euler(originalRotation), maxDelta);
        }

        if (positionChanger.activeInHierarchy == false && movingDoor.transform.position != targetPosition)
        {
            movingDoor.transform.position = Vector3.RotateTowards(movingDoor.transform.position, targetPosition, speed * 0.001f, maxDelta);
            movingDoor.transform.rotation = Quaternion.RotateTowards(movingDoor.transform.rotation, Quaternion.Euler(targetRotation), maxDelta);
        }
    }
}
