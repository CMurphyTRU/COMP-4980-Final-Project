
using UnityEngine;
using UnityEngine.InputSystem;

public class FreeFlyCamera : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;
    public float minSpeed = 0.1f;
    public float maxSpeed = 1000000f;
    public float sprintMultiplier = 5f;
    public float speedAdjustment = 1.25f;

    [Header("Camera Rotation")]
    public float mouseSensitivity = 0.1f;

    private float yaw;
    private float pitch;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;

        yaw = angles.y;
        pitch = Mathf.DeltaAngle(0f, angles.x);

        LockCursor();
    }

    private void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        HandleCursor();

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        HandleRotation();
        HandleSpeed();
        HandleMovement();
    }

    private void HandleRotation()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -89f, 89f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void HandleMovement()
    {
        Keyboard keyboard = Keyboard.current;

        Vector3 direction = Vector3.zero;

        if (keyboard.wKey.isPressed)
            direction += transform.forward;

        if (keyboard.sKey.isPressed)
            direction -= transform.forward;

        if (keyboard.dKey.isPressed)
            direction += transform.right;

        if (keyboard.aKey.isPressed)
            direction -= transform.right;

        if (keyboard.eKey.isPressed)
            direction += transform.up;

        if (keyboard.qKey.isPressed)
            direction -= transform.up;

        float currentSpeed = moveSpeed;

        if (keyboard.leftShiftKey.isPressed)
            currentSpeed *= sprintMultiplier;

        transform.position +=
            direction.normalized * currentSpeed * Time.deltaTime;
    }

    private void HandleSpeed()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0f)
            moveSpeed *= speedAdjustment;

        if (scroll < 0f)
            moveSpeed /= speedAdjustment;

        moveSpeed = Mathf.Clamp(moveSpeed, minSpeed, maxSpeed);
    }

    private void HandleCursor()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            LockCursor();
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
