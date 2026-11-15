using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using StarterAssets;

public class FollowPlayer : MonoBehaviour
{
    FirstPersonController player;
    NavMeshAgent agent;
    [SerializeField] Transform target;
    EnemyHealth EnemyHealth;
    void Awake(){
        player = FindAnyObjectByType<FirstPersonController>();
        agent = GetComponent<NavMeshAgent>();
        EnemyHealth = GetComponent<EnemyHealth>();
    }
    void Update()
    {
        if(!EnemyHealth.isDead && agent.isOnNavMesh)
        {
            agent.SetDestination(player.transform.position);
        }
    }
}
