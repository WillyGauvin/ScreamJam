using System.Collections.Generic;
using UnityEngine;

public static class MeshEdgeExtractor
{
    public struct Edge
    {
        public Vector3 A;
        public Vector3 B;
        public Vector3 Normal; // averaged normal or primary face normal
    }

    struct EdgeKey
    {
        public int A, B;
        public EdgeKey(int a, int b)
        {
            if (a < b) { A = a; B = b; }
            else { A = b; B = a; }
        }

        public override int GetHashCode() => (A * 73856093) ^ (B * 19349663);
        public override bool Equals(object obj) => obj is EdgeKey other && other.A == A && other.B == B;
    }

    public static List<Edge> ExtractEdges(Mesh mesh, Transform transform, float angleThreshold = 30f)
    {
        var vertices = mesh.vertices;
        var triangles = mesh.triangles;
        var edgeData = new Dictionary<EdgeKey, List<Vector3>>(); // normals for each edge

        // Step 1: Gather edges and their triangle normals
        for (int i = 0; i < triangles.Length; i += 3)
        {
            int i0 = triangles[i];
            int i1 = triangles[i + 1];
            int i2 = triangles[i + 2];

            Vector3 v0 = vertices[i0];
            Vector3 v1 = vertices[i1];
            Vector3 v2 = vertices[i2];

            Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;

            AddEdge(edgeData, new EdgeKey(i0, i1), normal);
            AddEdge(edgeData, new EdgeKey(i1, i2), normal);
            AddEdge(edgeData, new EdgeKey(i2, i0), normal);
        }

        // Step 2: Filter edges
        var result = new List<Edge>();

        foreach (KeyValuePair<EdgeKey, List<Vector3>> kvp in edgeData)
        {
            var edgeKey = kvp.Key;
            var normals = kvp.Value;

            if (normals.Count == 1)
            {
                // Outer edge
                AddEdgeToResult(vertices, transform, result, edgeKey, normals[0]);
            }
            else if (normals.Count == 2)
            {
                float angle = Vector3.Angle(normals[0], normals[1]);
                if (angle > angleThreshold)
                {
                    // Retrieve both triangle centers
                    Vector3 vA = vertices[edgeKey.A];
                    Vector3 vB = vertices[edgeKey.B];

                    Vector3 avgNormal = (normals[0] + normals[1]).normalized;

                    // Optional: if you tracked triangle centers, you can compute this precisely
                    // Otherwise approximate with edge midpoint and average normal
                    Vector3 edgeMid = (vA + vB) * 0.5f;

                    // To determine convexity, cast a small ray along avgNormal and see if it's facing outward
                    // You can simplify by assuming convex if normals diverge outward:
                    float convexCheck = Vector3.Dot(Vector3.Cross(normals[0], normals[1]), (vB - vA));

                    if (convexCheck > 0f) // convex
                    {
                        AddEdgeToResult(vertices, transform, result, edgeKey, avgNormal);
                    }
                }
            }
        }

        return result;
    }

    private static void AddEdge(Dictionary<EdgeKey, List<Vector3>> edges, EdgeKey key, Vector3 normal)
    {
        if (!edges.ContainsKey(key))
            edges[key] = new List<Vector3>();
        edges[key].Add(normal);
    }

    private static void AddEdgeToResult(Vector3[] vertices, Transform transform, List<Edge> result, EdgeKey key, Vector3 normal)
    {
        result.Add(new Edge
        {
            A = transform.TransformPoint(vertices[key.A]),
            B = transform.TransformPoint(vertices[key.B]),
            Normal = transform.TransformDirection(normal)
        });
    }
}
