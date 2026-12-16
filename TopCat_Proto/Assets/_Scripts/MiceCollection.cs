using UnityEngine;
using TMPro;

public class MiceCollection : MonoBehaviour
{
    public int mice = 0;

    public TMP_Text miceText;
    public AudioSource miceCollectedSound;

    private void Update()
    {
        miceText.text = mice.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mice"))
        {
            mice++;
            miceCollectedSound.Play();
            //miceText.text = "Mice: " + mice.ToString();
            Debug.Log(mice);
            Destroy(other.gameObject);
        }
    }
}
