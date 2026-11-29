using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [SerializeField] protected float speed = 2.5f;
    [SerializeField] protected float hitDistance = 0.04f;

    protected Transform _target;
    protected float _damage;
    protected bool _initialized;

    public void Initialize(Transform target, float damage, float moveSpeed = -1f)
    {
        _target = target;
        _damage = damage;
        if (moveSpeed > 0f)
            speed = moveSpeed;
        _initialized = true;
    }

    protected virtual void Start()
    {

    }
    protected virtual void Update()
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
            OnImpact();
            return;
        }

        transform.position += toTarget.normalized * step;
        transform.forward = toTarget.normalized;
    }

    protected virtual void OnImpact()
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
}
