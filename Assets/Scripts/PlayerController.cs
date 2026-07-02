using System;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [NonSerialized] public Rigidbody rigidBody;
    public GameObject head;
    public GameObject headPivot;
    [NonSerialized] public Rigidbody headRigidBody;
    public GameObject cameraObject;
    [NonSerialized] public ConstantForce playerConstantForce;
    [NonSerialized] public CapsuleCollider capsuleCollider;
    private AudioSource audioSource;

    [Header("Movement")]
    [Space]
    public Boolean bigWater = false;
    public float movementSpeed = 10f;
    public float jumpForce = 100f;
    public float slideMagnitude = 10f;
    public float bodyRotationSpeed = 20f;
    public float directionSmoothingSpeed = 10f;
    public float slideTimer = 0;
    public float maxSlideTime = 1;
    public float idleSlowAmount = 5;
    public AnimationCurve slidingAnimationCurve;
    private Vector3 headOriginalRotation; // Not that big of a deal, we can modify it a bit more tomorrow.
    public Vector3 headPosition;
    public float throwDistance = 5f;
    public float throwHeight = 4f;
    public Vector3 throwGravity = new Vector3(0, -10, 0);
    public AnimationCurve throwAnimationCurve;
    public float throwTimer = 0f;
    public float maxThrowTime = 1;

    [Space]
    [Header("Gravity")]
    public Vector3 playerGravity = new Vector3(0, -1, 0);
    public float ordinaryGravity = 10f;
    public float jumpAscentGravity = 30f;
    public float jumpDescentGravity = 60f;
    public float jumpDescentLerp = 10f;

    [Header("New head variables")]
    public GameObject newHead;
    public Rigidbody newHeadRigidBody;
    public Collider newHeadCollider;
    public ConstantForce newHeadConstantForce;
    public Boolean isRayCastHitting;
    public float sphereRadius = 3.0f;
    public float maxDistance = 10f;
    public float climableDistance = 2.0f;
    public LayerMask hitLayers;
    public RaycastHit hitInfo;

    [Space]
    [Header("Death State")]
    public float deathTimer = 0;
    public float maxDeathTime = 3;
    public Boolean hasActuallyDied = false;


    [Space]
    [Header("Input Stuff")]
    public PlayerBaseState _currentState;
    public Vector3 inputDirection;
    public Boolean isMoving;
    public Boolean isJumping;
    public Boolean isSliding;
    public Boolean isAiming;
    public Boolean isThrowing;
    public Boolean isInWater = true;
    public Boolean isDead = true;
    public Boolean isGrounded = true;
    public Vector3 cameraForward;
    public Vector3 cameraRight;
    public Vector3 newCameraForward;
    public Vector3 newCameraRight;
    
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction slidingAction;
    private InputAction aimAction;
    private InputAction throwAction;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        headRigidBody = head.GetComponent<Rigidbody>();
        playerConstantForce = GetComponent<ConstantForce>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        audioSource = GetComponent<AudioSource>();
        rigidBody.useGravity = false; // Gravity to be handled in states, not here.

        // Input actions
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        slidingAction = InputSystem.actions.FindAction("Sprint");
        aimAction = InputSystem.actions.FindAction("RightClick");
        throwAction = InputSystem.actions.FindAction("Attack");
    }

    private void Start()
    {
        // Start in the Idle state
        TransitionTo(new IdleState(this));
        
    }

    // Public method to switch states safely
    public void TransitionTo(PlayerBaseState newState)
    {
        _currentState?.Exit();      // Cleanup old state
        _currentState = newState;
        _currentState?.Enter();     // Setup new state
    }

    private void Update()
    {
        // Always read raw input here so all states have fresh data
        isMoving = moveAction.IsPressed();
        isJumping = jumpAction.WasPressedThisFrame();
        isSliding = slidingAction.WasPressedThisFrame();
        isAiming = aimAction.IsPressed();
        isThrowing = throwAction.WasPressedThisFrame();
        isDead = isGrounded && !isInWater;

        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        inputDirection = new Vector3(moveVector.x, 0, moveVector.y);

        if (bigWater)
        {
            rigidBody.AddForce(transform.up , ForceMode.Impulse);

        }
        // So that the head follows the body for the most part
        

        // Delegate the rest to the current state
        _currentState?.Update();
    }

    private void FixedUpdate()
    {
        // All physics must go through the current state
        _currentState?.FixedUpdate();
    }

    // Sets the player's gravity to a specific amount, through the player constant force.
    public void SetGravity(float amount)
    {
        playerConstantForce.force = playerGravity * amount;
    }

    // Get the lienar velocity of the player
    public Vector3 GetLinearVelocity() { return rigidBody.linearVelocity; }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        } 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            isInWater = true;
        } else
        if (other.gameObject.CompareTag("Big Water"))
        {
            bigWater = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            isInWater = false;
        }
        else
        if (other.gameObject.CompareTag("Big Water"))
        {
            bigWater = false;
        }
    } 
    

}