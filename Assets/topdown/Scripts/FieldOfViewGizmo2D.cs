using UnityEditor;
using UnityEngine;

public static class FieldOfViewGizmo2D
{
    [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
    internal static void DrawFieldOfView(FieldOfView2D view, GizmoType _)
    {
        Vector3 center = view.transform.position;
        Vector3 forward = view.Facing * view.Radius;
        float halfAngle = view.Angle / 2f;

        Handles.color = Color.white;
        Handles.DrawWireDisc(center, Vector3.forward, view.Radius);

        Handles.color = Color.yellow;
        Handles.DrawLine(center, center + Quaternion.Euler(0f, 0f, halfAngle) * forward);
        Handles.DrawLine(center, center + Quaternion.Euler(0f, 0f, -halfAngle) * forward);

        if (view.CanSeePlayer)
        {
            Handles.color = Color.green;
            Handles.DrawLine(center, view.VisiblePlayer.bounds.center);
        }
    }
}
