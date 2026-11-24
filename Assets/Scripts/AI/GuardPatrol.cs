using UnityEngine;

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

    public Vector3 FirstWaypointPosition
    {
        get { return (waypoints != null && waypoints.Length > 0) ? waypoints[0].position : transform.position; }
    }

    private void Awake()
    {
        fsm = GetComponent<GuardFSM>();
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

    // Returns true when arrived
    public bool MoveToward(Vector3 target, float speed)
    {
        Vector3 pos = transform.position;
        target.y = pos.y;
        Vector3 to = target - pos;

        if (to.magnitude <= arriveDistance)
        {
            CurrentSpeed = 0f;
            return true;
        }

        FaceDirection(to);
        transform.position = Vector3.MoveTowards(pos, target, speed * Time.deltaTime);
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

    public void Stop()
    {
        CurrentSpeed = 0f;
    }

    // Called by GuardFSM after the guard is back at the first waypoint
    public void ResumeFromFirstWaypoint()
    {
        index = (waypoints != null && waypoints.Length > 1) ? 1 : 0;
        waiting = false;
    }
}
