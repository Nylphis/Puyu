using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartShaderAnimation : MonoBehaviour
{
    //setup this part to suit with the desired animator
    [Header("Animator settings")]
    public Animator animator;
    public String startTrigger;
    public String endTrigger;

    //activate the startTrigger string on trigger enter 
    private void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.tag == "Player")
        {
            StartAnim();
        }
    }

    //activate the endTrigger string on trigger exit
    private void OnTriggerExit(Collider other) 
    {
        if (other.gameObject.tag == "Player")
        {
            EndAnim();
        }
    }

    public void StartAnim()
    {
        animator.SetTrigger(startTrigger);
    }

    public void EndAnim()
    {
        animator.SetTrigger(endTrigger);
    }
}
