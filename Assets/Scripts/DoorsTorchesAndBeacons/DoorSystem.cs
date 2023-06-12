using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    public GameObject movingDoor;

    public Vector3 originalPosition;
    public Vector3 targetPosition;

    public Vector3 finalPosition;

    public Vector3 originalRotation;
    public Vector3 targetRotation;

    public Vector3 finalRotation;

    public bool activate;
    public float speed;
    public float maxDelta;

    public void Initialize()
    {
        originalPosition = movingDoor.transform.localPosition;

        finalPosition = originalPosition + targetPosition;

        originalRotation = new Vector3(movingDoor.transform.localRotation.eulerAngles.x, movingDoor.transform.localRotation.eulerAngles.y, movingDoor.transform.localRotation.eulerAngles.z);

        finalRotation = originalRotation + targetRotation;

        activate = false;
    }


    void Update()
    {

        if(Input.GetKeyDown(KeyCode.X) && Input.GetKey(KeyCode.LeftControl))
        {
            activate = true;
        }

        if (Input.GetKeyDown(KeyCode.V) && Input.GetKey(KeyCode.LeftControl))
        {
            activate = false;
        }

        if (activate == true && movingDoor.transform.localPosition != targetPosition)
        {
            movingDoor.transform.localPosition = Vector3.MoveTowards(movingDoor.transform.localPosition, finalPosition, speed * maxDelta * Time.deltaTime);
            movingDoor.transform.localRotation = Quaternion.RotateTowards(movingDoor.transform.localRotation, Quaternion.Euler(finalRotation), maxDelta * Time.deltaTime);
        }

        if (activate == false && movingDoor.transform.position != originalPosition)
        {
            movingDoor.transform.localPosition = Vector3.MoveTowards(movingDoor.transform.localPosition, originalPosition, speed * maxDelta *Time.deltaTime);
            movingDoor.transform.localRotation = Quaternion.RotateTowards(movingDoor.transform.localRotation, Quaternion.Euler(originalRotation), maxDelta * Time.deltaTime);
        }
    }
}
