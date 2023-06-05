using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnigmaUpdater : MonoBehaviour
{
    public UnityEvent<List<GameObject>, List<GameObject>, List<int>, List<int>> nextEnigmaHasTriggered;

    public List<GameObject> enigmaTriggerAndStairs;

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "EnigmaBox")
        {
            enigmaTriggerAndStairs.Clear();
            enigmaTriggerAndStairs.Add(other.gameObject);
            enigmaTriggerAndStairs.Add(other.gameObject.GetComponent<EnigmaScript>().door);

            nextEnigmaHasTriggered?.Invoke( enigmaTriggerAndStairs, 
                                           other.gameObject.GetComponent<EnigmaScript>().torches, 
                                           other.gameObject.GetComponent<EnigmaScript>().symbols,
                                           other.gameObject.GetComponent<EnigmaScript>().rightOrder);
        }
    }
}
