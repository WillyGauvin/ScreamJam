using UnityEngine;
using System;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    private PlayerControls controls;

    public event Action OnLeftHandClose;
    public event Action OnLeftHandOpen;
    public event Action OnRightHandClose;
    public event Action OnRightHandOpen;

    public event Action<bool> OnLeftHandPull;
    public event Action<bool> OnRightHandPull;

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
    }

    private void OnEnable()
    {
        controls.Player.Enable(); // enable the action map

        // Subscribe with named methods
        controls.Player.LeftHandGrab.started += LeftHandStarted;
        controls.Player.LeftHandGrab.canceled += LeftHandCanceled;

        controls.Player.RightHandGrab.started += RightHandStarted;
        controls.Player.RightHandGrab.canceled += RightHandCanceled;

        controls.Player.LeftHandPull.started += ctx => LeftHandPull(true);
        controls.Player.LeftHandPull.canceled += ctx => LeftHandPull(false);

        controls.Player.RightHandPull.started += ctx => RightHandPull(true);
        controls.Player.RightHandPull.canceled += ctx => RightHandPull(false);

    }

    private void Start()
    {
        Cursor.visible = false;

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        // Unsubscribe
        controls.Player.LeftHandGrab.started -= LeftHandStarted;
        controls.Player.LeftHandGrab.canceled -= LeftHandCanceled;

        controls.Player.RightHandGrab.started -= RightHandStarted;
        controls.Player.RightHandGrab.canceled -= RightHandCanceled;

        controls.Player.LeftHandPull.started -= ctx => LeftHandPull(true);
        controls.Player.LeftHandPull.canceled -= ctx => LeftHandPull(false);

        controls.Player.RightHandPull.started -= ctx => RightHandPull(true);
        controls.Player.RightHandPull.canceled -= ctx => RightHandPull(false);

        controls.Player.Disable();
    }

    // Named callback methods
    private void LeftHandStarted(InputAction.CallbackContext ctx) => OnLeftHandClose?.Invoke();
    private void LeftHandCanceled(InputAction.CallbackContext ctx) => OnLeftHandOpen?.Invoke();

    private void RightHandStarted(InputAction.CallbackContext ctx) => OnRightHandClose?.Invoke();
    private void RightHandCanceled(InputAction.CallbackContext ctx) => OnRightHandOpen?.Invoke();


    private void LeftHandPull(bool shouldPull) => OnLeftHandPull?.Invoke(shouldPull);
    private void RightHandPull(bool shouldPull) => OnRightHandPull?.Invoke(shouldPull);
}
