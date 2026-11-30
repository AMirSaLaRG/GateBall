using System;
using UnityEngine;

public class RuneGold : BumperTowerBase
{
    public static event Action<int, Vector3> OnGoldGranted;

    [Header("Gold Rune")]
    [SerializeField] private int goldAmount = 10;

    [Header("Upgrade Scaling")]
    [SerializeField] private int goldPerLevel = 5;

    protected override void ActivateTower(Vector3 origin)
    {
        if (goldAmount <= 0)
            return;

        AwardGold(goldAmount, origin);
    }

    protected virtual void AwardGold(int amount, Vector3 origin)
    {
        // Connect to your Gold / Economy system here; listeners can spawn floating text or VFX.
        OnGoldGranted?.Invoke(amount, origin);
    }

    protected override void OnLevelUpgraded(int newLevel)
    {
        goldAmount += goldPerLevel;
    }
}