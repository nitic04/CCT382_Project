using UnityEngine;
using UnityEngine.AI;

public class Chaser : MonoBehaviour
{
    public Transform player;

    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (!player) player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        agent.SetDestination(player.position);
    }
}