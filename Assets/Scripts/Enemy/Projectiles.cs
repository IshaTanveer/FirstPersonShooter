using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Projectiles : MonoBehaviour
{
    [Tooltip("speed of the projectile")]
    [SerializeField] float speed = 2.0f;
    [Tooltip("partilces to play when projectile is destroyed")]
    [SerializeField] GameObject deathParticles;
    int damage;
    Rigidbody rb;
    public PoolManager<Projectiles> pool {get; set;}
    bool hasHitSomething = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void OnEnable()
    {
        hasHitSomething = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
    void FixedUpdate()
    {
        rb.linearVelocity = transform.forward * speed;
    }
    public void InitDamage(int damage)
    {
        this.damage = damage;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<TurretController>() != null) return;
        HitSomething(other);
        
    }
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponentInParent<TurretController>() !=null ) return;
        HitSomething(collision.collider);
    }
    void HitSomething(Collider other)
    {
        if(hasHitSomething) return;
        hasHitSomething = true;
        PlayerHealth playerHealth = other.transform.root.GetComponentInChildren<PlayerHealth>();
        if(playerHealth != null)playerHealth.TakeDamage(damage);
        Instantiate(deathParticles, transform.position, Quaternion.identity); //dont Instantiate evertime use object pooling
        pool.Release(this);

    }
}
