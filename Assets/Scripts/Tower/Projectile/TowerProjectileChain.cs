using System.Collections.Generic;
using UnityEngine;

public class TowerProjectileChain : TowerProjectile
{
    [Header("Chain Bounce Settings")]
    [SerializeField] private int remainingBounces = 2;
    [SerializeField] private float bounceRadius = 0.35f;
    [SerializeField, Range(0f, 1f)] private float damageFalloffPerBounce = 0.2f;
    [SerializeField] private LayerMask enemyLayerMask;

    private static readonly Collider[] _bounceBuffer = new Collider[24];
    private readonly HashSet<TDEnemy> _hitEnemies = new HashSet<TDEnemy>();
    private float _currentDamage;
    private bool _hasStarted;

    public void ConfigureChain(int bounces, float radius, float falloff, LayerMask layerMask)
    {
        remainingBounces = Mathf.Max(0, bounces);
        bounceRadius = Mathf.Max(0.01f, radius);
        damageFalloffPerBounce = Mathf.Clamp01(falloff);
        enemyLayerMask = layerMask;
    }

    protected override void Start()
    {
        _currentDamage = _damage;
        _hasStarted = true;
    }

    protected override void Update()
    {
        if (!_hasStarted)
            _currentDamage = _damage;

        if (_target == null || !_target.gameObject.activeInHierarchy)
        {
            if (!TryRetargetNextEnemy(transform.position))
                Destroy(gameObject);
            return;
        }

        Vector3 targetPos = _target.position;
        Vector3 toTarget = targetPos - transform.position;
        float step = speed * Time.deltaTime;

        if (toTarget.sqrMagnitude <= hitDistance * hitDistance || toTarget.magnitude <= step)
        {
            transform.position = targetPos;
            OnImpact();
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * step;
        if (dir.sqrMagnitude > 0.0001f)
            transform.forward = dir;
    }

    protected override void OnImpact()
    {
        Vector3 impactPos = transform.position;

        if (_target != null)
        {
            TDEnemy hitEnemy = _target.GetComponentInParent<TDEnemy>();
            if (hitEnemy != null)
            {
                _hitEnemies.Add(hitEnemy);
                hitEnemy.SetHitSourcePosition(impactPos);
                hitEnemy.TakeDamage(_currentDamage);
            }
        }

        if (remainingBounces > 0 && TryRetargetNextEnemy(impactPos))
        {
            remainingBounces--;
            _currentDamage *= (1f - damageFalloffPerBounce);
            return;
        }

        Destroy(gameObject);
    }

    private bool TryRetargetNextEnemy(Vector3 fromPos)
    {
        int count = Physics.OverlapSphereNonAlloc(
            fromPos,
            bounceRadius,
            _bounceBuffer,
            enemyLayerMask,
            QueryTriggerInteraction.Collide
        );

        Transform bestTarget = null;
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider col = _bounceBuffer[i];
            if (col == null)
                continue;

            TDEnemy candidate = col.GetComponentInParent<TDEnemy>();
            if (candidate == null || !candidate.gameObject.activeInHierarchy || _hitEnemies.Contains(candidate))
                continue;

            float sqrDist = (candidate.transform.position - fromPos).sqrMagnitude;
            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                bestTarget = candidate.transform;
            }
        }

        if (bestTarget == null)
            return false;

        _target = bestTarget;
        return true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.35f, 0.75f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, bounceRadius);
    }
#endif
}