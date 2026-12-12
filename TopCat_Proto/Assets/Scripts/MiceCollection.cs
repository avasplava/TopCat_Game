using UnityEngine;
using TMPro;

public class MiceCollection : MonoBehaviour
{
    public int mice = 0;

    public TMP_Text miceText;

    private void Update()
    {
        miceText.text = "Mice: " + mice.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Mice"))
        {
            mice++;
            //miceText.text = "Mice: " + mice.ToString();
            Debug.Log(mice);
            Destroy(other.gameObject);
        }
    }
}
