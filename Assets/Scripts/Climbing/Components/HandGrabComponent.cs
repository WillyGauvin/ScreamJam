using UnityEngine;
using System;

[RequireComponent(typeof(HandJointComponent))]
[RequireComponent(typeof(HandTargeting))]
[RequireComponent(typeof(HandController))]
public class HandGrabComponent : MonoBehaviour
{
    public Grabbable CurrentHold { get; private set; }

    HandController controller;
    HandJointComponent joint;
    HandTargeting targeting;

    public event Action BeganHold;
    public event Action ReleasedHold;

    private bool isHolding = false;
    void Awake()
    {
        controller = GetComponent<HandController>();
        joint = GetComponent<HandJointComponent>();
        targeting = GetComponent<HandTargeting>();
    }

    private void OnEnable()
    {
        controller.OnClose += StartHold;
        controller.OnOpen += EndHold;
    }

    private void OnDisable()
    {
        controller.OnClose -= StartHold;
        controller.OnOpen -= EndHold;
    }

    private void Update()
    {
        if (isHolding)
        {
            TryHold();
        }
    }

    public void StartHold()
    {
        isHolding = true;
    }

    public void TryHold()
    {
        if (targeting.CurrentHighlighted != null && CurrentHold == null)
        {
            if (targeting.CurrentHighlighted.Interact())
            {
                CurrentHold = targeting.CurrentHighlighted;
                joint.AttachTo(CurrentHold.transform.position);
                BeganHold?.Invoke();

                targeting.SnapToHold(CurrentHold.transform);
            }
        }
    }

    public void EndHold()
    {
        isHolding = false;
        Release();
    }

    public void Release()
    {
        if (CurrentHold == null) return;

        CurrentHold.Release();
        CurrentHold = null;

        joint.Detach();
        ReleasedHold?.Invoke();

        targeting.SnapToPlayer();
    }

    public bool HasHold() => CurrentHold != null;
}
