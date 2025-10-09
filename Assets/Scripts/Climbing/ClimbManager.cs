using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class ClimbManager : MonoBehaviour
{
    [SerializeField] float pullSpeed, maxVelocity, gravityForce;

    private HandController leftHand, rightHand;

    private Rigidbody rb;

    private Vector3 totalForce;

    private bool isLeftHandPull, isRightHandPull;

    private void Awake()
    {
        HandController[] hands = FindObjectsByType<HandController>(FindObjectsSortMode.None);
        if (hands.Length == 0) Debug.Log("Didn't find any hands");

        foreach (HandController hand in hands)
        {
            if (hand.hand == ClimbingHand.Left)
            {
                leftHand = hand;
            }
            else if (hand.hand == ClimbingHand.Right)
            {
                rightHand = hand;
            }
        }

        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        PlayerController.Instance.OnLeftHandPull += OnLeftHandPull;
        PlayerController.Instance.OnRightHandPull += OnRightHandPull;
    }

    private void OnDisable()
    {
        PlayerController.Instance.OnLeftHandPull -= OnLeftHandPull;
        PlayerController.Instance.OnRightHandPull -= OnRightHandPull;
    }

    private void OnLeftHandPull(bool ctx) => SetShouldPull(ref isLeftHandPull, ctx);
    private void OnRightHandPull(bool ctx) => SetShouldPull(ref isRightHandPull, ctx);

    private void SetShouldPull(ref bool pull, bool shouldPull)
    {
        pull = shouldPull;
    }

    private void FixedUpdate()
    {
        totalForce = Vector3.zero;
        if (leftHand.HasHold())
        {
            totalForce += (leftHand.transform.position - rb.position);
        }
        if (rightHand.HasHold())
        {
            totalForce += (rightHand.transform.position - rb.position);
        }
        rb.AddForce(totalForce.normalized * pullSpeed, ForceMode.Acceleration);
    }
}
