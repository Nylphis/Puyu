using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnigmaUpdater : MonoBehaviour
{
    public UnityEvent<GameObject, List<GameObject>, List<int>, GameObject> nextEnigmaHasTriggered;
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "EnigmaBox")
        {
            nextEnigmaHasTriggered?.Invoke(other.gameObject, 
                                           other.gameObject.GetComponent<EnigmaScript>().torches, 
                                           other.gameObject.GetComponent<EnigmaScript>().rightOrder, 
                                           other.gameObject.GetComponent<EnigmaScript>().door);
        }
    }
}
