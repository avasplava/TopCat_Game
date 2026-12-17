using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamBattleStats : MonoBehaviour
{
    [Header("Cat Start of Battle Stats for Resets")] //This is for when the game gets reset without going back to the main menu, so that the stats get reset instead of whatever they were at the end of the battle
    public int startPlayerHealth;
    public int startAttackDamage;
    public float startAttackCooldown;
    public float startSpeed;

    [Header("Cat Stats")]
    public int playerHealth;
    public int attackDamage;
    public float attackCooldown;
    public float speed;
    private float lastTimeAttacked;

    public BattleManager _bm;
    public EnemyBattleStats enemyStats;

    public AudioSource attackEnemyAudio;
    public AudioSource attackBaseAudio;
    public ParticleSystem attackEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bm = GameObject.Find("BattleManager").GetComponent<BattleManager>();
        attackEnemyAudio = GameObject.Find("CatAttackEnemy").GetComponent<AudioSource>();
        attackBaseAudio = GameObject.Find("CatAttackEnemy").GetComponent<AudioSource>();
        attackEffect = GetComponentInChildren<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0); //Makes cat go forward each frame

        lastTimeAttacked -= Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemyBase"))
        {
            _bm.DamageBase();
            attackBaseAudio.Play();
            Debug.Log("Enemy Base Hit!");
            Destroy(this.gameObject);
        }

        if (other.gameObject.CompareTag("Enemy"))
        {
            if (lastTimeAttacked > 0)
            {
                return;
            }

            enemyStats = GameObject.Find("Enemy(Clone)").GetComponent<EnemyBattleStats>();

            lastTimeAttacked = attackCooldown;
            enemyStats.health -= attackDamage;
            attackEnemyAudio.Play();
            attackEffect.Play();
            Debug.Log("Enemy Hit!");

            if (enemyStats.health <= 0)
            {
                Destroy(enemyStats.gameObject);
                attackEnemyAudio.Stop();
            }
        }

        if (other.gameObject.CompareTag("KillZone"))
        {
            Destroy(gameObject);
        }
    }
}
