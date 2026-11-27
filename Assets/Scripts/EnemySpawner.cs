using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private TDEnemy enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int enemiesToSpawn = 5;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (enemyPrefab != null && spawnPoint != null)
            {
                TDEnemy enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                enemy.Init(waypoints);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
