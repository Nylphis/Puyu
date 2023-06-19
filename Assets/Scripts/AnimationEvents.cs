using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public void ActiveCollider()
    {
        MeshCollider meshCollider = gameObject.GetComponent<MeshCollider>();
        meshCollider.gameObject.SetActive(true);
    }
    public void DisableCollider()
    {
        MeshCollider meshCollider = gameObject.GetComponent<MeshCollider>();
        meshCollider.gameObject.SetActive(false);
    }

    public void ActiveMesh()
    {
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        meshRenderer.gameObject.SetActive(true);
    }

    public void DisableMesh()
    {
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        meshRenderer.gameObject.SetActive(false);
    }
    public void HideObject()
    {
        gameObject.SetActive(false);
    }

    public void DestroyObject()
    {
        Destroy(gameObject);
    }
}
