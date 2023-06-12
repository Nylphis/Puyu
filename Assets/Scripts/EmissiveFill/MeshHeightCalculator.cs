using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshHeightCalculator : MonoBehaviour
{
    //many of these settings are setup by the code, so there is no need to drag n drop from the inspector
    [HideInInspector] public Mesh mesh;
    [HideInInspector] public float objectHeight;
    [HideInInspector] public Material mat;
    [HideInInspector] public int matIndex;

    [Header("Material Settings")]
    [Range(0,1)]public float fillAmount;

    private void Start() 
    {
        mesh = gameObject.GetComponent<MeshFilter>().mesh;
        mat = gameObject.GetComponent<MeshRenderer>().materials[matIndex];
    }

    private void Update() 
    {
        objectHeight = mesh.bounds.size.y;
        mat.SetFloat("_ObjectHeight", objectHeight);
        mat.SetFloat("_FillAmount", fillAmount);
    }
}
