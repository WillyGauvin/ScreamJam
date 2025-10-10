using UnityEngine;
using System;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerController : MonoBehaviour
{
    [HideInInspector] public Rigidbody playerRigidBody;
    public static PlayerController Instance { get; private set; }

    private PlayerControls controls;

    public Vector2 moveInput;

    public event Action OnLeftHandClose;
    public event Action OnLeftHandOpen;
    public event Action OnRightHandClose;
    public event Action OnRightHandOpen;

    public event Action OnJump;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        controls = new PlayerControls(); // Instantiate the Input Actions
        playerRigidBody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Player.Enable(); // enable the action map

        // Subscribe with named methods
        controls.Player.Move.performed += OnMove;
        controls.Player.Move.canceled += OnMove;

        controls.Player.LeftHandGrab.started += LeftHandStarted;
        controls.Player.LeftHandGrab.canceled += LeftHandCanceled;

        controls.Player.RightHandGrab.started += RightHandStarted;
        controls.Player.RightHandGrab.canceled += RightHandCanceled;

        controls.Player.Jump.started += Jump;

    }

    private void Start()
    {
        Cursor.visible = false;

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        // Unsubscribe
        controls.Player.Move.performed -= OnMove;
        controls.Player.Move.canceled -= OnMove;

        controls.Player.LeftHandGrab.started -= LeftHandStarted;
        controls.Player.LeftHandGrab.canceled -= LeftHandCanceled;

        controls.Player.RightHandGrab.started -= RightHandStarted;
        controls.Player.RightHandGrab.canceled -= RightHandCanceled;

        controls.Player.Jump.started -= Jump;

        controls.Player.Disable();
    }

    // Named callback methods
    private void LeftHandStarted(InputAction.CallbackContext ctx) => OnLeftHandClose?.Invoke();
    private void LeftHandCanceled(InputAction.CallbackContext ctx) => OnLeftHandOpen?.Invoke();

    private void RightHandStarted(InputAction.CallbackContext ctx) => OnRightHandClose?.Invoke();
    private void RightHandCanceled(InputAction.CallbackContext ctx) => OnRightHandOpen?.Invoke();

    private void Jump(InputAction.CallbackContext ctx) => OnJump?.Invoke();

    private void OnMove(InputAction.CallbackContext ctx) => moveInput = ctx.ReadValue<Vector2>();

}
