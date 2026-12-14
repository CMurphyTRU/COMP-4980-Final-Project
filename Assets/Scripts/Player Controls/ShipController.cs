using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    [Header("Flight")]
    public float maxSpeed = 150f;
    public float boostSpeed = 500f;
    public float acceleration = 40f;
    public float deceleration = 120f;

    [Header("Steering")]
    public float mouseSensitivity = 0.1f;
    public float rollSpeed = 90f;
    public float steeringSmoothness = 5f;
    

    [Header("Strafing")]
    public float strafeSpeed = 30f;
    public float strafeAcceleration = 20f;
    public float strafeDeceleration = 15f;

   [Header("Engine Effects")]
    public ParticleSystem[] engineParticles;

    public float minEmission = 30f;
    public float maxEmission = 200f;
    public float boostEmission = 400f;

    public float minExhaustSpeed = 5f;
    public float maxExhaustSpeed = 30f;
    public float boostExhaustSpeed = 60f;


    private float currentStrafeSpeed = 15f;

    private float currentSpeed = 0f;
    private float targetSpeed = 0f;

    private Vector2 steeringInput;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleThrottle();
        HandleSteering();
        MoveShip();
        UpdateEngineEffects();
    }

    // forward ship speed and boosting
    void HandleThrottle()
    {   
        // when W key is pressed, gradually increase acceleration up to a maximum
        if (Keyboard.current.wKey.isPressed)
        {
            targetSpeed += acceleration * Time.deltaTime;
        }

        //opposite for the S key
        if (Keyboard.current.sKey.isPressed)
        {
            targetSpeed -= deceleration * Time.deltaTime;
        }
        

        // keep the ship from having negative speed or exceeding the maximum speed
        targetSpeed = Mathf.Clamp(targetSpeed, 0f, maxSpeed);

        float desiredSpeed = targetSpeed;

        // override max speed when shift is held (boost)
        if (Keyboard.current.leftShiftKey.isPressed)
        {
            desiredSpeed = boostSpeed;
        }

        float rate = acceleration;

        if (currentSpeed > desiredSpeed)
        {
            rate = deceleration;
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, rate * Time.deltaTime);
    }

    // ship rotation 
    void HandleSteering()
    {
        Vector2 mouseInput = Mouse.current.delta.ReadValue();

        steeringInput = Vector2.Lerp(steeringInput, mouseInput, steeringSmoothness * Time.deltaTime
        );

        float pitch = -steeringInput.y * mouseSensitivity;
        float yaw = steeringInput.x * mouseSensitivity;
        float roll = 0f;

        // Q and E to roll ship
        if (Keyboard.current.qKey.isPressed)
        {
            roll += rollSpeed * Time.deltaTime;
        }

        if (Keyboard.current.eKey.isPressed)
        {
            roll -= rollSpeed * Time.deltaTime;
        }

        transform.Rotate(pitch, yaw, roll, Space.Self);
    }

    void MoveShip()
    {
        float targetStrafeSpeed = 0f;

        // A and D to move ship left and right
        if (Keyboard.current.aKey.isPressed)
        {
            targetStrafeSpeed -= strafeSpeed;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            targetStrafeSpeed += strafeSpeed;
        }

        float rate = strafeAcceleration;

        if (targetStrafeSpeed == 0f)
        {
            rate = strafeDeceleration;
        }

        currentStrafeSpeed = Mathf.MoveTowards(currentStrafeSpeed, targetStrafeSpeed, rate * Time.deltaTime);

        Vector3 movement = transform.forward * currentSpeed + transform.right * currentStrafeSpeed;

        transform.position += movement * Time.deltaTime;
    }

    // increase or decrease size of engine particle effect based on speed
    void UpdateEngineEffects()
    {
        float throttle = Mathf.Clamp01(currentSpeed / maxSpeed);

        bool boosting = Keyboard.current.leftShiftKey.isPressed;

        foreach (ParticleSystem engine in engineParticles)
        {
            if (engine == null)
                continue;

            var emission = engine.emission;
            var main = engine.main;

            if (currentSpeed > 0.1f)
            {
                if (!engine.isPlaying)
                {
                    engine.Play();
                }

                if (boosting)
                {
                    emission.rateOverTime = boostEmission;
                    main.startSpeed = boostExhaustSpeed;
                }
                else
                {
                    emission.rateOverTime = Mathf.Lerp(
                        minEmission, maxEmission, throttle
                    );

                    main.startSpeed = Mathf.Lerp(
                        minExhaustSpeed, maxExhaustSpeed, throttle
                    );
                }
            }
            else
            {
                engine.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }
    }
}