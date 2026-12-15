using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBattleStats : MonoBehaviour
{
    public int health;
    public int attackDamage;
    public float attackCooldown;
    private float lastTimeAttacked;
    public float speed;

    public TeamBattleStats playerStats;

    public BattleManager _bm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(-speed * Time.deltaTime, 0, 0);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Attack player
            Attack();
        }
    }

    public void Attack()
    {
        lastTimeAttacked = Time.time;

        if (Time.time < lastTimeAttacked + attackCooldown)
        {
            return;
        }
        else
        {
            playerStats.health -= attackDamage;
            Debug.Log(playerStats.health);
        }

        Debug.Log("Enemy Attacks!");
    }
}
