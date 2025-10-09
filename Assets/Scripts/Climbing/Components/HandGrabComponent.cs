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

    void Awake()
    {
        controller = GetComponent<HandController>();
        joint = GetComponent<HandJointComponent>();
        targeting = GetComponent<HandTargeting>();
    }

    private void OnEnable()
    {
        controller.OnClose += TryHold;
        controller.OnOpen += Release;
    }

    private void OnDisable()
    {
        controller.OnClose -= TryHold;
        controller.OnOpen -= Release;
    }

    public void TryHold()
    {
        if (targeting.CurrentHighlighted != null)
        {
            if (targeting.CurrentHighlighted.Interact())
            {
                CurrentHold = targeting.CurrentHighlighted;
                joint.AttachTo(CurrentHold.transform.position, targeting.armLength);
                BeganHold?.Invoke();
            }
        }
    }

    public void Release()
    {
        if (CurrentHold == null) return;

        CurrentHold.Release();
        CurrentHold = null;

        joint.Detach();
        ReleasedHold?.Invoke();
    }

    public bool HasHold() => CurrentHold != null;
}
