using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlanetCharacterController : MonoBehaviour
{
    public Transform[] planets;
    private Transform planet;
    public Transform playerCamera;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    private float gravity = 9.81f;
    public float groundStickSpeed = 0.5f;
    public float groundSnapDistance = 0.5f;

    [Header("Camera")]
    public float mouseSensitivity = 0.1f;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraPitch;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable()
    {
        verticalVelocity = 0f;
    }

    void Update()
    {
        FindClosestPlanet();

        if (planet == null)
            return;

        AlignToPlanet();
        LookAround();
        Move();
    }

    void AlignToPlanet()
    {
        Vector3 planetUp =
            (transform.position - planet.position).normalized;

        Quaternion targetRotation =
            Quaternion.FromToRotation(
                transform.up,
                planetUp
            ) * transform.rotation;

        transform.rotation = targetRotation;
    }

    void Move()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            input.y += 1;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            input.y -= 1;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            input.x += 1;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            input.x -= 1;
        }

        input = input.normalized;

        Vector3 planetUp =
            (transform.position - planet.position).normalized;

        Vector3 moveDirection =
            transform.forward * input.y +
            transform.right * input.x;

        float halfHeight = controller.height / 2f;

        RaycastHit hit;

        bool grounded = Physics.Raycast(
            transform.position,
            -planetUp,
            out hit,
            halfHeight + 0.2f
        );

        bool jumping = false;

        if (grounded && verticalVelocity <= 0f)
        {
            moveDirection = Vector3.ProjectOnPlane(
                moveDirection,
                hit.normal
            ).normalized;

            verticalVelocity = -groundStickSpeed;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity = Mathf.Sqrt(
                    jumpHeight * 2f * gravity
                );

                jumping = true;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 velocity =
            moveDirection * moveSpeed +
            planetUp * verticalVelocity;

        CollisionFlags collisions =
            controller.Move(velocity * Time.deltaTime);

        if ((collisions & CollisionFlags.Above) != 0
            && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }

        // Stay attached to descending terrain.
        if (grounded && !jumping && verticalVelocity <= 0f)
        {
            SnapToGround();
        }
    }

    void SnapToGround()
    {
        Vector3 planetUp =
            (transform.position - planet.position).normalized;

        float halfHeight = controller.height / 2f;

        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            -planetUp,
            out hit,
            halfHeight + groundSnapDistance))
        {
            float distance = hit.distance - halfHeight;

            float slopeAngle = Vector3.Angle(
                planetUp,
                hit.normal
            );

            if (distance > controller.skinWidth
                && slopeAngle <= controller.slopeLimit)
            {
                controller.Move(
                    -planetUp * (distance - controller.skinWidth)
                );

                verticalVelocity = 0f;
            }
        }
    }

    void LookAround()
    {
        Vector2 mouseDelta =
            Mouse.current.delta.ReadValue();

        transform.Rotate(
            0f,
            mouseDelta.x * mouseSensitivity,
            0f,
            Space.Self
        );

        cameraPitch -= mouseDelta.y * mouseSensitivity;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -90f,
            90f
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void FindClosestPlanet()
    {
        float closestDistance = float.MaxValue;

        planet = null;
        gravity = 9.81f;

        foreach (Transform currentPlanet in planets)
        {
            if (currentPlanet == null)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                currentPlanet.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                planet = currentPlanet;
            }
        }

        if (planet != null)
        {
            PlanetGravity planetGravity =
                planet.GetComponent<PlanetGravity>();

            if (planetGravity != null)
            {
                gravity = planetGravity.gravity;
            }
        }
    }
}