using DG.Tweening;
using System.Dynamic;
using UnityEngine;

public class GroundMovementComponent : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 1f;
    [SerializeField] LayerMask wallMask;
    private Vector3 movement;

    [SerializeField] float groundDrag;
    private Rigidbody rb;

    [Header("Ground Check")]
    [SerializeField] float playerHeight;
    [SerializeField] LayerMask groundLayerMask;
    private bool isGrounded;

    [Header("Jumping")]
    [SerializeField] float jumpForce;
    [SerializeField] float jumpCooldown;
    private bool canJump = true;

    private Transform cameraTransform;
    private Vector3 camForward;
    private Vector3 camRight;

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
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayerMask);
            
        rb.linearDamping = (isGrounded) ? groundDrag : 0.0f;
    }

    void FixedUpdate()
    {
        if(isGrounded)
            MovePlayer();
    }

    private void MovePlayer()
    {
        camForward = cameraTransform.forward;
        camForward.y = 0.0f;
        camRight = cameraTransform.right;
        camRight.y = 0.0f;

        movement = camForward * PlayerController.Instance.moveInput.y + camRight * PlayerController.Instance.moveInput.x;

        if (Physics.Raycast(transform.position, movement.normalized, out RaycastHit hit, 1f, wallMask))
        {
            // Slide along wall instead of stopping
            Vector3 alongWall = Vector3.ProjectOnPlane(movement, hit.normal);
            movement = alongWall;
        }


        rb.AddForce(movement.normalized * speed, ForceMode.Force);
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
}
