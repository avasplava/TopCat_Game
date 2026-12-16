using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{

    public int playerBaseHealth;
    public int enemyBaseHealth;

    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject battleScreen;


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

    public void DamagePlayerBase()
    {
        //for when your cat has hit the enemys base?
        playerBaseHealth -= 1;
        Debug.Log("Player Base Health: " + playerBaseHealth);
    }

    public void PlayerWin()
    {
        //Bring player to win screen
        winScreen.SetActive(true);
        battleScreen.SetActive(false);

    }

    public void PlayerLose()
    {
        //Bring player to lose screen/back to the bribe scene
        loseScreen.SetActive(true);
        battleScreen.SetActive(false);
    }
}
