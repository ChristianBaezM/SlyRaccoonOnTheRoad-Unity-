using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NavMeshAgent))]
public class WolfAI : MonoBehaviour
{
    public Transform target;                 // Player (frog) assigned at runtime
    public float detectionRadius = 18f;
    public float fieldOfView = 120f;         // degrees
    public float stopDistance = 2.0f;        // attack range
    public float loseSightAfter = 3.0f;      // seconds after last seen
    public LayerMask obstacleMask;           // set to level geometry layers (exclude Player)

    [Header("Optional Patrol")]
    public Transform[] patrolPoints;         // leave empty if not patrolling
    public float patrolPointTolerance = 0.6f;

    [Header("Events")]
    public UnityEvent OnCatchPlayer;

    [Header("On Catch")]
    public bool reloadSceneOnCatch = true;   // restart level when wolf catches player
    bool hasCaughtPlayer = false;

    private NavMeshAgent agent;
    private Animator animator;
    private int patrolIndex = 0;
    private float timeSinceSeen = Mathf.Infinity;
    private Vector3 startPos;

    private enum State { Idle, Patrol, Chase, Attack, Return }
    private State state = State.Idle;

    private void ReturnToStart()
    {
        state = State.Return;
        if (agent != null)
            agent.SetDestination(startPos);
    }
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        startPos = transform.position;
        agent.stoppingDistance = stopDistance * 0.9f;
    }

    void Start()
    {
        state = patrolPoints != null && patrolPoints.Length > 0 ? State.Patrol : State.Idle;
    }

    void Update()
    {
        if (target == null)
        {
            if (state != State.Return) ReturnToStart();
            TickReturn();
            return;
        }

        float dist = Vector3.Distance(transform.position, target.position);
        bool sees = CanSeeTarget();

        if (sees) timeSinceSeen = 0f; else timeSinceSeen += Time.deltaTime;

        switch (state)
        {
            case State.Idle:
            case State.Patrol:
                if (sees && dist <= detectionRadius) state = State.Chase;
                else TickPatrol();
                break;

            case State.Chase:
                if (dist <= stopDistance) { state = State.Attack; agent.ResetPath(); break; }
                if (timeSinceSeen > loseSightAfter) { state = (patrolPoints != null && patrolPoints.Length > 0) ? State.Patrol : State.Return; break; }
                agent.SetDestination(target.position);
                FaceTowards(agent.steeringTarget);
                break;

            case State.Attack:
                // already caught once, just wait for scene reload
                if (hasCaughtPlayer) break;

                FaceTowards(target.position);

                // If the player moved away, go back to chase/return
                if (dist > stopDistance * 1.2f)
                {
                    state = sees ? State.Chase : State.Return;
                    break;
                }

                // We have caught the player
                hasCaughtPlayer = true;

                // Fire optional UnityEvent (for sounds/FX/UI)
                OnCatchPlayer?.Invoke();

                // Reload current scene (like CarHazard)
                if (reloadSceneOnCatch)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                break;
            case State.Return:
                TickReturn();
                break;
        }

        if (animator != null && agent != null)
        {
            float speed = agent.velocity.magnitude;
            animator.SetFloat("Speed", speed);
        }
    }

    private void TickPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (!agent.hasPath) agent.SetDestination(patrolPoints[patrolIndex].position);
        if (Vector3.Distance(transform.position, patrolPoints[patrolIndex].position) <= patrolPointTolerance)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    private void TickReturn()
    {
        if (Vector3.Distance(transform.position, startPos) > patrolPointTolerance)
        {
            if (!agent.hasPath) agent.SetDestination(startPos);
        }
        else
        {
            state = (patrolPoints != null && patrolPoints.Length > 0) ? State.Patrol : State.Idle;
            agent.ResetPath();
        }
    }

    private bool CanSeeTarget()
    {
        Vector3 eyes = transform.position + Vector3.up * 1.3f;
        Vector3 dir = (target.position + Vector3.up * 1.0f) - eyes;

        // FOV
        float angle = Vector3.Angle(transform.forward, dir.normalized);
        if (angle > fieldOfView * 0.5f) return false;

        // Line of sight
        if (Physics.Raycast(eyes, dir.normalized, out RaycastHit hit, detectionRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider.CompareTag("Player");
        }
        return false;
    }

    private void FaceTowards(Vector3 worldPos)
    {
        Vector3 flat = (worldPos - transform.position); flat.y = 0f;
        if (flat.sqrMagnitude < 0.0001f) return;
        Quaternion look = Quaternion.LookRotation(flat);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 8f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
