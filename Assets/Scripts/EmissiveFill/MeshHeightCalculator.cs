using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshHeightCalculator : MonoBehaviour
{
    public Mesh mesh;
    public float objectHeight;
    public Material mat;
    public int matIndex;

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
