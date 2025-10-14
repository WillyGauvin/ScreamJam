using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SnapToRaycast))]
public class SnapToRaycastEditor : Editor
{
    void OnSceneGUI()
    {
        SnapToRaycast snapTarget = (SnapToRaycast)target;

        // Only snap while holding Left Shift (or any key you want)
        if (Event.current.shift) // true when Left Shift is held
        {
            Vector3 origin = snapTarget.transform.position;
            Vector3 direction = -snapTarget.transform.forward;

            if (Physics.Raycast(origin, direction, out RaycastHit hit, snapTarget.maxDistance, snapTarget.snapLayer))
            {
                Undo.RecordObject(snapTarget.transform, "Snap Object");
                snapTarget.transform.position = hit.point;

                // Optional: draw a little indicator at the hit
                Handles.color = Color.green;
                Handles.DrawWireDisc(hit.point, hit.normal, 0.2f);
                Handles.DrawLine(origin, hit.point);
            }

            SceneView.lastActiveSceneView.Repaint();
        }
    }
}
