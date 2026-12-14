using UnityEngine;

public class TeamBattleStats : MonoBehaviour
{
    public int health;
    public int attackDamage;
    public float attackCooldown;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0);
    }
}
