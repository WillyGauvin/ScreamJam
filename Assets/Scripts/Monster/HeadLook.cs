using UnityEngine;

public class HeadLook : MonoBehaviour
{
    public Transform HeadObject, TargetObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TargetObject = Camera.main.transform;
    }

    private void LateUpdate()
    {
        Vector3 direction = transform.position - TargetObject.position;

        transform.rotation = Quaternion.LookRotation(direction);
    }


}
