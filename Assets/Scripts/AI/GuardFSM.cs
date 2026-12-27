using UnityEngine;
using UnityEngine.Events;

public enum GuardState { Patrol, Suspicious, Chase, Search, Return }

[RequireComponent(typeof(GuardVision))]
[RequireComponent(typeof(GuardPatrol))]
public class GuardFSM : MonoBehaviour
{
    public GuardState state = GuardState.Patrol;

    [Header("Speeds")]
    public float chaseSpeed = 4.5f;
    public float searchSpeed = 2.5f;
    public float returnSpeed = 3f;

    [Header("Thresholds")]
    public float suspiciousThreshold = 20f;
    public float chaseThreshold = 50f;

    [Header("Timers")]
    public float loseSightTime = 3f;
    public float searchDuration = 5f;
    public float lookAroundSpeed = 60f;

    [Header("Noise investigation")]
    [SerializeField, Min(1f)] private float investigationTravelTimeout = 15f;
    [SerializeField, Min(0.1f)] private float noiseLookDuration = 2f;

    [Header("Touch")]
    public float catchDistance = 1.2f;
    public float touchDamage = 25f;
    public float touchSuspicion = 30f;
    public float touchCooldown = 1.5f;

    [Header("Events")]
    public UnityEvent OnPlayerSpotted;
    public UnityEvent<GuardState> OnStateChanged;

    public bool logStates = true;

    private GuardVision vision;
    private GuardPatrol patrol;
    private float lostSightTimer;
    private float investigationUntil;
    private Vector3 investigationPosition;
    private bool investigatingNoise;
    private float noiseLookRemaining;
    private float lastLocalEvidence = float.NegativeInfinity;
    private float searchTimer;
    private float lastTouchTime = -999f;
    private Transform cachedPlayerT;
    private PlayerHealth cachedHealth;

    private void Awake()
    {
        vision = GetComponent<GuardVision>();
        patrol = GetComponent<GuardPatrol>();
    }

    // FSM reads suspicion from DetectionManager, it keeps no float of its own
    private float Suspicion()
    {
        return DetectionManager.Instance != null ? DetectionManager.Instance.suspicion : 0f;
    }

    // Louder distractions (coins) can ask for a longer look around than the default.
    public void InvestigateNoise(Vector3 position, float minLookDuration = 0f)
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0f ||
            (GameManager.Instance != null && GameManager.Instance.isMissionOver) ||
            state == GuardState.Chase || investigatingNoise ||
            (vision.canSeePlayer && Suspicion() >= chaseThreshold))
            return;

        if (!patrol.TryGetInvestigationPoint(position, out investigationPosition))
            return;
        investigatingNoise = true;
        investigationUntil = Time.time + investigationTravelTimeout;
        noiseLookRemaining = Mathf.Max(noiseLookDuration, minLookDuration);
        lastLocalEvidence = Time.time;
        SetState(GuardState.Suspicious);
    }

    private void Update()
    {
        float s = Suspicion();
        bool sees = vision.canSeePlayer;
        if (sees || vision.CanHearPlayer) lastLocalEvidence = Time.time;
        if (vision.CanHearPlayer && !sees && state != GuardState.Chase)
            InvestigateNoise(vision.LastHeardPosition);

        switch (state)
        {
            case GuardState.Patrol:
                patrol.PatrolStep();
                if ((sees || vision.CanHearPlayer) && s >= suspiciousThreshold)
                    SetState(GuardState.Suspicious);
                break;

            case GuardState.Suspicious:
                if (sees && s >= chaseThreshold)
                {
                    investigationUntil = 0f;
                    SetState(GuardState.Chase);
                    break;
                }
                if (investigatingNoise)
                {
                    if (Time.time >= investigationUntil)
                    {
                        patrol.Stop();
                        SetState(GuardState.Return);
                    }
                    else if (patrol.MoveToward(investigationPosition, searchSpeed))
                    {
                        // The search time starts on arrival, not while walking there.
                        // Keep pushing the travel timeout back so it cannot cut the search short.
                        investigationUntil = Time.time + investigationTravelTimeout;
                        transform.Rotate(0f, lookAroundSpeed * Time.deltaTime, 0f);
                        noiseLookRemaining -= Time.deltaTime;
                        if (noiseLookRemaining <= 0f)
                            SetState(GuardState.Return);
                    }
                    break;
                }
                patrol.Stop();
                if (sees) patrol.FaceToward(vision.lastSeenPosition);
                else if (vision.CanHearPlayer) patrol.FaceToward(vision.LastHeardPosition);
                else if (Time.time - lastLocalEvidence > 1.25f) SetState(GuardState.Patrol);
                break;

            case GuardState.Chase:
                TryTouchPlayer();
                if (!enabled) break;
                patrol.MoveToward(vision.lastSeenPosition, chaseSpeed);
                if (sees) lostSightTimer = 0f;
                else lostSightTimer += Time.deltaTime;
                if (lostSightTimer >= loseSightTime) SetState(GuardState.Search);
                break;

            case GuardState.Search:
                if (patrol.MoveToward(vision.lastSeenPosition, searchSpeed))
                    transform.Rotate(0f, lookAroundSpeed * Time.deltaTime, 0f);
                searchTimer += Time.deltaTime;
                if (sees && s >= chaseThreshold) SetState(GuardState.Chase);
                else if (searchTimer >= searchDuration) SetState(GuardState.Return);
                break;

            case GuardState.Return:
                if (sees && s >= chaseThreshold)
                {
                    SetState(GuardState.Chase);
                }
                else if (patrol.MoveToward(patrol.FirstWaypointPosition, returnSpeed))
                {
                    patrol.ResumeFromFirstWaypoint();
                    SetState(GuardState.Patrol);
                }
                break;
        }
    }

    private void TryTouchPlayer()
    {
        if (!vision.canSeePlayer || vision.seenPlayer == null) return;
        if (Time.time - lastTouchTime < touchCooldown) return;

        Vector3 a = transform.position;
        Vector3 b = vision.seenPlayer.position;
        a.y = 0f; b.y = 0f;
        if (Vector3.Distance(a, b) > catchDistance) return;

        if (GameManager.RequestCapture(this))
            return;

        lastTouchTime = Time.time;

        if (vision.seenPlayer != cachedPlayerT)
        {
            cachedPlayerT = vision.seenPlayer;
            cachedHealth = cachedPlayerT.GetComponentInParent<PlayerHealth>();
        }
        if (cachedHealth != null) cachedHealth.TakeDamage(touchDamage);
        vision.ReportDetection(touchSuspicion);
    }

    public void HaltForCapture(Transform subject)
    {
        patrol.StopForCapture();
        if (subject != null)
        {
            var direction = subject.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
        }
        enabled = false;
    }

    private void SetState(GuardState next)
    {
        if (next == state) return;
        if (next != GuardState.Suspicious)
        {
            investigatingNoise = false;
            investigationUntil = 0f;
        }
        state = next;
        lostSightTimer = 0f;
        searchTimer = 0f;

        if (logStates) Debug.Log(name + " -> " + state);
        if (next == GuardState.Chase && OnPlayerSpotted != null) OnPlayerSpotted.Invoke();
        if (OnStateChanged != null) OnStateChanged.Invoke(state);
    }
}
