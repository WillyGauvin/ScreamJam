using UnityEngine;

[ExecuteAlways]
public class PlaneHighlighter : MonoBehaviour
{
    [Header("Gizmo Settings")]
    public Color gizmoColor = new Color(0f, 1f, 0f, 0.25f); // semi-transparent green

    private void OnDrawGizmos()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null) return;

        // Get the mesh bounds
        Bounds bounds = meshFilter.sharedMesh.bounds;

        // Transform to world space
        Vector3 size = Vector3.Scale(bounds.size, transform.localScale);

        // Gizmos.matrix to match transform
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);

        // Draw solid highlight
        Gizmos.color = gizmoColor;
        Gizmos.DrawCube(bounds.center, size);

        // Draw wireframe
        Gizmos.color = gizmoColor * 2f;
        Gizmos.DrawWireCube(bounds.center, size);
    }
}
