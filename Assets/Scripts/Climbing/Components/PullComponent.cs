using UnityEngine;

public class PullComponent : MonoBehaviour
{
    float pullSpeed = 15.0f;
    float wallOffset = 0.5f;
    float upwardsBias = 0.2f;
    [SerializeField] LayerMask wallMask;

    private HandController handController;

    private Rigidbody rb;

    private Vector3 totalForce;

    private Vector3 handPos;
    private Vector3 toHand;

    private Vector3 wallNormal;

    RaycastHit hit;

    private void Awake()
    {
        rb = PlayerController.Instance.playerRigidBody;
        handController = GetComponent<HandController>();
    }

    private void FixedUpdate()
    {
        if (!handController.HasHold()) return;

        handPos = transform.position;
        toHand = handPos - rb.position;

        if (Physics.SphereCast(rb.position, 0.1f, toHand.normalized, out hit, toHand.magnitude, wallMask))
        {
            wallNormal = hit.normal;

            totalForce = toHand + wallNormal * wallOffset + Vector3.up * upwardsBias;
            totalForce.Normalize();

            rb.AddForce(totalForce * pullSpeed, ForceMode.Acceleration);
        }
        else
        {
            rb.AddForce(toHand * pullSpeed, ForceMode.Acceleration);
        }
    }
}
