using UnityEngine;

public abstract class BumperTowerBase : Tower
{
    [Header("Bumper Slot Connection")]
    [SerializeField] private BumperTowerSlot ownerSlot;
    [SerializeField, Min(1)] private int hitsRequired = 1;
    [SerializeField, Min(0f)] private float cooldown = 0f;

    public event System.Action<int, int> OnChargeChanged;

    private int _currentCharge;
    private float _cooldownRemaining;

    public BumperTowerSlot OwnerSlot => ownerSlot;
    public int CurrentCharge => _currentCharge;
    public int HitsRequired => hitsRequired;
    public bool IsOnCooldown => _cooldownRemaining > 0f;

    protected override void Awake()
    {
        base.Awake();

        if (ownerSlot == null)
            ownerSlot = GetComponentInParent<BumperTowerSlot>();
    }

    protected virtual void OnEnable()
    {
        if (ownerSlot != null)
            ownerSlot.OnSlotBumperHit += HandleSlotBumperHit;
    }

    protected virtual void OnDisable()
    {
        if (ownerSlot != null)
            ownerSlot.OnSlotBumperHit -= HandleSlotBumperHit;
    }

    protected virtual void Update()
    {
        if (_cooldownRemaining > 0f)
            _cooldownRemaining = Mathf.Max(0f, _cooldownRemaining - Time.deltaTime);
    }

    private void HandleSlotBumperHit(BumperTowerSlot slot, BumperTowerBase activeTower, Collision collision)
    {
        if (activeTower != this || IsOnCooldown)
            return;

        if (hitsRequired <= 1)
        {
            FireWithCooldown();
            return;
        }

        _currentCharge++;
        OnChargeChanged?.Invoke(_currentCharge, hitsRequired);

        if (_currentCharge >= hitsRequired)
        {
            _currentCharge = 0;
            OnChargeChanged?.Invoke(_currentCharge, hitsRequired);
            FireWithCooldown();
        }
    }

    private void FireWithCooldown()
    {
        _cooldownRemaining = cooldown;
        TriggerTower();
    }
}