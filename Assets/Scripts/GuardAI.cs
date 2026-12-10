using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardAI : MonoBehaviour
{
    public enum AIState { Patrol, Alert, Investigate, Chase, Attack }

    [Header("References")]
    public Transform player;
    public Transform[] waypoints;
    public Animator animator;
    public Renderer body;
    public FloatVariableSO health;
    public GameEventSO onHealthChanged;

    [Header("Patrol")]
    public int startIndex;
    public bool reverse;
    public float patrolSpeed = 2f;

    [Header("Vision")]
    public float visionRange = 15f;
    public float fieldOfView = 100f;

    [Header("Alert / Investigate / Chase")]
    public float alertTime = 1f;
    public float investigateTime = 4f;
    public float chaseSpeed = 4.5f;
    public float memoryTime = 3f;

    [Header("Attack")]
    public float attackRange = 1.8f;
    public float attackDamage = 25f;
    public float attackCooldown = 1.2f;

    static readonly Color[] colours =
    {
        new Color(0.2f, 0.4f, 1f), Color.yellow, new Color(1f, 0.6f, 0f), Color.red, new Color(0.5f, 0f, 0f)
    };

    private AIState state;
    private NavMeshAgent agent;
    private DiveController dive;
    private int waypointIndex;
    private bool jumping;
    private float timer, nextAttack;
    private Vector3 lastSeen;

    Vector3 modelLocalPos;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (animator) modelLocalPos = animator.transform.localPosition;
    }

    private void Start()
    {
        agent.autoTraverseOffMeshLink = false;
        waypointIndex = startIndex;

        dive = player.GetComponent<DiveController>();
        if (!dive) dive = FindFirstObjectByType<DiveController>();

        Enter(AIState.Patrol);
    }

    private void Update()
    {
        if (agent.isOnOffMeshLink)
        {
            if (!jumping) StartCoroutine(Jump());
            return;
        }
        if (jumping || !agent.isOnNavMesh) return;

        if (animator) animator.SetFloat("Speed", agent.velocity.magnitude);

        bool sees = CanSeePlayer();
        if (sees) lastSeen = player.position;

        switch (state)
        {
            case AIState.Patrol:
                Patrol();
                if (sees) Enter(AIState.Alert);
                break;

            case AIState.Alert:
                Face(lastSeen);
                timer -= Time.deltaTime;
                if (timer <= 0f) Enter(sees ? AIState.Chase : AIState.Investigate);
                break;

            case AIState.Investigate:
                if (sees) { Enter(AIState.Chase); break; }
                if (!agent.pathPending && agent.remainingDistance <= 0.5f)
                {
                    transform.Rotate(0f, 90f * Time.deltaTime, 0f);
                    timer -= Time.deltaTime;
                    if (timer <= 0f) Enter(AIState.Patrol);
                }
                break;

            case AIState.Chase:
                agent.SetDestination(lastSeen);
                timer = sees ? memoryTime : timer - Time.deltaTime;
                if (InReach()) Enter(AIState.Attack);
                else if (timer <= 0f) Enter(AIState.Investigate);
                break;

            case AIState.Attack:
                Face(player.position);
                if (Time.time >= nextAttack && !(dive != null && dive.Busy))
                {
                    nextAttack = Time.time + attackCooldown;
                    health.value = Mathf.Max(0f, health.value - attackDamage);
                    onHealthChanged.Raise();
                }
                if (!InReach(0.5f)) Enter(AIState.Chase);
                break;
        }
    }

    private void Enter(AIState next)
    {
        state = next;
        if (body) body.material.color = colours[(int)next];
        agent.isStopped = next == AIState.Alert || next == AIState.Attack;
        agent.speed = next == AIState.Chase ? chaseSpeed : patrolSpeed;
        timer = next == AIState.Alert ? alertTime : next == AIState.Investigate ? investigateTime : memoryTime;
        if (next == AIState.Investigate) agent.SetDestination(lastSeen);
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        agent.SetDestination(waypoints[waypointIndex].position);

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            int step = reverse ? waypoints.Length - 1 : 1;
            waypointIndex = (waypointIndex + step) % waypoints.Length;
        }
    }

    private bool InReach(float margin = 0f)
    {
        float feetY = transform.position.y - agent.baseOffset;
        return Flat(transform.position, player.position) <= attackRange + margin
            && Mathf.Abs(player.position.y - feetY) < 1.5f;
    }

    private void Face(Vector3 point)
    {
        Vector3 d = point - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 8f * Time.deltaTime);
    }

    private static float Flat(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eye = transform.position + Vector3.up * 0.5f;
        Vector3 toPlayer = (player.position + Vector3.up) - eye;
        if (toPlayer.magnitude > visionRange) return false;

        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > fieldOfView / 2f) return false;

        if (Physics.Raycast(eye, toPlayer.normalized, out RaycastHit hit, visionRange))
        {
            if (hit.transform != player && !hit.transform.IsChildOf(player)) return false;
        }

        return true;
    }

    private IEnumerator Jump()
    {
        if (animator) animator.SetFloat("Speed", 0f);
        jumping = true;
        Vector3 start = transform.position;
        Vector3 end = agent.currentOffMeshLinkData.endPos + Vector3.up * agent.baseOffset;
        float duration = Vector3.Distance(start, end) / agent.speed;

        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.position = Vector3.Lerp(start, end, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.5f;
            yield return null;
        }

        transform.position = end;
        agent.CompleteOffMeshLink();
        jumping = false;
    }

    private void OnKilled(bool stealth)
    {
        if (body) body.gameObject.SetActive(false);
        agent.enabled = false;
        enabled = false;
    }

    void LateUpdate()
    {
        if (animator) animator.transform.localPosition = modelLocalPos;
        if (body) body.transform.position = transform.position + Vector3.up * 1.6f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = colours[(int)state];
        Gizmos.DrawWireSphere(transform.position, visionRange);
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0f, -fieldOfView / 2f, 0f) * transform.forward * visionRange);
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0f, fieldOfView / 2f, 0f) * transform.forward * visionRange);
    }
}