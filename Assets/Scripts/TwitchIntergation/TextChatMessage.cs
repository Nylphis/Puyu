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
    public float updateTime;
    public float n;
    public float y;

    public void Start()
    {
        this.gameObject.transform.GetChild(0).gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(this.gameObject.GetComponent<Text>().text.Length * 10, 30);

        this.gameObject.transform.position = this.gameObject.transform.parent.transform.position;

        y = 127;
        n = 0;

        originalDirection = new Vector3(Random.Range(-1, 1), Random.Range(1, 1), Random.Range(-1, 1));
        originalForceSet = new Vector3(Random.Range(1f, 2f), Random.Range(0.5f, 2f), Random.Range(0f, 0.02f));

        SetRandomForce();
        SetRandomMovements();
    }

    public void Update()
    {
        this.gameObject.transform.position += Vector3.MoveTowards(Vector3.zero, randomPositionSet, randomSpeedSet);

        n -= Time.deltaTime;
        if(n < 0 )
        {
            SetRandomForce();
            SetRandomMovements();
            n = updateTime;
        }

        this.transform.GetComponent<Text>().color = new Color(255 / 255, 200 / 255, 200 / 255, y / 255);
        y -= Time.deltaTime * 150;

        if(y < 0)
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
        randomForceSet = new Vector3(randomForceSet.x * (originalForceSet.x + 1),
                                     randomForceSet.y * (originalForceSet.y + 1),
                                     randomForceSet.z * (originalForceSet.z + 1))
                                   + originalForceSet;

    }
}
