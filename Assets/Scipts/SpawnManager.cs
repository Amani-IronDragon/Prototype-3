using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject obsctalePrefab;
    private Vector3 spawnPos = new Vector3(5, 0, 0);

    private float startDelay = 2;
    private float repeatRate = 2;

    void Start()
    {
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }

    void SpawnObstacle()
    {
        Instantiate(obsctalePrefab, spawnPos, obsctalePrefab.transform.rotation);
    }
}
