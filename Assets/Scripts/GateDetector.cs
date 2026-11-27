using UnityEngine;
using System.Collections.Generic;

public class GateDetector : MonoBehaviour
{
    [SerializeField] private Transform gateAnchor;

    public Vector3 GatePosition => gateAnchor != null ? gateAnchor.position : transform.position;

    public Transform GetClosestEnemyToGate(IEnumerable<Transform> candidates)
    {
        if (candidates == null)
            return null;

        Vector3 gatePos = GatePosition;
        Transform closest = null;
        float bestSqrDist = float.MaxValue;

        foreach (Transform enemy in candidates)
        {
            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                continue;

            float sqrDist = (enemy.position - gatePos).sqrMagnitude;
            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                closest = enemy;
            }
        }

        return closest;
    }

    public Transform GetClosestEnemyToGate(Collider[] colliders, int count)
    {
        if (colliders == null || count <= 0)
            return null;

        Vector3 gatePos = GatePosition;
        Transform closest = null;
        float bestSqrDist = float.MaxValue;

        int limit = Mathf.Min(count, colliders.Length);
        for (int i = 0; i < limit; i++)
        {
            Collider col = colliders[i];
            if (col == null || !col.gameObject.activeInHierarchy)
                continue;

            float sqrDist = (col.transform.position - gatePos).sqrMagnitude;
            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                closest = col.transform;
            }
        }

        return closest;
    }
}
