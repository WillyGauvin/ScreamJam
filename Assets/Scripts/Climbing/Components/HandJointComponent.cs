using UnityEngine;

public class HandJointComponent : MonoBehaviour
{
    Rigidbody playerBody;

    ConfigurableJoint joint;

    private void Awake()
    {
        playerBody = PlayerController.Instance.playerRigidBody;
    }

    public void AttachTo(Vector3 anchor, float armReach)
    {
        joint = playerBody.gameObject.AddComponent<ConfigurableJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = anchor;
        joint.xMotion = ConfigurableJointMotion.Limited;
        joint.yMotion = ConfigurableJointMotion.Limited;
        joint.zMotion = ConfigurableJointMotion.Limited;

        SoftJointLimitSpring spring = new SoftJointLimitSpring();
        spring.spring = 100.0f;
        spring.damper = 5.0f;
        joint.linearLimitSpring = spring;

        SoftJointLimit limit = new SoftJointLimit();
        limit.limit = armReach;
        joint.linearLimit = limit;

        JointDrive drive = new JointDrive();
        drive.positionSpring = 0.0f;  // how strong it pulls
        drive.positionDamper = 1.5f;   // how quickly it loses energy
        drive.maximumForce = Mathf.Infinity;

        joint.xDrive = drive;
        joint.yDrive = drive;
        joint.zDrive = drive;
    }

    public void Detach()
    {
        if (joint) Destroy(joint);
    }
}
