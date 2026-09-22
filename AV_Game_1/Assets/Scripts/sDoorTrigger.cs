using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class sDoorTrigger : MonoBehaviour
{
    public UnityEvent eventOnTriggerEnter, eventOnTriggerExit;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            eventOnTriggerEnter?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            eventOnTriggerExit?.Invoke();
        }
    }
}
