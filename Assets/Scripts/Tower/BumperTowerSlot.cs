using System;
using UnityEngine;

[RequireComponent(typeof(PinballBumper))]
public class BumperTowerSlot : MonoBehaviour
{
    [Header("Mount & Starting Tower")]
    [SerializeField] private Transform towerMountPoint;
    [SerializeField] private BumperTowerBase startingTowerPrefab;
    [SerializeField] private bool buildStartingOnStart = true;

    public event Action<BumperTowerSlot, BumperTowerBase> OnTowerChanged;
    public event Action<BumperTowerSlot, BumperTowerBase, Collision> OnSlotBumperHit;

    private PinballBumper _bumper;
    [SerializeField, HideInInspector] private BumperTowerBase _activeTower;

    public PinballBumper Bumper => _bumper;
    public Transform MountPoint => towerMountPoint != null ? towerMountPoint : transform;
    public BumperTowerBase ActiveTower => _activeTower;
    public bool IsOccupied => _activeTower != null;

    private void Awake()
    {
        _bumper = GetComponent<PinballBumper>();

        if (towerMountPoint == null)
            towerMountPoint = transform;
    }

    private void Start()
    {
        if (!buildStartingOnStart || startingTowerPrefab == null)
            return;

        if (_activeTower != null)
            return;

        BuildTower(startingTowerPrefab);
    }

    private void OnValidate()
    {
        if (_bumper == null)
            _bumper = GetComponent<PinballBumper>();

        if (towerMountPoint == null)
            towerMountPoint = transform;
    }

    private void OnEnable()
    {
        if (_bumper != null)
            _bumper.OnBumperHit += HandleBumperHit;
    }

    private void OnDisable()
    {
        if (_bumper != null)
            _bumper.OnBumperHit -= HandleBumperHit;
    }

    private void HandleBumperHit(PinballBumper hitBumper, Collision collision)
    {
        OnSlotBumperHit?.Invoke(this, _activeTower, collision);
    }

    public BumperTowerBase BuildTower(BumperTowerBase towerPrefab, bool destroyExisting = true)
    {
        if (towerPrefab == null)
            return null;

        if (_activeTower != null)
        {
            if (!destroyExisting)
                return _activeTower;

            ClearTower(invokeEvent: false);
        }

        Transform mount = MountPoint;
        _activeTower = Instantiate(towerPrefab, mount.position, mount.rotation, mount);
        _activeTower.transform.localScale = Vector3.one;

        OnTowerChanged?.Invoke(this, _activeTower);
        return _activeTower;
    }

    public bool TryUpgradeActiveTower()
    {
        if (_activeTower == null)
            return false;

        return _activeTower.TryUpgrade();
    }

    public void ClearTower(bool invokeEvent = true)
    {
        if (_activeTower == null)
            return;

        BumperTowerBase removed = _activeTower;
        _activeTower = null;

        if (Application.isPlaying)
            Destroy(removed.gameObject);
        else
            DestroyImmediate(removed.gameObject);

        if (invokeEvent)
            OnTowerChanged?.Invoke(this, null);
    }

#if UNITY_EDITOR
    [ContextMenu("Build Starting Tower (Edit Mode)")]
    private void ContextBuildStartingTower()
    {
        if (startingTowerPrefab == null)
        {
            Debug.LogWarning($"[{name}] No startingTowerPrefab assigned.", this);
            return;
        }

        if (_activeTower != null)
        {
            Debug.LogWarning($"[{name}] Slot already has an active tower. Clear it first to build fresh.", this);
            return;
        }

        if (towerMountPoint == null)
            towerMountPoint = transform;

        UnityEditor.Undo.RegisterFullObjectHierarchyUndo(gameObject, "Build Starting Tower");
        Transform mount = MountPoint;
        GameObject spawned = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(startingTowerPrefab.gameObject, mount);
        spawned.transform.SetPositionAndRotation(mount.position, mount.rotation);
        spawned.transform.localScale = Vector3.one;
        _activeTower = spawned.GetComponent<BumperTowerBase>();
        UnityEditor.EditorUtility.SetDirty(this);
    }

    [ContextMenu("Clear Tower (Edit Mode)")]
    private void ContextClearTower()
    {
        if (_activeTower == null)
            return;

        UnityEditor.Undo.RegisterFullObjectHierarchyUndo(gameObject, "Clear Tower");
        ClearTower(invokeEvent: false);
        UnityEditor.EditorUtility.SetDirty(this);
    }

    [ContextMenu("Upgrade Active Tower")]
    private void ContextUpgradeTower()
    {
        if (_activeTower == null)
        {
            Debug.LogWarning($"[{name}] No active tower to upgrade.", this);
            return;
        }

        if (!Application.isPlaying)
            UnityEditor.Undo.RecordObject(_activeTower, "Upgrade Active Tower");

        bool upgraded = _activeTower.TryUpgrade();
        Debug.Log($"[{name}] Upgrade result: {upgraded} (Level {_activeTower.CurrentLevel})", this);

        if (!Application.isPlaying)
            UnityEditor.EditorUtility.SetDirty(_activeTower);
    }

    private void OnDrawGizmosSelected()
    {
        Transform mount = towerMountPoint != null ? towerMountPoint : transform;
        Gizmos.color = _activeTower != null
            ? new Color(0.2f, 1f, 0.45f, 0.9f)
            : new Color(1f, 0.85f, 0.2f, 0.9f);

        Gizmos.DrawWireSphere(mount.position, 0.012f);
    }
#endif
}