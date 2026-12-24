using UnityEditor;
using UnityEngine;

namespace Dreams.Platform.NpcStaticDataService.Editor
{
    [CustomEditor(typeof(NpcSpawnPointMark))]
    internal sealed class NpcSpawnPointMarkEditor : UnityEditor.Editor
    {
        [DrawGizmo(GizmoType.Active | GizmoType.Pickable | GizmoType.NonSelected)]
        public static void RenderCustomGizmo(NpcSpawnPointMark spawnPoint, GizmoType gizmo)
        {
            Gizmos.color = spawnPoint.Color;
            Gizmos.DrawSphere(spawnPoint.transform.position, 0.5f);

            if (spawnPoint.WayPoints == null)
                return;

            foreach (NpcPatrolWayPointMark wayPoint in spawnPoint.WayPoints)
                Gizmos.DrawSphere(wayPoint.transform.position, 0.25f);

            int count = spawnPoint.WayPoints.Length;

            if (count < 2)
                return;

            for (int i = 0; i < count; i++)
            {
                Vector3 current = spawnPoint.WayPoints[i].transform.position;
                Vector3 next = spawnPoint.WayPoints[(i + 1) % count].transform.position;

                Gizmos.DrawLine(current, next);
            }
        }
    }
}