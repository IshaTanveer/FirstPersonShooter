using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class TurretController : MonoBehaviour
{
    [SerializeField] Transform TurretHead;
    [SerializeField] Transform player;
    [SerializeField] Transform spawnPoint;
    [SerializeField] Projectiles projectilePrefab;
    PoolManager<Projectiles> projecilePool;
    [SerializeField] private int defautlCapacity = 20;
    [SerializeField] private int maxSize = 100;
    [SerializeField] float projectileShootDelay = 5f;
    [SerializeField] int damage;
    void Awake()
    {
        projecilePool = new PoolManager<Projectiles>(projectilePrefab, defautlCapacity, maxSize);
    }
    void Start()
    {
        StartCoroutine(FacePlayer());
        StartCoroutine(FireProjectile());
    }
    IEnumerator FacePlayer()
    {
        while (true) // do this whilw player is still alive
        {
            TurretHead.LookAt(player.position);
            yield return null;
        }
    }
    IEnumerator FireProjectile()
    {
        while (true) // do this whilw player is still alive
        {
            Projectiles projectile = projecilePool.Get();
            projectile.pool = projecilePool;
            projectile.transform.SetPositionAndRotation( spawnPoint.position, Quaternion.LookRotation(player.position - spawnPoint.position));
            projectile.transform.LookAt(player);
            projectile.InitDamage(damage);
            yield return new WaitForSeconds(projectileShootDelay);
        }
    }
}
