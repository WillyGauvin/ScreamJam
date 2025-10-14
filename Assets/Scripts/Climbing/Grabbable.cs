using UnityEngine;

public class Grabbable : MonoBehaviour, IInteractable
{
    [SerializeField] private bool canBreak = false;

    public bool isBroken = false;

    public bool isGrabbed { get; private set; }

    [SerializeField] Color highlightedColor;
    private Color regularColor;

    private Outline outline;


    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        outline = GetComponent<Outline>();
        regularColor = outline.OutlineColor;
        outline.enabled = false;
    }
    public void LookAt()
    {
        outline.OutlineColor = highlightedColor;
    }

    public void LookAway()
    {
        outline.OutlineColor = regularColor;
    }

    public bool Interact()
    {
        return TryGrab();
    }

    public void Break()
    {
        if (canBreak)
        {
            isBroken = true;
            //Fire some event to say we broke.
        }
    }

    private bool TryGrab()
    {
        if (!isBroken && !isGrabbed)
        {
            isGrabbed = true;
            return true;
        }
        return false;
    }

    public void Release()
    {
        isGrabbed = false;
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = highlightedColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
