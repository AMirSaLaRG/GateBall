using DG.Tweening;
using UnityEngine;

public class TowerProjectileCanonBall : TowerProjectile
{
    [Header("Canon Curve Setup")]
    [SerializeField] private float impactAoe = .1f;
    [SerializeField] private LayerMask whatIsEnemy;
    [SerializeField] private float jumpPower;
    [SerializeField] private Vector2 minMaxImapctTime = new Vector2(0.25f, 1f);
    [SerializeField] private float maxAttackSpeed = 10;

    protected override void Start()
    {
        float t = Mathf.Clamp01(speed / maxAttackSpeed);
        float duration = Mathf.Lerp(minMaxImapctTime.y, minMaxImapctTime.x, t);
        

        transform.DOJump(_target.position, jumpPower, 1, duration).OnComplete(() => OnImpact());

    }
    protected override void Update()
    {
        
    }

    protected override void OnImpact()
    {

        Collider[] hits = Physics.OverlapSphere(transform.position, impactAoe, whatIsEnemy, QueryTriggerInteraction.Ignore);

        foreach (var col in hits)
        {


            if (col.TryGetComponent<TDEnemy>(out var enemy))
            {
                enemy.SetHitSourcePosition(transform.position);
                enemy.TakeDamage(_damage);
            }
        }

        Destroy(gameObject);
        return;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, impactAoe);
    }
}
