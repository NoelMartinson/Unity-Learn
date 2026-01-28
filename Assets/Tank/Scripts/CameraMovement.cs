using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = Vector3.zero;

    [Header("Input Actions (New Input System)")]
    [Tooltip("Button action bound to <Mouse>/rightButton")]
    [SerializeField] InputActionReference rightClick;

    [Tooltip("Value (Vector2) action bound to <Mouse>/delta")]
    [SerializeField] InputActionReference lookDelta;

    [Header("Sensitivity")]
    [SerializeField] float sensitivityX = 0.15f; 
    [SerializeField] float sensitivityY = 0.10f;
    [SerializeField] bool invertY = false;

    [Header("Pitch Clamp")]
    [SerializeField] float minPitch = -30f;
    [SerializeField] float maxPitch = 70f;

    float yaw;
    float pitch;

    void OnEnable()
    {
        rightClick?.action.Enable();
        lookDelta?.action.Enable();
    }

    void OnDisable()
    {
        rightClick?.action.Disable();
        lookDelta?.action.Disable();
    }

    void Start()
    {
        var e = transform.eulerAngles;
        yaw = e.y;
        pitch = e.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position + offset;

        bool isHeld = rightClick != null && rightClick.action.IsPressed();
        if (!isHeld)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        Vector2 delta = lookDelta != null ? lookDelta.action.ReadValue<Vector2>() : Vector2.zero;

        float mx = delta.x;
        float my = delta.y * (invertY ? 1f : -1f);

        yaw += mx * sensitivityX;
        pitch = Mathf.Clamp(pitch + my * sensitivityY, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
