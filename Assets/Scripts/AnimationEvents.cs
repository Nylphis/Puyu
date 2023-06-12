using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public void HideObject()
    {
        gameObject.SetActive(false);
    }

    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}
