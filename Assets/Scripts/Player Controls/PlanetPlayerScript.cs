using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlanetCharacterController : MonoBehaviour
{
    // stores each planet in the space
    public Transform[] planets;
    private Transform planet;
    public Transform playerCamera;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    private float gravity = 9.81f;

    // determines how close the player has to be to terrain before it "sticks" them to it (fix for a slope issue)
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
        // this is to prevent issues with leaving the ship
        verticalVelocity = 0f;
    }

    // finds the closest planet (if applicable) and aligns the player to it
    void Update()
    {
        FindClosestPlanet();

        if (planet == null)
        {
            return;
        }
            

        AlignToPlanet();
        LookAround();
        Move();
    }

    // rotate the player so their "feet" always point towards the center of the planet
    void AlignToPlanet()
    {
        Vector3 planetUp = (transform.position - planet.position).normalized;

        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, planetUp) * transform.rotation;

        transform.rotation = targetRotation;
    }

    // basic player movement and jumping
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

        Vector3 planetUp = (transform.position - planet.position).normalized;

        Vector3 moveDirection = transform.forward * input.y + transform.right * input.x;

        float halfHeight = controller.height / 2f;

        RaycastHit hit;

        // raycast to determine if the player is actively touching the ground
        bool grounded = Physics.Raycast(transform.position, -planetUp, out hit, halfHeight + 0.2f);

        bool jumping = false;

        // if player is touching the ground, allow them to jump
        if (grounded && verticalVelocity <= 0f)
        {
            // adjust the player movement to follow slopes
            moveDirection = Vector3.ProjectOnPlane(moveDirection, hit.normal).normalized;

            verticalVelocity = -groundStickSpeed;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);

                jumping = true;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 velocity = moveDirection * moveSpeed + planetUp * verticalVelocity;

        CollisionFlags collisions = controller.Move(velocity * Time.deltaTime);

        if ((collisions & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }

        // "attaches" the player to downwards slopes
        if (grounded && !jumping && verticalVelocity <= 0f)
        {
            SnapToGround();
        }
    }

    // keep player attached to ground when moving on slopes
    void SnapToGround()
    {
        Vector3 planetUp = (transform.position - planet.position).normalized;

        float halfHeight = controller.height / 2f;

        RaycastHit hit;

        // check for terrain within snapping distance
        if (Physics.Raycast(transform.position, -planetUp, out hit, halfHeight + groundSnapDistance))
        {
            //distance between players feet and terrain
            float distance = hit.distance - halfHeight;

            float slopeAngle = Vector3.Angle(planetUp, hit.normal);

            // only snap if there is a gap between the player and the ground
            if (distance > controller.skinWidth && slopeAngle <= controller.slopeLimit)
            {
                controller.Move(
                    -planetUp * (distance - controller.skinWidth)
                );

                verticalVelocity = 0f;
            }
        }
    }

    // basic mouse camera movement
    void LookAround()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        transform.Rotate(0f, mouseDelta.x * mouseSensitivity, 0f, Space.Self);

        cameraPitch -= mouseDelta.y * mouseSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }
    
    // finds the nearest planet and updates the gravity that affects the player (prevents all three planets from constantly pulling the player)
    void FindClosestPlanet()
    {
        float closestDistance = float.MaxValue;

        planet = null;
        gravity = 9.81f;

        foreach (Transform currentPlanet in planets)
        {
            if (currentPlanet == null)
            {
                continue;
            }
                

            float distance = Vector3.Distance(transform.position, currentPlanet.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                planet = currentPlanet;
            }
        }

        if (planet != null)
        {
            PlanetGravity planetGravity = planet.GetComponent<PlanetGravity>();

            if (planetGravity != null)
            {
                gravity = planetGravity.gravity;
            }
        }
    }
}