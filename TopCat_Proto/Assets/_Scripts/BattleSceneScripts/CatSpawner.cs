using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject gusPrefab;
    [SerializeField]
    private GameObject minniePrefab;
    [SerializeField]
    private GameObject bobbyPrefab;


    public void SpawnGus()
    {
        Instantiate(gusPrefab, gameObject.transform.position, Quaternion.identity);
        
    }

    public void SpawnMinnie()
    {
        Instantiate(minniePrefab, gameObject.transform.position, Quaternion.identity);
    }

    public void SpawnBobby()
    {
        Instantiate(bobbyPrefab, gameObject.transform.position, Quaternion.identity);
    }
}