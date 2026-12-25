using UnityEngine;
using UnityEngine.AI;

public class GuardPatrol : MonoBehaviour
{
    public Transform[] waypoints;
    public float patrolSpeed = 2f;
    public float waitTime = 2f;
    public float turnSpeed = 5f;
    public float arriveDistance = 0.3f;

    public float CurrentSpeed { get; private set; }

    private int index;
    private bool waiting;
    private float waitTimer;
    private GuardFSM fsm;
    private NavMeshAgent agent;
    private Vector3 destination;
    private float pathRefreshAt;
    private int obstacleMask;

    public Vector3 FirstWaypointPosition
    {
        get { return (waypoints != null && waypoints.Length > 0) ? waypoints[0].position : transform.position; }
    }

    private void Awake()
    {
        fsm = GetComponent<GuardFSM>();
        obstacleMask = LayerMask.GetMask("Default", "Environment");
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false;
            agent.stoppingDistance = arriveDistance * 0.65f;
        }
    }

    private void Update()
    {
        // If there is no FSM yet, patrol on its own (useful for testing this script alone)
        if (fsm == null) PatrolStep();
    }

    public void PatrolStep()
    {
        CurrentSpeed = 0f;
        if (waypoints == null || waypoints.Length == 0) return;

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                index = (index + 1) % waypoints.Length;
            }
            return;
        }

        if (MoveToward(waypoints[index].position, patrolSpeed))
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    // Coins can hit a wall or prop instead of the floor. Use a nearby reachable
    // point on this guard's NavMesh rather than sending its agent into geometry.
    public bool TryGetInvestigationPoint(Vector3 sound, out Vector3 point)
    {
        point = sound;
        point.y = transform.position.y;
        if (agent == null || !agent.isOnNavMesh)
            return true; // Preserve collider-aware movement in unbaked test scenes.

        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        if (!NavMesh.SamplePosition(sound, out var hit, 2f, filter))
            return false;
        var path = new NavMeshPath();
        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return false;
        point = hit.position;
        return true;
    }

    // Returns true when arrived
    public bool MoveToward(Vector3 target, float speed)
    {
        Vector3 pos = transform.position;
        target.y = pos.y;
        Vector3 to = target - pos;

        if (to.magnitude <= arriveDistance)
        {
            Stop();
            return true;
        }

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.speed = speed;
            if (Time.time >= pathRefreshAt &&
                ((!agent.hasPath && !agent.pathPending) || (destination - target).sqrMagnitude > 0.16f))
            {
                destination = target;
                pathRefreshAt = Time.time + 0.25f;
                agent.SetDestination(target);
            }

            Vector3 travel = agent.desiredVelocity;
            if (travel.sqrMagnitude > 0.01f) FaceDirection(travel);
            CurrentSpeed = agent.velocity.magnitude;
            return false;
        }

        // Test scenes without a baked mesh still block movement at solid geometry.
        FaceDirection(to);
        float step = Mathf.Min(speed * Time.deltaTime, to.magnitude);
        if (step <= 0f || Physics.SphereCast(pos + Vector3.up * 0.7f, 0.3f, to.normalized, out _, step,
                obstacleMask, QueryTriggerInteraction.Ignore))
        {
            CurrentSpeed = 0f;
            return false;
        }

        transform.position += to.normalized * step;
        CurrentSpeed = speed;
        return false;
    }

    public void FaceToward(Vector3 target)
    {
        FaceDirection(target - transform.position);
    }

    private void FaceDirection(Vector3 dir)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    public void StopForCapture()
    {
        CurrentSpeed = 0f;
        if (agent != null) agent.enabled = false;
    }

    public void Stop()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;
        CurrentSpeed = 0f;
    }

    // Called by GuardFSM after the guard is back at the first waypoint
    public void ResumeFromFirstWaypoint()
    {
        index = (waypoints != null && waypoints.Length > 1) ? 1 : 0;
        waiting = false;
    }
}
