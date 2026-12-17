using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public int playerBaseHealth;
    public GameObject starOne, starTwo, starThree;
    public int enemyBaseHealth;
    public GameObject evilStarOne, evilStarTwo, evilStarThree;

    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject battleScreen;

    public AudioSource enemyBaseAudio;
    public AudioSource playerBaseAudio;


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

        if (playerBaseHealth == 3)
        {
            starThree.SetActive(true);
            starTwo.SetActive(true);
            starOne.SetActive(true);
        }

        if (playerBaseHealth == 2)
        {
            starThree.SetActive(false);
        }

        if (playerBaseHealth == 1)
        {
            starThree.SetActive(false);
            starTwo.SetActive(false);
        }

        if (enemyBaseHealth == 3)
        {
            evilStarThree.SetActive(true);
            evilStarTwo.SetActive(true);
            evilStarOne.SetActive(true);
        }

        if (enemyBaseHealth == 2)
        {
            evilStarOne.SetActive(false);
        }

        if (enemyBaseHealth == 1)
        {
            evilStarOne.SetActive(false);
            evilStarTwo.SetActive(false);
        }
    }

    public void DamageBase()
    {
        //for when your cat has hit the enemys base?
        enemyBaseHealth -= 1;
        Debug.Log("Enemy Base Health: " + enemyBaseHealth);
        enemyBaseAudio.Play();
    }

    public void DamagePlayerBase()
    {
        //for when your cat has hit the enemys base?
        playerBaseHealth -= 1;
        Debug.Log("Player Base Health: " + playerBaseHealth);
        playerBaseAudio.Play();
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
