using System;
using UnityEngine;

public abstract class Tower : MonoBehaviour
{
    [Header("Identity & Presentation")]
    [SerializeField] private string towerName;
    [SerializeField] private int goldCost = 100;
    [SerializeField] private Sprite icon;

    [Header("Combat & Progression")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 3;
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float range = 4f;

    [Header("Targeting")]
    [SerializeField] private GateDetector gateDetector;
    [SerializeField] protected LayerMask defaultEnemyLayerMask;
    [SerializeField] private int maxScanResults = 24;

    protected Collider[] _scanBuffer;

    protected GateDetector GateDetector => gateDetector;

    public event Action<Vector3> OnTowerTriggered;
    public event Action<int> OnTowerUpgraded;

    public string TowerName => towerName;
    public int GoldCost => goldCost;
    public Sprite Icon => icon;
    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;
    public float Damage => damage;
    public float Range => range;

    public virtual bool TryUpgrade()
    {
        if (currentLevel >= maxLevel)
            return false;

        currentLevel++;
        OnLevelUpgraded(currentLevel);
        OnTowerUpgraded?.Invoke(currentLevel);
        return true;
    }

    protected virtual void Awake()
    {
        if (_scanBuffer == null || _scanBuffer.Length < Mathf.Max(4, maxScanResults))
            _scanBuffer = new Collider[Mathf.Max(4, maxScanResults)];

        if (gateDetector == null)
            gateDetector = FindFirstObjectByType<GateDetector>();
    }

    public void SetGateDetector(GateDetector detector)
    {
        gateDetector = detector;
    }
    protected virtual void OnLevelUpgraded(int newLevel) { }

    protected void TriggerTower()
    {
        Vector3 origin = transform.position;
        OnTowerTriggered?.Invoke(origin);
        ActivateTower(origin);
    }

    protected int ScanEnemies(Vector3 origin, float scanRange, LayerMask mask)
    {
        if (_scanBuffer == null)
            _scanBuffer = new Collider[Mathf.Max(4, maxScanResults)];

        LayerMask effectiveMask = mask.value != 0 ? mask : defaultEnemyLayerMask;
        return Physics.OverlapSphereNonAlloc(
            origin,
            scanRange,
            _scanBuffer,
            effectiveMask,
            QueryTriggerInteraction.Collide
        );
    }

    protected Transform FindPriorityEnemy(Vector3 origin, float scanRange, LayerMask mask)
    {
        int hitCount = ScanEnemies(origin, scanRange, mask);
        if (hitCount <= 0)
            return null;

        if (gateDetector != null)
        {
            Transform gatePriority = gateDetector.GetClosestEnemyToGate(_scanBuffer, hitCount);
            if (gatePriority != null)
                return gatePriority;
        }

        Transform closestToOrigin = null;
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = _scanBuffer[i];
            if (hit == null || !hit.gameObject.activeInHierarchy)
                continue;

            float sqrDist = (hit.transform.position - origin).sqrMagnitude;
            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                closestToOrigin = hit.transform;
            }
        }

        return closestToOrigin;
    }
    protected abstract void ActivateTower(Vector3 origin);
}