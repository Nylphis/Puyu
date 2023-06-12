using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartEmissiveFilling : MonoBehaviour
{
    public Animator animator;
    private void OnTriggerEnter(Collider other) 
    {
        animator.SetTrigger("Fill");
    }

    private void OnTriggerExit(Collider other) 
    {
        animator.SetTrigger("UnFill");
    }
}
