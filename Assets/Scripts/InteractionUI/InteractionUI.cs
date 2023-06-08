using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionUI : MonoBehaviour
{
    [Header("Targeted GameObject")]
    [SerializeField] private Transform target;
    [Header("Detection Parameters")]
    [SerializeField] private GameObject interactionText;
    [SerializeField] private Animator animator;

    public float animationActivatedTime;
    public bool isAnimationActivated;
    public float heightOffset;
    public GameObject parentGameObject;

    public void CanInteractUI(GameObject thisParent)
    {
        parentGameObject = thisParent;
        animationActivatedTime = 0.1f;
    }


    private void Update()
    {
        //rotate the gameobject by the target rotation

        Vector3 targetPosition = new Vector3(target.transform.position.x, target.transform.position.y, target.transform.position.z);
        transform.LookAt(targetPosition);

        if (animationActivatedTime > 0f && !isAnimationActivated)
        {
            this.transform.SetParent(parentGameObject.transform);
            this.transform.localPosition = new Vector3(0, heightOffset / parentGameObject.transform.lossyScale.y, 0);
            ActivateAnimation();
            isAnimationActivated = true;
        }

        if (animationActivatedTime < 0f && isAnimationActivated)
        {
            DesactivateAnimation();
            isAnimationActivated = false;
        }

        animationActivatedTime -= Time.deltaTime;
    }

    //detect the player and set active the ui
    private void ActivateAnimation()
    {
        transform.GetChild(0).gameObject.SetActive(true);

        print("ENTER");
        animator.SetTrigger("Appear");
    }

    private void DesactivateAnimation()
    {
        print("EXIT");
        animator.SetTrigger("Disappear");
    }
}
