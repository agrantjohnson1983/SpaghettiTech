
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class sTruckController : MonoBehaviour
{
    [Header("Driving")]
    public float acceleration = 10f;
    public float maxSpeed = 12f;
    public float reverseSpeed = 5f;

    [Header("Steering")]
    public float steering = 80f;

    [Header("Truck Direction")]
    [Tooltip("Transform that points toward the FRONT of the truck.")]
    [SerializeField] private Transform forwardDirection;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody rb;

    private InputAction moveInputAction;

    private Vector2 moveInput;

    private void Awake() 
    {   rb = GetComponent<Rigidbody>();
        
        if (moveAction == null) 
        { 
            Debug.LogError("Move Action Reference has not been assigned!", this); 
            return; 
        } 
        moveInputAction = moveAction.action; 
    }
    
    private void OnEnable() { moveInputAction?.Enable(); }
    
    private void OnDisable() { moveInputAction?.Disable(); }
    
    private void Update() { if (moveInputAction == null) return; moveInput = moveInputAction.ReadValue<Vector2>(); }

    private void FixedUpdate()
    {
        Drive();
        Steer();
        LimitSpeed();
        DrawDebugDirections();
    }

    private void Drive()
    {
        float throttle = moveInput.y;

        if (Mathf.Abs(throttle) < 0.01f)
            return;

        // Use the explicitly assigned forward direction.
        Vector3 driveDirection =
            forwardDirection.forward;

        Vector3 force =
            driveDirection *
            throttle *
            acceleration;

        rb.AddForce(force, ForceMode.Acceleration);
    }

    private void Steer()
    {
        float steeringInput = moveInput.x;

        if (Mathf.Abs(steeringInput) < 0.01f)
            return;

        float speed = rb.velocity.magnitude;

        if (speed < 0.1f)
            return;

        float turnAmount =
            steeringInput *
            steering *
            Time.fixedDeltaTime;

        // Reverse steering direction while backing up.
        if (moveInput.y < 0f)
            turnAmount *= -1f;

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(0f, turnAmount, 0f)
        );
    }

    private void LimitSpeed()
    {
        Vector3 horizontalVelocity = rb.velocity;
        horizontalVelocity.y = 0f;

        float currentMaxSpeed =
            moveInput.y < 0f
                ? reverseSpeed
                : maxSpeed;

        if (horizontalVelocity.magnitude > currentMaxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized *
                currentMaxSpeed;

            rb.velocity = new Vector3(
                horizontalVelocity.x,
                rb.velocity.y,
                horizontalVelocity.z
            );
        }
    }

    private void DrawDebugDirections()
    {
        Vector3 origin =
            forwardDirection.position;

        // Truck's FORWARD direction
        Debug.DrawRay(
            origin,
            forwardDirection.forward * 3f,
            Color.green
        );

        // Truck's RIGHT direction
        Debug.DrawRay(
            origin,
            forwardDirection.right * 2f,
            Color.blue
        );

        // Truck's UP direction
        Debug.DrawRay(
            origin,
            forwardDirection.up * 2f,
            Color.yellow
        );

        // Actual velocity
        Vector3 horizontalVelocity = rb.velocity;
        horizontalVelocity.y = 0f;

        Debug.DrawRay(
            transform.position,
            horizontalVelocity,
            Color.red
        );
    }
}

