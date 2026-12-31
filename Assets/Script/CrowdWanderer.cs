using UnityEngine;
using UnityEngine.AI;

// Generic crowd NPC: strolls to random spots near where it started, pauses, repeats.
// No schedule, no dialogue, it just makes the town feel alive.
[RequireComponent(typeof(NavMeshAgent))]
public class CrowdWanderer : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 15f;                        // how far from "home" it roams
    [SerializeField] private Vector2 pauseRange = new Vector2(2f, 6f);        // min/max seconds to stand still
    [SerializeField] private Vector2 speedRange = new Vector2(1.2f, 2.0f);    // each NPC gets a random walking speed

    private NavMeshAgent agent;
    private Vector3 home;
    private float waitTimer;
    private bool waiting;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        home = transform.position;
        agent.speed = Random.Range(speedRange.x, speedRange.y);

        // Random first pause so a whole crowd doesn't all set off at the same moment.
        waiting = true;
        waitTimer = Random.Range(0f, pauseRange.y);
    }

    private void Update()
    {
        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) PickNewDestination();
            return;
        }

        // Arrived? (pathPending is true while Unity is still working out the route.)
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waiting = true;
            waitTimer = Random.Range(pauseRange.x, pauseRange.y);
        }
    }

    private void PickNewDestination()
    {
        // Random point around home, then snap it to the nearest spot that's actually on the NavMesh.
        Vector3 randomPoint = home + Random.insideUnitSphere * wanderRadius;
        randomPoint.y = home.y;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            waiting = false;
        }
        else
        {
            waitTimer = 1f; // no walkable ground there; try again in a second
        }
    }
}
