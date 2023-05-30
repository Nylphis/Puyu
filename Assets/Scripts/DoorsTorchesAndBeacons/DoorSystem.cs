using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    public GameObject movingDoor;

    private Vector3 originalPosition;
    public Vector3 targetPosition;

    private Vector3 originalRotation;
    public Vector3 targetRotation;

    public bool activate;
    public float speed;
    public float maxDelta;

    public void Initialize()
    {
        originalPosition = movingDoor.transform.localPosition;
        targetPosition += originalPosition;

        originalRotation = new Vector3(movingDoor.transform.localRotation.eulerAngles.x, movingDoor.transform.localRotation.eulerAngles.y, movingDoor.transform.localRotation.eulerAngles.z);
        targetRotation += originalRotation;

        activate = false;
    }


    void Update()
    {
        if (activate == true && movingDoor.transform.localPosition != targetPosition)
        {
            movingDoor.transform.localPosition = Vector3.RotateTowards(movingDoor.transform.position, targetPosition, speed * 0.001f, maxDelta);
            movingDoor.transform.localRotation = Quaternion.RotateTowards(movingDoor.transform.rotation, Quaternion.Euler(targetRotation), maxDelta);
        }

        if (activate == false && movingDoor.transform.localPosition != originalPosition)
        {
            movingDoor.transform.localPosition = Vector3.RotateTowards(movingDoor.transform.localPosition, originalPosition, speed * 0.001f, maxDelta);
            movingDoor.transform.localRotation = Quaternion.RotateTowards(movingDoor.transform.localRotation, Quaternion.Euler(originalRotation), maxDelta);
        }
    }
}
