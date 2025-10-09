using System.Collections;
using System.Dynamic;
using UnityEngine;

public class JumpComponent : MonoBehaviour
{
    [SerializeField] HandController leftHand, rightHand;

    [SerializeField] float maxForce;
    [SerializeField] float chargeRate;

    private float force = 0.0f;
    private Vector3 jumpDirection = Vector3.zero;

    private bool isCharging = false;

    private Rigidbody rb;

    private void OnEnable()
    {
        PlayerController.Instance.OnJumpCharge += BeginChargeJump;
        PlayerController.Instance.OnJumpRelease += ReleaseJump;
    }

    private void OnDisable()
    {
        PlayerController.Instance.OnJumpCharge -= BeginChargeJump;
        PlayerController.Instance.OnJumpRelease -= ReleaseJump;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reset();
    }

    void BeginChargeJump()
    {
        if (!isCharging)
            StartCoroutine(ChargeJump());
    }

    void ReleaseJump()
    {
        StopAllCoroutines();

        if (leftHand.HasHold() || rightHand.HasHold())
        {
            leftHand.Release();
            rightHand.Release();

            jumpDirection = Camera.main.transform.forward;

            rb.AddForce(jumpDirection * force, ForceMode.Impulse);

        }
        Reset();
    }

    IEnumerator ChargeJump()
    {
        isCharging = true;
        while (force < maxForce)
        {
            force = Mathf.Min(force + chargeRate * Time.deltaTime, maxForce);
            yield return null;
        }
        
        isCharging = false;
    }

    private void Reset()
    {
        force = 0.0f;
        isCharging = false;
    }
}
