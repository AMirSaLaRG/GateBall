using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    [SerializeField] private TDEnemy enemy;

    private void Awake()
    {
        if (enemy == null)
            enemy = GetComponentInParent<TDEnemy>();
    }

    private void OnTriggerEnter(Collider other)
    {
        enemy?.HandleChildTriggerEnter(other);
    }
}
