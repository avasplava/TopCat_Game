using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MiceCollection miceNeeded;

    [Header("Cats Needs")]
    public int bobbyBigRequirements;
    public int gusRequirements;
    public int minniesRequirements;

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
        }
        else
        {
            Debug.Log("Not Enough Mice for Gus :(");
        }
    }
}
