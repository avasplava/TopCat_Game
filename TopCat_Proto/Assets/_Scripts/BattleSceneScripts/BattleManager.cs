using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{

    public int playerBaseHealth;
    public int enemyBaseHealth;

    public GameObject winScreen;
    public GameObject loseScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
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

    public void DamageBase()
    {
        //for when your cat has hit the enemys base?
        enemyBaseHealth -= 1;
        Debug.Log("Enemy Base Health: " + enemyBaseHealth);
    }

    public void PlayerWin()
    {
        //Bring player to win screen
        Debug.Log("You are the Top Cat!!!");
        winScreen.SetActive(true);
    }

    public void PlayerLose()
    {
        //Bring player to lose screen/back to the bribe scene
        Debug.Log("Better luck next time...you lost all your health.");
        loseScreen.SetActive(true);
    }
}
