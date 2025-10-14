using UnityEngine;
using System.Collections.Generic;

public class GrabbableSurface : MonoBehaviour
{
    public float edgeAngleThreshold = 30f;
    private List<MeshEdgeExtractor.Edge> edges;

    void Awake()
    {
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
        edges = MeshEdgeExtractor.ExtractEdges(mesh, transform, edgeAngleThreshold);
    }

    void OnDrawGizmosSelected()
    {
        if (edges == null) return;

        Gizmos.color = Color.yellow;
        foreach (var edge in edges)
        {
            Gizmos.DrawLine(edge.A, edge.B);
        }
    }
}
