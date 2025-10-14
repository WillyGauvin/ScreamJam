using UnityEngine;

public class SnapToRaycast : MonoBehaviour
{
    [Header("Snap Settings")]
    public LayerMask snapLayer = ~0; // default: everything
    public float maxDistance = 100f;
}
