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

    public TeamBattleStats gusStats;
    public TeamBattleStats minnieStats;
    public TeamBattleStats bobbyStats;

    public BattleManager _bm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bm = GameObject.Find("BattleManager").GetComponent<BattleManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(-speed * Time.deltaTime, 0, 0);

        lastTimeAttacked -= Time.deltaTime;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Gus"))
        {

            if (lastTimeAttacked > 0)
            {
                return;
            }
            gusStats = GameObject.Find("Gus_Battle(Clone)").GetComponent<TeamBattleStats>();

            lastTimeAttacked = attackCooldown;
            gusStats.playerHealth -= attackDamage;
            Debug.Log(gusStats.playerHealth);
            Debug.Log("Enemy Attacks!");

            if (gusStats.playerHealth < 0)
            {
                Destroy(gusStats.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Mini"))
        {

            if (lastTimeAttacked > 0)
            {
                return;
            }

            minnieStats = GameObject.Find("Minnie_Battle(Clone)").GetComponent<TeamBattleStats>();

            lastTimeAttacked = attackCooldown;
            minnieStats.playerHealth -= attackDamage;
            Debug.Log(minnieStats.playerHealth);
            Debug.Log("Enemy Attacks!");

            if (minnieStats.playerHealth < 0)
            {
                Destroy(minnieStats.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Bobby"))
        {

            if (lastTimeAttacked > 0)
            {
                return;
            }

            bobbyStats = GameObject.Find("Bobby_Battle(Clone)").GetComponent<TeamBattleStats>();

            lastTimeAttacked = attackCooldown;
            bobbyStats.playerHealth -= attackDamage;
            Debug.Log(bobbyStats.playerHealth);
            Debug.Log("Enemy Attacks!");

            if (bobbyStats.playerHealth < 0)
            {
                Destroy(bobbyStats.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("PlayerBase"))
        {
            _bm.DamagePlayerBase();
            Debug.Log("Player Base Hit!");
            Destroy(this.gameObject);
        }

        if (collision.gameObject.CompareTag("KillZone"))
        {
            Destroy(this.gameObject);
        }
    }
}
