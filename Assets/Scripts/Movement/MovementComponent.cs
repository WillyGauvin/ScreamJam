using DG.Tweening;
using System.Dynamic;
using Unity.Cinemachine;
using UnityEngine;

public class GroundMovementComponent : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 40.0f;
    [SerializeField] float airSpeed = 20.0f;
    [SerializeField] LayerMask wallMask;
    private Vector3 movement;

    [SerializeField] float groundDrag;
    private Rigidbody rb;

    [Header("Ground Check")]
    [SerializeField] float playerHeight;
    [SerializeField] LayerMask groundLayerMask;
    private bool isGrounded;
    [SerializeField] float sphereRadius = 0.5f;
    [SerializeField] HandController leftHand, rightHand;

    private RaycastHit hit;
    private bool hasHit;

    [Header("Jumping")]
    [SerializeField] float jumpForce;
    [SerializeField] float jumpCooldown;
    private bool canJump = true;

    private Transform cameraTransform;
    private Vector3 camForward;
    private Vector3 camRight;

    private Vector3 groundNormal;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        PlayerController.Instance.OnJump += TryJump;
    }

    private void OnDisable()
    {
        PlayerController.Instance.OnJump -= TryJump;
    }

    private void Update()
    {
        if (!leftHand.HasHold() && !rightHand.HasHold())
        {
            hasHit = Physics.SphereCast(transform.position, sphereRadius, Vector3.down, out RaycastHit hit, playerHeight * 0.5f + 0.2f, groundLayerMask);
            if (hasHit)
            {
                isGrounded = Vector3.Dot(hit.normal, Vector3.up) > 0.8f;
                groundNormal = hit.normal;
            }
            else
            {
                isGrounded = false;
            }
        }
        else
        {
            isGrounded = false;
        }

        rb.linearDamping = (isGrounded) ? groundDrag : 0.0f;
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        camForward = cameraTransform.forward;
        camForward.y = 0.0f;
        camRight = cameraTransform.right;
        camRight.y = 0.0f;

        movement = camForward * PlayerController.Instance.moveInput.y + camRight * PlayerController.Instance.moveInput.x;

        movement = movement.ProjectOntoPlane(groundNormal);

        if (Physics.Raycast(rb.position, movement.normalized, out RaycastHit hitInfo, 1f, wallMask))
        {
            // Slide along wall instead of stopping
            Vector3 alongWall = Vector3.ProjectOnPlane(movement, hitInfo.normal);
            movement = alongWall;
        }
        rb.AddForce(movement.normalized * (isGrounded ? speed : airSpeed), ForceMode.Force);
    }

    private void TryJump()
    {
        if (canJump && isGrounded)
        {
            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0.0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        canJump = false;
    }

    private void ResetJump()
    {
        canJump = true;
    }

    void OnDrawGizmos()
    {
        // Ensure Gizmos are drawn only when the script is active in the editor
        if (!Application.isPlaying) return;

        Vector3 origin = rb.position;

        // Set Gizmo color
        Gizmos.color = Color.green;

        // Draw the origin of the SphereCast
        Gizmos.DrawWireSphere(origin, sphereRadius);

        if (hasHit)
        {
            // Draw the sphere at the hit point
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hit.point, sphereRadius);
        }
        else
        {
            // Draw the sphere at the maximum distance if no hit
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(origin + Vector3.down * (playerHeight * 0.5f) + new Vector3(0.0f, -0.2f, 0.0f), sphereRadius);
        }
    }
}
