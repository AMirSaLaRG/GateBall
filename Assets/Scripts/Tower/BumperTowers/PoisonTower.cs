using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonTower : BumperTowerBase
{
    [Header("Poison Release")]
    [SerializeField] private bool affectAllEnemiesInScene = true;
    [SerializeField] private float initialDamage = 5f;
    [SerializeField] private float tickDamage = 2f;
    [SerializeField] private float tickInterval = 0.5f;
    [SerializeField] private float duration = 3f;

    [Header("Upgrade Scaling")]
    [SerializeField] private float initialDamagePerLevel = 2f;
    [SerializeField] private float tickDamagePerLevel = 1f;
    [SerializeField] private float rangePerLevel = 0.05f;

    private readonly List<TDEnemy> _targetsBuffer = new List<TDEnemy>(32);

    protected override void ActivateTower(Vector3 origin)
    {
        CollectTargets(origin, _targetsBuffer);
        if (_targetsBuffer.Count == 0)
            return;

        for (int i = 0; i < _targetsBuffer.Count; i++)
        {
            TDEnemy enemy = _targetsBuffer[i];
            if (enemy == null)
                continue;

            enemy.SetHitSourcePosition(origin);
            enemy.TakeDamage(initialDamage);
        }

        StartCoroutine(PoisonTickRoutine(_targetsBuffer, origin));
    }

    private void CollectTargets(Vector3 origin, List<TDEnemy> results)
    {
        results.Clear();

        if (affectAllEnemiesInScene)
        {
            TDEnemy[] allEnemies = FindObjectsByType<TDEnemy>(FindObjectsSortMode.None);
            for (int i = 0; i < allEnemies.Length; i++)
            {
                TDEnemy enemy = allEnemies[i];
                if (enemy != null && enemy.gameObject.activeInHierarchy)
                    results.Add(enemy);
            }
            return;
        }

        int count = ScanEnemies(origin, range, defaultEnemyLayerMask);
        for (int i = 0; i < count; i++)
        {
            Collider col = _scanBuffer[i];
            if (col == null)
                continue;

            TDEnemy enemy = col.GetComponentInParent<TDEnemy>();
            if (enemy != null && !results.Contains(enemy))
                results.Add(enemy);
        }
    }

    private IEnumerator PoisonTickRoutine(List<TDEnemy> snapshot, Vector3 sourceOrigin)
    {
        List<TDEnemy> activeTargets = new List<TDEnemy>(snapshot);
        float elapsed = 0f;
        float interval = Mathf.Max(0.05f, tickInterval);

        while (elapsed < duration)
        {
            float waitTime = Mathf.Min(interval, duration - elapsed);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;

            for (int i = activeTargets.Count - 1; i >= 0; i--)
            {
                TDEnemy enemy = activeTargets[i];
                if (enemy == null || !enemy.gameObject.activeInHierarchy)
                {
                    activeTargets.RemoveAt(i);
                    continue;
                }

                enemy.SetHitSourcePosition(sourceOrigin);
                enemy.TakeDamage(tickDamage);
            }

            if (activeTargets.Count == 0)
                yield break;
        }
    }

    protected override void OnLevelUpgraded(int newLevel)
    {
        initialDamage += initialDamagePerLevel;
        tickDamage += tickDamagePerLevel;
        range += rangePerLevel;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (affectAllEnemiesInScene)
            return;

        Gizmos.color = new Color(0.35f, 0.9f, 0.25f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, range);
    }
#endif
}