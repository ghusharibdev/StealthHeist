using UnityEngine;
using UnityEngine.Playables;

// Reveal-only actor: gameplay Eve continues to use her CharacterController.
[RequireComponent(typeof(Animator))]
public sealed class MissionRevealRootMotion : MonoBehaviour
{
    [SerializeField] private PlayableDirector reveal;
    [SerializeField, Min(0f)] private float stepStart = 0.2f;
    [SerializeField, Min(0.01f)] private float stepDuration = 0.6f;
    [SerializeField, Min(0.01f)] private float maximumTravel = 0.6f;
    private Animator animator;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool revealing;
    private float travelled;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void OnEnable()
    {
        if (reveal == null)
            return;
        reveal.played += BeginReveal;
        reveal.stopped += EndReveal;
    }

    private void OnDisable()
    {
        revealing = false;
        if (reveal == null)
            return;
        reveal.played -= BeginReveal;
        reveal.stopped -= EndReveal;
    }

    private void BeginReveal(PlayableDirector director)
    {
        transform.SetPositionAndRotation(startPosition, startRotation);
        travelled = 0f;
        revealing = true;
    }

    private void EndReveal(PlayableDirector director) => revealing = false;

    private void OnAnimatorMove()
    {
        if (!revealing || reveal == null || reveal.state != PlayState.Playing)
            return;
        // Timeline can still evaluate root deltas during blends and held poses.
        // Only the authored step may move this actor across the display floor.
        if (reveal.time < stepStart || reveal.time > stepStart + stepDuration || travelled >= maximumTravel)
            return;

        Vector3 movement = animator.deltaPosition;
        movement.y = 0f;
        movement = Vector3.ClampMagnitude(movement, maximumTravel - travelled);
        travelled += movement.magnitude;
        transform.position += movement;
        float yaw = (transform.rotation * animator.deltaRotation).eulerAngles.y;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
