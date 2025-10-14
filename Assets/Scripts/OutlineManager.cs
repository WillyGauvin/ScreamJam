using UnityEngine;
using System.Collections.Generic;

public class OutlineManager : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Outline toggle;
        if (toggle = other.GetComponent<Outline>())
        {
            toggle.enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Outline toggle;
        if (toggle = other.GetComponent<Outline>())
        {
            toggle.enabled = false;
        }
    }
}
