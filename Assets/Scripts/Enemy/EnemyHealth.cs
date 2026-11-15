using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] GameObject deathParticles;
    public PoolManager<EnemyHealth> pool {get; set;}
    int currentHealth;
    public bool isDead {get; set;} = false;
    void Start(){
        currentHealth = maxHealth;
    }
    void OnEnable()
    {
        currentHealth = maxHealth;
        isDead = false;
    }
    public void TakeDamage(int damage){
        currentHealth = currentHealth - damage;
        if(currentHealth <= 0) Death();
    }
    void Death(){
        if(isDead) return;
        isDead = true;
        
        Instantiate(deathParticles, transform.position, Quaternion.identity);
        if(pool != null) pool.Release(this);
    }
    public void Respawn(Vector3 pos, Quaternion rot)
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        transform.SetPositionAndRotation(pos, rot);
        agent.enabled = true;
    }
}
