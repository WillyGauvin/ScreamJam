using Unity.VisualScripting;
using UnityEngine;

public class HandJointComponent : MonoBehaviour
{
    Rigidbody playerBody;

    ConfigurableJoint joint;

    HandTargeting targeting;

    private void Awake()
    {
        playerBody = PlayerController.Instance.playerRigidBody;
        targeting = GetComponent<HandTargeting>();

        joint = playerBody.gameObject.AddComponent<ConfigurableJoint>();
        joint.autoConfigureConnectedAnchor = false;


        joint.xMotion = ConfigurableJointMotion.Free;
        joint.yMotion = ConfigurableJointMotion.Free;
        joint.zMotion = ConfigurableJointMotion.Free;


        SoftJointLimitSpring spring = new SoftJointLimitSpring { spring = 100.0f, damper = 5.0f };
        joint.linearLimitSpring = spring;

        SoftJointLimit limit = new SoftJointLimit();
        limit.limit = targeting.armLength;
        joint.linearLimit = limit;
    }

    public void AttachTo(Vector3 anchor)
    {
        joint.connectedAnchor = anchor;

        joint.xMotion = ConfigurableJointMotion.Limited;
        joint.yMotion = ConfigurableJointMotion.Limited;
        joint.zMotion = ConfigurableJointMotion.Limited;

        JointDrive drive = new JointDrive();
        drive.positionSpring = 0.0f;  // how strong it pulls
        drive.positionDamper = 1.5f;   // how quickly it loses energy
        drive.maximumForce = Mathf.Infinity;

        joint.xDrive = joint.yDrive = joint.zDrive = drive;

    }

    public void Detach()
    {
        joint.xMotion = ConfigurableJointMotion.Free;
        joint.yMotion = ConfigurableJointMotion.Free;
        joint.zMotion = ConfigurableJointMotion.Free;

        JointDrive drive = new JointDrive();
        drive.positionDamper = 0.0f;

        joint.xDrive = joint.yDrive = joint.zDrive = drive;

    }

    private void Update()
    {
        if (joint)
        {
            //Debug.DrawLine(playerBody.position, joint.connectedAnchor, Color.yellow);
        }
    }
}
