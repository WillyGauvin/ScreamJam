using System;
using UnityEngine;

public enum ClimbingHand
{
    None,
    Left,
    Right
}
public class HandController : MonoBehaviour
{
    public ClimbingHand hand;

    public event Action OnClose;
    public event Action OnOpen;

    private HandGrabComponent handGrabComp;
    private HandTargeting handTargetingComp;

    void OnEnable()
    {
        if (hand == ClimbingHand.Left)
        {
            PlayerController.Instance.OnLeftHandClose += Hold;
            PlayerController.Instance.OnLeftHandOpen += Release;
        }
        else if (hand == ClimbingHand.Right)
        {
            PlayerController.Instance.OnRightHandClose += Hold;
            PlayerController.Instance.OnRightHandOpen += Release;
        }
    }

    void OnDisable()
    {
        if (hand == ClimbingHand.Left)
        {
            PlayerController.Instance.OnLeftHandClose -= Hold;
            PlayerController.Instance.OnLeftHandOpen -= Release;
        }
        else if (hand == ClimbingHand.Right)
        {
            PlayerController.Instance.OnRightHandClose -= Hold;
            PlayerController.Instance.OnRightHandOpen -= Release;
        }
    }

    private void Awake()
    {
        handGrabComp = GetComponent<HandGrabComponent>();
        handTargetingComp = GetComponent<HandTargeting>();
    }

    private void Update()
    {
        if (!HasHold())
        {
            handTargetingComp.UpdateTarget();
        }
    }

    public void Hold()
    {
        OnClose?.Invoke();
    }

    public void Release()
    {
        OnOpen?.Invoke();
    }

    public bool HasHold() => handGrabComp.HasHold();
}
