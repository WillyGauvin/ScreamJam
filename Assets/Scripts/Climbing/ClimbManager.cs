using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class ClimbComponent : MonoBehaviour
{
    [SerializeField] float pullSpeed, maxVelocity, gravityForce;

    [SerializeField] HandController leftHand, rightHand;

    private Rigidbody rb;

    private Vector3 totalForce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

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
