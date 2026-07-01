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
    [NonSerialized] public Rigidbody headRigidBody;
    public GameObject cameraObject;
    [NonSerialized] public ConstantForce playerConstantForce;

    [Header("Movement")]
    [Space]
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


    [Space]
    [Header("Input Stuff")]
    public PlayerBaseState _currentState;
    public Vector3 inputDirection;
    public Boolean isMoving;
    public Boolean isJumping;
    public Boolean isSliding;
    public Boolean isAiming;
    public Boolean isThrowing;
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

        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        inputDirection = new Vector3(moveVector.x, 0, moveVector.y);

        // So that the head follows the body for the most part
        float offset = 0.8f;
        headPosition = new Vector3(transform.position.x, transform.position.y + offset, transform.position.z);
        headRigidBody.position = headPosition;

        Debug.LogError(headRigidBody.position);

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

    // Collision events remain here because they are global
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}