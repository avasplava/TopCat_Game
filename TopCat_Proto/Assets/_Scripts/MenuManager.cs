using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject bribeScreen;
    public GameObject battleScreen;
    public BattleManager _bm;

    public TeamBattleStats gus_tbs;
    public TeamBattleStats minnie_tbs;
    public TeamBattleStats bobby_tbs;

    public int sceneIndex;

    public void MainMenu()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
        battleScreen.SetActive(false);
        bribeScreen.SetActive(true);

        SceneManager.LoadSceneAsync(sceneIndex);
    }

    public void ResetGame()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
        battleScreen.SetActive(false);
        bribeScreen.SetActive(true);

        gus_tbs.playerHealth = gus_tbs.startPlayerHealth;
        gus_tbs.attackDamage = gus_tbs.startAttackDamage;
        gus_tbs.attackCooldown = gus_tbs.startAttackCooldown;
        gus_tbs.speed = gus_tbs.startSpeed;

        minnie_tbs.playerHealth = minnie_tbs.startPlayerHealth;
        minnie_tbs.attackDamage = minnie_tbs.startAttackDamage;
        minnie_tbs.attackCooldown = minnie_tbs.startAttackCooldown;
        minnie_tbs.speed = minnie_tbs.startSpeed;

        bobby_tbs.playerHealth = bobby_tbs.startPlayerHealth;
        bobby_tbs.attackDamage = bobby_tbs.startAttackDamage;
        bobby_tbs.attackCooldown = bobby_tbs.startAttackCooldown;
        bobby_tbs.speed = bobby_tbs.startSpeed;

        _bm.playerBaseHealth = 3;
        _bm.enemyBaseHealth = 3;
    }
}
