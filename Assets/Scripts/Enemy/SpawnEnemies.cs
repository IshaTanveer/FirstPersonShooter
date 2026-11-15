using System;
using System.Collections;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] EnemyHealth EnemyPrefab;
    [SerializeField] Transform SpawnPosition;
    [SerializeField] float EnemySpawnDelay= 5.0f;
    PoolManager<EnemyHealth> EnemyPool;
    [SerializeField] private int defautlCapacity = 20;
    [SerializeField] private int maxSize = 100;
    void Start()
    {
        StartCoroutine(SpawnTheEnemies());
    }
    void Awake()
    {
        EnemyPool = new PoolManager<EnemyHealth>(EnemyPrefab, defautlCapacity, maxSize);
    }
    IEnumerator SpawnTheEnemies()
    {
        while (true) // do this whilw player is still alive
        {
            EnemyHealth enemy = EnemyPool.Get();
            enemy.pool = EnemyPool;
            enemy.Respawn(SpawnPosition.position, Quaternion.identity);
            yield return new WaitForSeconds(EnemySpawnDelay);
        }
    }
}