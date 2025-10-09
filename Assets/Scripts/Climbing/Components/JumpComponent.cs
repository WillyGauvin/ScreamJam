using System.Collections;
using System.Dynamic;
using UnityEngine;

public class JumpComponent : MonoBehaviour
{
    [SerializeField] HandController leftHand, rightHand;

    [SerializeField] public float singleHandJumpForce;

    private float force = 0.0f;
    private Vector3 jumpDirection = Vector3.zero;

    private Rigidbody rb;

    private void OnEnable()
    {
        PlayerController.Instance.OnJump += Jump;
    }

    private void OnDisable()
    {
        PlayerController.Instance.OnJump -= Jump;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Jump()
    {
        if (leftHand.HasHold() || rightHand.HasHold())
        {
            //More hands holding onto something = more jump force
            float multiplier = 0.0f;

            multiplier += leftHand.HasHold() ? 1 : 0;
            multiplier += rightHand.HasHold() ? 1 : 0;

            force = singleHandJumpForce * multiplier;

            leftHand.Release();
            rightHand.Release();

            jumpDirection = Camera.main.transform.forward;

            rb.AddForce(jumpDirection * force, ForceMode.Impulse);

        }
    }
}
