using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOutRespawn : MonoBehaviour
{

    public CanvasGroup canvasGroup;
    public RectTransform topImageRect;
    public RectTransform bottomImageRect;

    public Vector3 topImageBasePos;
    public Vector3 bottomImageBasePos;

    public bool hasRespawned;

    public float speed;
    public float baseTime;
    public float timer;

    void Awake()
    {
        canvasGroup = this.gameObject.GetComponent<CanvasGroup>();
        topImageRect = this.gameObject.transform.GetChild(0).GetComponent<RectTransform>();
        bottomImageRect = this.gameObject.transform.GetChild(1).GetComponent<RectTransform>();

        topImageBasePos = topImageRect.anchoredPosition3D;
        bottomImageBasePos = bottomImageRect.anchoredPosition3D;
        hasRespawned = false;
        timer = baseTime;
    }

    public void Start()
    {
        canvasGroup.alpha = 0;
    }

    // Update is called once per frame
    public void Respawned(bool isRespawning)
    {
        hasRespawned = isRespawning;

        topImageRect.anchoredPosition3D = topImageBasePos;
        bottomImageRect.anchoredPosition3D = bottomImageBasePos;

        canvasGroup.alpha = 1;
        timer = baseTime;
    }

    public void Update()
    {
        if (hasRespawned)
        {
            timer -= Time.deltaTime;

            canvasGroup.alpha = timer / baseTime;

            topImageRect.anchoredPosition3D += new Vector3(0, timer * speed, 0);
            bottomImageRect.anchoredPosition3D -= new Vector3(0, timer * speed, 0);

            if(timer < 0)
            {
                hasRespawned = false;
            }
        }
    }
}
