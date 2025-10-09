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



    //[SerializeField] LayerMask interactionMask;

    //float armLength = 2.0f;

    //[SerializeField] Transform releasedTransform;

    //[SerializeField] Rigidbody playerBody;

    //[SerializeField] float pullForce, damper;


    //private ConfigurableJoint joint;

    //Transform playerCamTransform;

    //private Grabbable currentHold;

    //private Grabbable currentHighlightedHold;

    //public event Action BeganHold;
    //public event Action ReleasedHold;


    //private void OnEnable()
    //{
    //    if (hand == ClimbingHand.Left)
    //    {
    //        PlayerController.Instance.OnLeftHandClose += TryHold;
    //        PlayerController.Instance.OnLeftHandOpen += Release;
    //    }

    //    else if (hand == ClimbingHand.Right)
    //    {
    //        PlayerController.Instance.OnRightHandClose += TryHold;
    //        PlayerController.Instance.OnRightHandOpen += Release;
    //    }

    //    else
    //    {
    //        Debug.Log("Hand not set");
    //    }
    //}

    //private void OnDisable()
    //{
    //    if (hand == ClimbingHand.Left)
    //    {
    //        PlayerController.Instance.OnLeftHandClose -= TryHold;
    //        PlayerController.Instance.OnLeftHandOpen -= Release;
    //    }

    //    else if (hand == ClimbingHand.Right)
    //    {
    //        PlayerController.Instance.OnRightHandClose -= TryHold;
    //        PlayerController.Instance.OnRightHandOpen -= Release;
    //    }

    //    else
    //    {
    //        Debug.Log("Hand not set");
    //    }
    //}

    //private void Awake()
    //{
    //}

    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    playerCamTransform = Camera.main.transform;
    //    transform.position = releasedTransform.position;
    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    if (currentHold == null)
    //    {
    //        if (Physics.Raycast(playerCamTransform.position, playerCamTransform.forward, out RaycastHit hitInfo, armLength, interactionMask))
    //        {
    //            Grabbable newHighligthedHold = hitInfo.collider.gameObject.GetComponent<Grabbable>();

    //            if (newHighligthedHold)
    //            {
    //                if (newHighligthedHold.isGrabbed) return;
    //            }

    //            if (newHighligthedHold != currentHighlightedHold)
    //            {

    //                if (currentHighlightedHold)
    //                {
    //                    currentHighlightedHold.LookAway();
    //                }

    //                if (newHighligthedHold)
    //                {
    //                    newHighligthedHold.LookAt();
    //                }

    //                currentHighlightedHold = newHighligthedHold;

    //                transform.parent = null;
    //                transform.position = currentHighlightedHold.transform.position;
    //            }
    //        }
    //        else
    //        {
    //            if (currentHighlightedHold)
    //            {
    //                currentHighlightedHold.LookAway();
    //                currentHighlightedHold = null;

    //                transform.parent = releasedTransform;
    //                transform.localPosition = Vector3.zero;
    //            }
    //        }
    //    }
    //}

    //public void TryHold()
    //{
    //    if (currentHighlightedHold)
    //    {
    //        if (currentHighlightedHold.Interact())
    //        {
    //            currentHold = currentHighlightedHold;

    //            transform.parent = null;
    //            transform.position = currentHold.transform.position;

    //            CreateJoint();

    //            BeganHold?.Invoke();
    //        }
    //    }
    //}

    //public void Release()
    //{
    //    if (!currentHold) return;

    //    currentHold.Release();

    //    transform.parent = releasedTransform;
    //    transform.localPosition = Vector3.zero;

    //    currentHold = null;

    //    if (joint)
    //        Destroy(joint);

    //    ReleasedHold?.Invoke();
    //}

    //private void CreateJoint()
    //{
    //    joint = playerBody.gameObject.AddComponent<ConfigurableJoint>();
    //    joint.autoConfigureConnectedAnchor = false;
    //    joint.connectedAnchor = currentHold.transform.position;
    //    joint.xMotion = ConfigurableJointMotion.Limited;
    //    joint.yMotion = ConfigurableJointMotion.Limited;
    //    joint.zMotion = ConfigurableJointMotion.Limited;

    //    SoftJointLimitSpring spring = new SoftJointLimitSpring();
    //    spring.spring = 100.0f;
    //    spring.damper = 5.0f;
    //    joint.linearLimitSpring = spring;

    //    SoftJointLimit limit = new SoftJointLimit();
    //    limit.limit = armLength;
    //    joint.linearLimit = limit;

    //    JointDrive drive = new JointDrive();
    //    drive.positionSpring = 0.0f;  // how strong it pulls
    //    drive.positionDamper = 1.5f;   // how quickly it loses energy
    //    drive.maximumForce = Mathf.Infinity;

    //    joint.xDrive = drive;
    //    joint.yDrive = drive;
    //    joint.zDrive = drive;
    //}

    //public bool HasHold() { return currentHold != null; }
}
