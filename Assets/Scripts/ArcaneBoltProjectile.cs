using UnityEngine;

public class ArcaneBoltProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 1.8f; // tuned for ~1.5m playfield
    [SerializeField] private float hitRadius = 0.03f;
    [SerializeField] private float maxLifetime = 3f;
    [SerializeField] private GameObject impactVfxPrefab;

    private TDEnemy _target;
    private Vector3 _lastKnownPos;
    private float _damage;
    private bool _hasHit;

    public void Initialize(TDEnemy target, float damage)
    {
        _target = target;
        _damage = damage;
        _lastKnownPos = target != null ? target.transform.position : transform.position + transform.forward * 0.2f;
        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        if (_hasHit)
            return;

        if (_target != null)
        {
            _lastKnownPos = _target.transform.position;
        }

        Vector3 toTarget = _lastKnownPos - transform.position;
        float step = speed * Time.deltaTime;

        if (toTarget.sqrMagnitude <= hitRadius * hitRadius || toTarget.magnitude <= step)
        {
            Impact();
            return;
        }

        Vector3 dir = toTarget.normalized;
        transform.position += dir * step;
        transform.forward = dir;
    }

    private void Impact()
    {
        _hasHit = true;

        // Single-target: only damages the locked enemy if it's still alive/present
        if (_target != null)
        {
            _target.TakeDamage(_damage);
        }

        if (impactVfxPrefab != null)
        {
            GameObject vfx = Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, 1.5f);
        }

        Destroy(gameObject);
    }
}
