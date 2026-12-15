using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject gusPrefab;


    public void SpawnGus()
    {
        Instantiate(gusPrefab, gameObject.transform.position, Quaternion.identity);
        
    }
}