using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinnerUsernameMessage : MonoBehaviour
{
    public float maxHeight;
    public float originalPosition;
    public float y;
    public float speed;
    public RectTransform rectPos;

    public void Start()
    {
        rectPos = GetComponent<RectTransform>();
        originalPosition = rectPos.localPosition.y - maxHeight;
        rectPos.localPosition = new Vector3(-this.transform.parent.GetComponent<RectTransform>().sizeDelta.x / 2.5f, originalPosition, rectPos.localPosition.z);
        this.transform.GetComponent<Text>().color = new Color(1, 1, 1, 0);
        this.transform.GetComponent<Text>().enabled = true;
    }

    void Update()
    {
        rectPos.localPosition = Vector3.MoveTowards(rectPos.localPosition, rectPos.localPosition + new Vector3(0, maxHeight, 0), speed * Time.deltaTime);
        
        y = (rectPos.localPosition.y - originalPosition) / maxHeight + 1f;

        this.transform.GetComponent<Text>().color = new Color(1, 1, 1, Mathf.Sin(y * 5));

        if (rectPos.localPosition.y > 0)
        {
            Destroy(this.gameObject);
        }
    }
}
