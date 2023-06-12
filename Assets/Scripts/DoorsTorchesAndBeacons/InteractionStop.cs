using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

public class InteractionStop : MonoBehaviour
{
    
    private Rigidbody body;
    private float time;

    public void Start()
    {
        time = 1;
        body = this.gameObject.GetComponent<Rigidbody>(); 
    }
    void FixedUpdate()
    {
        if (!body.isKinematic && body.velocity == Vector3.zero)
        {
            time -= Time.deltaTime;
        }

        if(time < 0)
        {
            Destroy(body);
            Destroy(this.gameObject.GetComponent<BoxCollider>());
            Destroy(this.gameObject.GetComponent<InteractionStop>());
        }
    }
}
