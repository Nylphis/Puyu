using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextChatMessage : MonoBehaviour
{
    public float randomRotationSet;
    public float randomSpeedSet;
    public Vector3 randomPositionSet;
    public Vector3 randomForceSet;
    public Vector3 originalForceSet;
    public Vector3 originalDirection;
    public Vector3 position;
    public float updateTime;
    public float n;
    public float baseY;
    public float y;

    public RectTransform thisPos;
    public Text text;
    public Image image;

    public void Start()
    {
        image.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(text.text.Length * 10 + 10, 30);

        this.gameObject.GetComponent<RectTransform>().position = this.gameObject.transform.parent.GetComponent<RectTransform>().position;

        n = updateTime;
        y = baseY;

        originalDirection = new Vector3(Random.Range(-1, 1), Random.Range(1, 1), Random.Range(-1, 1));
        originalForceSet = new Vector3(Random.Range(0.1f, 0.2f), Random.Range(0.5f, 0.2f), Random.Range(0f, 0.02f));

        SetRandomForce();
        SetRandomMovements();
    }

    public void Update()
    {
        thisPos.anchoredPosition3D += randomPositionSet * randomSpeedSet;

        n -= Time.deltaTime;
        if(n < 0 )
        {
            SetRandomForce();
            SetRandomMovements();
            n = updateTime;
        }

        y -= Time.deltaTime;

        text.color = new Color(text.color.r, text.color.g, text.color.b, y / baseY);
        image.color = new Color(image.color.r, image.color.g, image.color.b, y / baseY);

        if (y < 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void SetRandomMovements()
    {
        randomPositionSet = new Vector3(originalDirection.x * Random.Range(randomForceSet.x * 0.25f, randomForceSet.x),
                                        originalDirection.y * Random.Range(randomForceSet.y * 0.25f, randomForceSet.y),
                                        originalDirection.z * Random.Range(randomForceSet.z * 0.25f, randomForceSet.z));
    }

    public void SetRandomForce()
    {
        randomForceSet = new Vector3(randomForceSet.x * (originalForceSet.x + randomSpeedSet),
                                     randomForceSet.y * (originalForceSet.y + randomSpeedSet),
                                     randomForceSet.z * (originalForceSet.z + randomSpeedSet))
                                   + originalForceSet;
    }
}
