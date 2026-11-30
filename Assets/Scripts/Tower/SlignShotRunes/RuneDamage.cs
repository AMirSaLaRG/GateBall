using System.Collections.Generic;
using UnityEngine;

public class RuneDamage : BumperTowerBase
{
    [Header("Upgrade Scaling")]
    [SerializeField] private float damagePerLevel = 5f;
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

            enemy.SetHitSourcePosition(origin);
            enemy.TakeDamage(damage);
        }
    }

    protected override void OnLevelUpgraded(int newLevel)
    {
        damage += damagePerLevel;
        range += rangePerLevel;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.25f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
#endif
}