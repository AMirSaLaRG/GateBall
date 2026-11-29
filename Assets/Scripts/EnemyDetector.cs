using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
    public TDEnemy enemy { private set; get; }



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
