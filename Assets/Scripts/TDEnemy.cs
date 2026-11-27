using UnityEngine;
using System;

public class TDEnemy : MonoBehaviour
{
    [SerializeField] private float maxHp = 30f;
    [SerializeField] private float moveSpeed = 0.08f;
    [SerializeField] private float waypointReachRadius = 0.02f;

    [SerializeField] private string ballTag = "Ball";
    [SerializeField] private float ballContactDamage = 30f;
    [SerializeField] private float hitCooldown = 0.15f;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider hitCollider;
    [SerializeField] private float deathLaunchForce = 0.05f;
    [SerializeField] private float deathUpwardForce = 0.05f;
    [SerializeField] private float deathTorque = 0.0025f;
    [SerializeField] private float corpseLifetime = 1.5f;

    private Vector3 _knockbackVelocity;
    private float _knockbackTimer;

    public event Action<TDEnemy> OnDied;
    public event Action<TDEnemy> OnReachedGoal;

    private float _hp;
    private Transform[] _waypoints;
    private int _index;

    private float _nextHitTime;

    private bool _isDead;
    private Vector3 _lastHitSourcePos;

    private bool _isCustomGravity = false;
    private Vector3 _customGravity = new Vector3(0f, -9.81f, 0f);

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    public void Init(Transform[] waypoints)
    {
        _waypoints = waypoints;
        _index = 0;
        _hp = maxHp;
    }

    private void FixedUpdate()
    {
        if (_isCustomGravity && rb != null)
        {
            rb.AddForce(_customGravity, ForceMode.Acceleration);
        }
    }

    private void Update()
    {
        if (_isDead || _waypoints == null || _index >= _waypoints.Length)
            return;

        if (_knockbackTimer > 0f)
        {
            _knockbackTimer -= Time.deltaTime;
            transform.position += _knockbackVelocity * Time.deltaTime;
            return; // pause forward waypoint march briefly while being shoved back
        }

        Transform target = _waypoints[_index];
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) <= waypointReachRadius)
        {
            _index++;
            if (_index >= _waypoints.Length)
            {
                OnReachedGoal?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (_isDead)
            return;

        _hp -= amount;
        if (_hp <= 0f)
            Die();
    }

    public void ApplyKnockback(Vector3 direction, float distance, float duration = 0.18f)
    {
        if (_isDead || duration <= 0.001f || distance <= 0.0001f)
            return;

        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        direction.Normalize();
        _knockbackVelocity = direction * (distance / duration);
        _knockbackTimer = duration;
    }
    private void Die()
    {
        _isDead = true;
        OnDied?.Invoke(this);

        if (hitCollider != null)
            hitCollider.enabled = false;

        if (rb != null)
        {
            rb.isKinematic = false;
            //rb.useGravity = true;
            _isCustomGravity = true;
            rb.constraints = RigidbodyConstraints.None;

            Vector3 pushDir = transform.position - _lastHitSourcePos;
            pushDir.y = 0f;
            pushDir = pushDir.sqrMagnitude > 0.0001f ? pushDir.normalized : Vector3.up;

            rb.AddForce(pushDir * deathLaunchForce + Vector3.up * deathUpwardForce, ForceMode.Impulse);
            rb.AddTorque(UnityEngine.Random.insideUnitSphere * deathTorque, ForceMode.Impulse);
        }

        Destroy(gameObject, corpseLifetime);
    }

    public void HandleChildTriggerEnter(Collider other)
    {
        if (_isDead || Time.time < _nextHitTime)
            return;

        if (!other.CompareTag(ballTag))
            return;

        _nextHitTime = Time.time + hitCooldown;
        _lastHitSourcePos = other.transform.position;
        TakeDamage(ballContactDamage);
    }

    public void SetHitSourcePosition(Vector3 sourcePos)
    {
        _lastHitSourcePos = sourcePos;
    }

}
