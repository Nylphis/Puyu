using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public void ActiveCollider()
    {
        Collider collider = gameObject.GetComponent<MeshCollider>();
        collider.enabled = true;
    }
    public void DisableCollider()
    {
        Collider collider = gameObject.GetComponent<MeshCollider>();
        collider.enabled = false;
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
