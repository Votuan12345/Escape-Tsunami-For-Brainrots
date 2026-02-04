using System.Collections.Generic;
using UnityEngine;

public class WanderPointManager : MonoBehaviour
{
    [Header("Wander Points")]
    [SerializeField] private List<WanderPoint> wanderPoints = new();

    public bool TryGetRandomPosition(out Vector3 result)
    {
        result = Vector3.zero;

        if (wanderPoints == null || wanderPoints.Count == 0)
            return false;

        var point = wanderPoints[Random.Range(0, wanderPoints.Count)];

        if (point == null || point.center == null)
            return false;

        result = point.GetRandomPosition();
        return true;
    }


#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (wanderPoints == null)
            return;

        Gizmos.color = Color.green;

        foreach (var p in wanderPoints)
        {
            if (p == null || p.center == null)
                continue;

            Gizmos.DrawWireSphere(p.center.position, p.radius);
            Gizmos.DrawSphere(p.center.position, 0.15f);
        }
    }
#endif
}


[System.Serializable]
public class WanderPoint
{
    public Transform center;
    [Min(0f)] public float radius = 3f;

    public Vector3 GetRandomPosition()
    {
        if (center == null)
            return Vector3.zero;

        Vector2 random2D = Random.insideUnitCircle * radius;

        return new Vector3(
            center.position.x + random2D.x,
            center.position.y,
            center.position.z + random2D.y
        );
    }
}
