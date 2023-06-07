using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [Header("Targeted GameObject")]
    [SerializeField] private Transform target;
    [Header("Detection Parameters")]
    [SerializeField] private float radius;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private GameObject interactionText;

    private void Update()
    {
        //rotate the gameobject by the target rotation

        Vector3 targetPosition = new Vector3(target.transform.position.x, target.transform.position.y, target.transform.position.z);
        transform.LookAt(targetPosition);


        /*
        //detect the player and set active the ui
        
        RaycastHit hit;

        var hitCollider = Physics.OverlapSphere(transform.position, radius, playerLayer);*/
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, radius);
    }
}
