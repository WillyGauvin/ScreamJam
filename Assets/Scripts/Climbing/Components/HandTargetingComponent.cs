using UnityEngine;

public class HandTargeting : MonoBehaviour
{
    public LayerMask interactionMask;
    public float armLength = 2f;

    public Transform releasedTransform;
    public Grabbable CurrentHighlighted { get; private set; }

    private Transform cameraTransform;

    private Grabbable newHighligthed;

    private void Awake()
    {
        cameraTransform = Camera.main.transform;
    }
    public void UpdateTarget()
    {
        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out RaycastHit hitInfo, armLength, interactionMask))
        {
            Grabbable newHighligthedHold = hitInfo.collider.gameObject.GetComponent<Grabbable>();

            if (newHighligthedHold)
            {
                if (newHighligthedHold.isGrabbed)
                {
                    SnapToPlayer();
                    return;
                }

            }

            if (newHighligthedHold != CurrentHighlighted)
            {

                if (CurrentHighlighted)
                {
                    CurrentHighlighted.LookAway();
                }

                if (newHighligthedHold)
                {
                    newHighligthedHold.LookAt();
                }

                CurrentHighlighted = newHighligthedHold;

                SnapToHold();
            }
        }
        else
        {
            if (CurrentHighlighted)
            {
                CurrentHighlighted.LookAway();
                CurrentHighlighted = null;

                SnapToPlayer();
            }
        }
    }

    private void SnapToPlayer()
    {
        transform.parent = releasedTransform;
        transform.localPosition = Vector3.zero;
    }
    
    private void SnapToHold()
    {
        transform.parent = null;
        transform.position = CurrentHighlighted.transform.position;
    }

}
