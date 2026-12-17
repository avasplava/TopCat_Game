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
    public GameObject bobbyBribeInteraction;

    [Header("Minnie Stuff")]
    public GameObject minnieModel;
    public GameObject alleyMinnieArea;
    public GameObject minnieTeamIcon;
    public GameObject minnieBribeInteraction;

    [Header("Gus Stuff")]
    public GameObject gusModel;
    public GameObject alleyGusArea;
    public GameObject gusTeamIcon;
    public GameObject gusBribeInteraction;

    public bool bribeBobby;
    public bool bribeGus;
    public bool bribeMinnie;

    public AudioSource catCollectedSound;
    public ParticleSystem starEffect;

    public GameObject battleAreaUnlock; //to transition into the battle scene
    public GameObject notEnoughMice;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bribeBobby = false;
        bribeGus = false;
        bribeMinnie = false;
        battleAreaUnlock.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
       if (bribeBobby && bribeGus && bribeMinnie == true)
        {
            battleAreaUnlock.SetActive(true);
        }
    }

    public void BribeBobby()
    {
        if(miceNeeded.mice >= bobbyBigRequirements)
        {
            miceNeeded.mice -= bobbyBigRequirements;
            bobbyBigModel.transform.position = alleyBobbyArea.transform.position;
            bobbyTeamIcon.gameObject.SetActive(true);
            bobbyBribeInteraction.SetActive(false);
            bribeBobby = true;
            catCollectedSound.Play();
            starEffect.Play();

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Bobby Big :(");
            notEnoughMice.SetActive(true);
        }
    }

    public void BribeMinnie()
    {
        if (miceNeeded.mice >= minniesRequirements)
        {
            miceNeeded.mice -= minniesRequirements;
            minnieModel.transform.position = alleyMinnieArea.transform.position;
            minnieTeamIcon.gameObject.SetActive(true);
            minnieBribeInteraction.SetActive(false);
            bribeMinnie = true;
            catCollectedSound.Play();
            starEffect.Play();

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Minnie :(");
            notEnoughMice.SetActive(true);
        }
    }

    public void BribeGus()
    {
        if (miceNeeded.mice >= gusRequirements)
        {
            miceNeeded.mice -= gusRequirements;
            gusModel.transform.position = alleyGusArea.transform.position;
            gusTeamIcon.gameObject.SetActive(true);
            gusBribeInteraction.SetActive(false);
            bribeGus = true;
            catCollectedSound.Play();
            starEffect.Play();

            partyText.text = "Party: ";
        }
        else
        {
            Debug.Log("Not Enough Mice for Gus :(");
            notEnoughMice.SetActive(true);
        }
    }
}
