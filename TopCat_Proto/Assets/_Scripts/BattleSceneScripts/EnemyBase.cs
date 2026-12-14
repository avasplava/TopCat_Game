using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public BattleManager _bm;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _bm.DamageBase();
            Debug.Log("Enemy Base Hit!");
            Destroy(other);
        }
    }
}
