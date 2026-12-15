using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject bribeScreen;
    public GameObject battleScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ResetGame()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);
        battleScreen.SetActive(false);
        bribeScreen.SetActive(true);

        Debug.Log("Button pressed");
    }
}
