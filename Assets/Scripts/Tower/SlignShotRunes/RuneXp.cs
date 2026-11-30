using System;
using UnityEngine;

public class RuneXp : BumperTowerBase
{
    public static event Action<float, Vector3> OnXpGranted;

    [Header("XP Rune")]
    [SerializeField] private float xpAmount = 15f;

    [Header("Upgrade Scaling")]
    [SerializeField] private float xpPerLevel = 7.5f;

    protected override void ActivateTower(Vector3 origin)
    {
        if (xpAmount <= 0f)
            return;

        AwardXp(xpAmount, origin);
    }

    protected virtual void AwardXp(float amount, Vector3 origin)
    {
        // Connect to your XP / Progression system here; listeners can spawn floating text or VFX.
        OnXpGranted?.Invoke(amount, origin);
    }

    protected override void OnLevelUpgraded(int newLevel)
    {
        xpAmount += xpPerLevel;
    }
}