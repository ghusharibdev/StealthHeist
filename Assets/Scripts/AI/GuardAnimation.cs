using UnityEngine;

public class GuardAnimation : MonoBehaviour
{
    public Animator animator;
    public float dampTime = 0.1f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsAlertHash = Animator.StringToHash("IsAlert");

    private GuardPatrol patrol;
    private GuardFSM fsm;
    private bool hasSpeed;
    private bool hasAlert;

    private void Awake()
    {
        patrol = GetComponent<GuardPatrol>();
        fsm = GetComponent<GuardFSM>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.nameHash == SpeedHash) hasSpeed = true;
                if (p.nameHash == IsAlertHash) hasAlert = true;
            }
        }
    }

    private void Update()
    {
        if (animator == null) return;

        if (hasSpeed && patrol != null)
            animator.SetFloat(SpeedHash, patrol.CurrentSpeed, dampTime, Time.deltaTime);

        if (hasAlert && fsm != null)
        {
            bool alert = fsm.state == GuardState.Suspicious
                      || fsm.state == GuardState.Chase
                      || fsm.state == GuardState.Search;
            animator.SetBool(IsAlertHash, alert);
        }
    }
}
