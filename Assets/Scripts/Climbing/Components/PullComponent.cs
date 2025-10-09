using UnityEngine;

public class PullComponent : MonoBehaviour
{
    [SerializeField] float pullSpeed;

    private HandController handController;

    private Rigidbody rb;

    private Vector3 totalForce;

    private void Awake()
    {
        rb = PlayerController.Instance.playerRigidBody;
        handController = GetComponent<HandController>();
    }

    private void FixedUpdate()
    {
        totalForce = Vector3.zero;
        if (handController.HasHold())
        {
            totalForce += (transform.position - rb.position);
        }

        rb.AddForce(totalForce.normalized * pullSpeed, ForceMode.Acceleration);
    }
}
