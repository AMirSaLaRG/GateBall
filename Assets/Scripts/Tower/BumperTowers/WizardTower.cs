using UnityEngine;

public class WizardTower : BumperTowerBase
{
    [Header("Projectile")]
    [SerializeField] private TowerProjectileChain boltPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float boltSpeed = 3.2f;

    [Header("Chain / Bounce Overrides (Optional)")]
    [SerializeField] private bool overrideChainSettings = false;
    [SerializeField] private int maxBounces = 2;
    [SerializeField] private float bounceRadius = 0.35f;
    [SerializeField, Range(0f, 1f)] private float damageFalloffPerBounce = 0.2f;

    [Header("Upgrade Scaling")]
    [SerializeField] private float damagePerLevel = 4f;
    [SerializeField] private float rangePerLevel = 0.05f;

    protected override void ActivateTower(Vector3 origin)
    {
        Transform target = FindPriorityEnemy(origin, range, defaultEnemyLayerMask);
        if (target == null)
            return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : origin;

        if (boltPrefab != null)
        {
            TowerProjectileChain bolt = Instantiate(boltPrefab, spawnPos, Quaternion.identity);
            bolt.Initialize(target, damage, boltSpeed);

            if (overrideChainSettings)
            {
                bolt.ConfigureChain(maxBounces, bounceRadius, damageFalloffPerBounce, defaultEnemyLayerMask);
            }
        }
        else
        {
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
        Gizmos.color = new Color(0.35f, 0.75f, 1f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
#endif
}