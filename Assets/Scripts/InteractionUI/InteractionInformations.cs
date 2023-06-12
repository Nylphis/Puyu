using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionInformations : MonoBehaviour
{
    public Vector3 basePosition;
    public Vector3 position;
    public Vector3 Offset;
    public float speed;
    void Start()
    {
        basePosition = this.gameObject.GetComponent<RectTransform>().anchoredPosition3D;
    }

    void Update()
    {
        position = this.gameObject.GetComponent<RectTransform>().anchoredPosition3D;

        if (Input.GetKey(KeyCode.I))
        {
            position = Vector3.MoveTowards(position, basePosition + Offset, speed * Time.deltaTime);
            this.gameObject.GetComponent<RectTransform>().anchoredPosition3D = position;
        }
        else
        {
            position = Vector3.MoveTowards(position, basePosition, speed * Time.deltaTime);
            this.gameObject.GetComponent<RectTransform>().anchoredPosition3D = position;
        }
    }
}
