using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CameraHeading : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 4f;

    private void Awake()
    {
        if (player != null) transform.position = player.position;
    }

    private void LateUpdate()
    {
        if (player != null)
            transform.position = player.position;

        float yaw = MobileInput.ConsumeLook();
        if (Time.timeScale == 0f)
            return;

        if (!MobileInput.UseTouch && Input.GetMouseButton(1))
            yaw += Input.GetAxisRaw("Mouse X") * mouseSensitivity;

        transform.Rotate(Vector3.up, yaw, Space.World);
    }
}
