using UnityEngine;
using UnityEngine.AI;

// Makes an NPC walk to wherever their schedule says they should be.
// Put on a capsule that also has a NavMeshAgent (added automatically thanks to RequireComponent).
[RequireComponent(typeof(NavMeshAgent))]
public class NPCScheduleRunner : MonoBehaviour
{
    [SerializeField] private NPCData data; // drag an NPC Data asset here

    private NavMeshAgent agent;
    private ScheduleEntry current;

    // Handy for later (dialogue, UI): what is this NPC doing right now?
    public string CurrentActivity => current != null ? current.activity : "";

    // Lets other scripts (like NPCInteractable) read this NPC's data.
    public NPCData Data => data;

    // True while the NPC is standing still to talk.
    public bool IsPaused { get; private set; }

    private Transform lookTarget; // who to face while paused (usually the player)

    // Stop walking and turn toward someone (called when a conversation starts).
    public void PauseAndFace(Transform target)
    {
        IsPaused = true;
        lookTarget = target;
        agent.isStopped = true;       // stop following the path...
        agent.velocity = Vector3.zero; // ...and halt right now instead of gliding to a stop
    }

    // Carry on with the schedule (called when the conversation ends).
    public void Resume()
    {
        IsPaused = false;
        lookTarget = null;
        agent.isStopped = false; // the destination is still remembered, so they just continue
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // When two agents meet, the one with the lower number gets right of way.
        // Different priorities mean they sidestep each other instead of both freezing.
        agent.avoidancePriority = Random.Range(30, 70);
    }

    // While paused, smoothly turn to face the player.
    private void Update()
    {
        if (lookTarget == null) return;

        Vector3 direction = lookTarget.position - transform.position;
        direction.y = 0f; // only turn left/right, never tilt
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, 360f * Time.deltaTime);
    }

    // We subscribe in Start (not Awake) so GameClock.Instance is guaranteed to exist,
    // because every Awake runs before any Start.
    private void Start()
    {
        GameClock.Instance.OnHourChanged += HandleHourChanged;
        ApplySchedule(GameClock.Instance.CurrentHour); // work out where to be right now
    }

    // Always unsubscribe when destroyed, or the clock keeps calling a dead object.
    private void OnDestroy()
    {
        if (GameClock.Instance != null)
            GameClock.Instance.OnHourChanged -= HandleHourChanged;
    }

    private void HandleHourChanged(int hour)
    {
        ApplySchedule(hour);
    }

    private void ApplySchedule(float hour)
    {
        ScheduleEntry entry = data.GetEntryAt(hour);

        // Nothing to do if there's no entry or we're already following this one.
        if (entry == null || entry == current) return;
        current = entry;

        LocationPoint point = LocationPoint.Get(entry.locationId);
        if (point == null)
        {
            Debug.LogWarning($"{data.displayName}: no LocationPoint with id '{entry.locationId}'", this);
            return;
        }

        agent.SetDestination(point.GetStandingPosition()); // a spot near the point, so NPCs don't stack up
    }
}
