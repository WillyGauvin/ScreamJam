using UnityEngine;

public class Grabbable : MonoBehaviour, IInteractable
{
    [SerializeField] private bool canBreak = false;

    public bool isBroken = false;

    public bool isGrabbed { get; private set; }

    [SerializeField] Material highlighedMat;

    private Material regularMat;

    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        regularMat = meshRenderer.material;
    }
    public void LookAt()
    {
        meshRenderer.material = highlighedMat;
    }

    public void LookAway()
    {
        meshRenderer.material = regularMat;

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
}
