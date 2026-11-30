using UnityEngine;

public class CanonTower : BumperTowerBase
{

    [Header("Projectile")]
    [SerializeField] private TowerProjectile canonBallPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float canonSpeed = 2.5f;

    [Header("Upgrade Scaling")]
    [SerializeField] private float damagePerLevel = 4f;
    [SerializeField] private float rangePerLevel = 0.25f;


    protected override void ActivateTower(Vector3 origin)
    {
        Transform target = FindPriorityEnemy(origin, range, defaultEnemyLayerMask);
        if (target == null)
            return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : origin;

        if (canonBallPrefab != null)
        {
            TowerProjectile canonBall = Instantiate(canonBallPrefab, spawnPos, Quaternion.identity);
            canonBall.Initialize(target, damage, canonSpeed);
        }
        else
        {
            // Fallback if no arrow prefab is assigned yet
            TDEnemy enemy = target.GetComponentInParent<TDEnemy>();
            if (enemy != null)
            {
                enemy.SetHitSourcePosition(spawnPos);
                enemy.TakeDamage(damage);
            }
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
        Gizmos.color = new Color(0.2f, 0.9f, 0.3f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
#endif
}
