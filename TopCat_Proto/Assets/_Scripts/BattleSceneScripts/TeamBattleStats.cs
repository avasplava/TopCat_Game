using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamBattleStats : MonoBehaviour
{
    public int playerHealth;
    public int attackDamage;
    public float attackCooldown;
    public float speed;

    public BattleManager _bm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemyBase"))
        {
            _bm.DamageBase();
            Debug.Log("Enemy Base Hit!");
            Destroy(this.gameObject);
        }
    }
}
