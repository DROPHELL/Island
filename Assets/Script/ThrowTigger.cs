using UnityEngine;
using UnityEngine.UI;

public class ThrowTrigger : MonoBehaviour
{
    public RawImage crosshair;

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            CoconutThrower.canThrow = true;

            if (crosshair != null)
                crosshair.enabled = true;
        }
    }

    void OnTriggerExit(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            CoconutThrower.canThrow = false;

            if (crosshair != null)
                crosshair.enabled = false;
        }
    }
}
