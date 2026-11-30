using System.Collections.Generic;
using UnityEngine;

public class RuneKnockback : BumperTowerBase
{
    [Header("AOE Knockback")]
    [SerializeField] private float knockbackDistance = 0.08f;
    [SerializeField] private float knockbackDuration = 0.18f;

    [Header("Upgrade Scaling")]
    [SerializeField] private float knockbackDistancePerLevel = 0.015f;
    [SerializeField] private float rangePerLevel = 0.05f;

    private readonly HashSet<TDEnemy> _hitEnemies = new HashSet<TDEnemy>();

    protected override void ActivateTower(Vector3 origin)
    {
        int count = ScanEnemies(origin, range, defaultEnemyLayerMask);
        if (count == 0)
            return;

        _hitEnemies.Clear();

        for (int i = 0; i < count; i++)
        {
            Collider col = _scanBuffer[i];
            if (col == null)
                continue;

            TDEnemy enemy = col.GetComponentInParent<TDEnemy>();
            if (enemy == null || !enemy.gameObject.activeInHierarchy || !_hitEnemies.Add(enemy))
                continue;

            Vector3 pushDir = enemy.transform.position - origin;
            pushDir.y = 0f;
            if (pushDir.sqrMagnitude < 0.0001f)
                pushDir = -transform.forward;

            enemy.SetHitSourcePosition(origin);
            enemy.ApplyKnockback(pushDir.normalized, knockbackDistance, knockbackDuration);
        }
    }

    protected override void OnLevelUpgraded(int newLevel)
    {
        knockbackDistance += knockbackDistancePerLevel;
        range += rangePerLevel;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.75f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
#endif
}