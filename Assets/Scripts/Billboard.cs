using UnityEngine;

public class Billboard : MonoBehaviour
{
    void OnRenderObject()
    {
        if (Camera.main == null) return;

        Transform cam = Camera.main.transform;
        transform.rotation = Quaternion.LookRotation(-cam.forward, cam.up);
    }

}
