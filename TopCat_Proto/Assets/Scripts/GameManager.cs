using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MiceCollection miceNeeded;

    public TMP_Text partyText;

    [Header("Cats Needs")]
    public int bobbyBigRequirements;
    public int gusRequirements;
    public int minniesRequirements;

    [Header("Bobby Big Stuff")]
    public GameObject bobbyBigModel;
    public GameObject alleyBobbyArea;
    public GameObject bobbyTeamIcon;

    [Header("Minnie Stuff")]
    public GameObject minnieModel;
    public GameObject alleyMinnieArea;
    public GameObject minnieTeamIcon;

    [Header("Gus Stuff")]
    public GameObject gusModel;
    public GameObject alleyGusArea;
    public GameObject gusTeamIcon;

    public bool canBribeBobby;
    public bool canBribeGus;
    public bool canBribeMinnie;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canBribeBobby = false;
        canBribeGus = false;
        canBribeMinnie = false;
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void BribeBobby()
    {
        if(miceNeeded.mice >= bobbyBigRequirements)
        {
            miceNeeded.mice -= bobbyBigRequirements;
            bobbyBigModel.transform.position = alleyBobbyArea.transform.position;
            bobbyTeamIcon.gameObject.SetActive(true);

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Bobby Big :(");
        }
    }

    public void BribeMinnie()
    {
        if (miceNeeded.mice >= minniesRequirements)
        {
            miceNeeded.mice -= minniesRequirements;
            minnieModel.transform.position = alleyMinnieArea.transform.position;
            minnieTeamIcon.gameObject.SetActive(true);

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Minnie :(");
        }
    }

    public void BribeGus()
    {
        if (miceNeeded.mice >= gusRequirements)
        {
            miceNeeded.mice -= gusRequirements;
            gusModel.transform.position = alleyGusArea.transform.position;
            gusTeamIcon.gameObject.SetActive(true);

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Gus :(");
        }
    }
}
