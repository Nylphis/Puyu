using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueBoxBehaviour : MonoBehaviour
{
    public UnityEvent<GameObject, string, bool> DialogueHasTriggered;
    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "DialogueBox")
        {
            DialogueHasTriggered?.Invoke(other.gameObject, other.gameObject.GetComponent<Text>().text, other.gameObject.GetComponent<Text>().isActiveAndEnabled);
        }
    }
}
