using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeaconFadeInAndOut : MonoBehaviour
{

    public GameObject beacon;
    public Material beaconMaterial;
    public Color beaconBaseColor;
    public Vector4 beaconColor;

    public GameObject targetTrigger;

    public float intensity;
    public float speed;
    public float gurth;

    void Start()
    {
        beaconMaterial = beacon.GetComponent<Renderer>().material;
        beaconBaseColor = beaconMaterial.GetColor("_EmissionColor");
        beaconColor = new Vector4(beaconBaseColor.r, beaconBaseColor.g, beaconBaseColor.b);
        targetTrigger = targetTrigger.transform.GetChild(0).gameObject;

    }

    // Update is called once per frame
    void Update()
    {
        if (targetTrigger.activeInHierarchy == true)
        {
            if(intensity < 1)
            {
                intensity += Time.deltaTime * speed;
            }
            else
            {
                intensity = 1;
            }

            beaconMaterial.SetColor("_EmissionColor", beaconColor * intensity);
        }

        if (targetTrigger.activeInHierarchy == false)
        {
            if (intensity > 0)
            {
                intensity -= Time.deltaTime * speed;
            }
            else
            {
                intensity = 0;
            }

            beaconMaterial.SetColor("_EmissionColor", beaconColor * intensity);
        }

        beacon.transform.localScale = new Vector3(intensity * gurth, intensity * 1000, intensity * gurth);
        beacon.transform.position = new Vector3(beacon.transform.position.x, intensity * 1000, beacon.transform.position.z);
    }
}
