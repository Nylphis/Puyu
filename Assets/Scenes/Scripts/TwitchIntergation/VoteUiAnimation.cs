using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoteUiAnimation : MonoBehaviour
{
    public RectTransform RecT;
    public Vector3 pos;
    public Quaternion rot;

    private void Awake()
    {
        RecT = this.gameObject.GetComponent<RectTransform>();
    }

    void Start()
    {
        pos = RecT.anchoredPosition;
        rot = RecT.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        RecT.anchoredPosition = Vector3.MoveTowards(RecT.anchoredPosition, pos, 1);
        RecT.localRotation = Quaternion.RotateTowards(RecT.localRotation, rot, 1);
    }
}
