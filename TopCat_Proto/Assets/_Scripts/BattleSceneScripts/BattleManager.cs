using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{

    public int playerBaseHealth;
    public int enemyBaseHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playerBaseHealth <= 0)
        {
            PlayerLose();
        }

        if(enemyBaseHealth <= 0)
        {
            PlayerWin();
        }
    }

    void DamageBase()
    {
        //for when your cat has hit the enemys base?
    }

    void PlayerWin()
    {
        //Bring player to win screen
        Debug.Log("You are the Top Cat!!!");
    }

    void PlayerLose()
    {
        //Bring player to lose screen/back to the bribe scene
        Debug.Log("Better luck next time...you lost all your health.");
    }
}
