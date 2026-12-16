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

    private float lastTimeSpawned;
    public float spawnCooldown;

    private void Update()
    {
        lastTimeSpawned -= Time.deltaTime;
    }


    public void SpawnGus()
    {
        if (lastTimeSpawned > 0)
        {
            return;
        }

        lastTimeSpawned = spawnCooldown;
        Instantiate(gusPrefab, gameObject.transform.position, Quaternion.identity);
        
    }

    public void SpawnMinnie()
    {
        if (lastTimeSpawned > 0)
        {
            return;
        }

        lastTimeSpawned = spawnCooldown;
        Instantiate(minniePrefab, gameObject.transform.position, Quaternion.identity);
    }

    public void SpawnBobby()
    {
        if (lastTimeSpawned > 0)
        {
            return;
        }

        lastTimeSpawned = spawnCooldown;
        Instantiate(bobbyPrefab, gameObject.transform.position, Quaternion.identity);
    }
}