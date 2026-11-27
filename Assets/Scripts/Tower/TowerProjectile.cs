using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float hitDistance = 0.04f;

    private Transform _target;
    private float _damage;
    private bool _initialized;

    public void Initialize(Transform target, float damage, float moveSpeed = -1f)
    {
        _target = target;
        _damage = damage;
        if (moveSpeed > 0f)
            speed = moveSpeed;
        _initialized = true;
    }

    private void Update()
    {
        if (!_initialized)
            return;

        if (_target == null || !_target.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = _target.position;
        Vector3 toTarget = targetPos - transform.position;
        float step = speed * Time.deltaTime;

        if (toTarget.sqrMagnitude <= hitDistance * hitDistance || toTarget.magnitude <= step)
        {
            TDEnemy enemy = _target.GetComponentInParent<TDEnemy>();
            if (enemy != null)
            {
                enemy.SetHitSourcePosition(transform.position);
                enemy.TakeDamage(_damage);
            }

            Destroy(gameObject);
            return;
        }

        transform.position += toTarget.normalized * step;
        transform.forward = toTarget.normalized;
    }
}
