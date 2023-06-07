using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

public class InteractionUI : MonoBehaviour
{
    [Header("Targeted GameObject")]
    [SerializeField] private Transform target;
    [Header("Detection Parameters")]
    [SerializeField] private GameObject interactionText;
    [SerializeField] private Animator animator;


    private void Update()
    {
        //rotate the gameobject by the target rotation

        Vector3 targetPosition = new Vector3(target.transform.position.x, target.transform.position.y, target.transform.position.z);
        transform.LookAt(targetPosition);
    }

    //detect the player and set active the ui
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            transform.GetChild(0).gameObject.SetActive(true);

            print("ENTER");
            animator.SetTrigger("Appear");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            print("EXIT");
            animator.SetTrigger("Disappear");
        }
    }
}
