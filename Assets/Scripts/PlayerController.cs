using System;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public InputActionAsset inputActions;
    public float movementSpeed = 10;
    public float jumpForce = 10;
    private Boolean isJumpRequested;
    private InputAction moveAction;
    public Vector3 inputDirection; // The direction on WSAD.
    private InputAction jumpAction;
    private ConstantForce playerConstantForce;
    private Boolean isFalling = false;
    public Vector3 normalGravity = new Vector3(0, -9.8f, 0);
    public Vector3 jumpDescentGravity = new Vector3(0, -16.0f, 0);
    public Vector3 playerLinearVelocity;
    public Boolean isAtPeak; // Referring to the peak of the jump
    private float previousVelocityY; // Might remove

    [Space]
    [Header("Camera")]
    public GameObject cameraObject; // For making movement relative to the camera.
    private Vector3 cameraForward;
    private Vector3 cameraRight;
    private Vector3 newCameraForward;
    private Vector3 newCameraRight;
    public float bodyRotationSpeed = 20.0f;
    public float directionSmoothingSpeed = 10.0f;

    [Space]
    [Header("Coyote Time")] 
    private Boolean isGrounded = true;
    private Boolean hasJumped = false;
    public float maxCayoteTime = 0.3f;
    public float cayoteTime = 0f;


    [Space]
    [Header("Rigidbody")]
    private Rigidbody rigidBody;



    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        // Depends on how I implement it the head throwing mechanic.
        inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        playerConstantForce = GetComponent<ConstantForce>();
        rigidBody.useGravity = false; // To apply custom gravity.
    }

    // Update is called once per frame
    void Update()
    {
        playerLinearVelocity = rigidBody.linearVelocity;

        // Input Direction updated every frame
        inputDirection = new Vector3(moveAction.ReadValue<Vector2>().x, 0, moveAction.ReadValue<Vector2>().y); 

        if (!isAtPeak) // If you're not falling, you're on the ground
        {
            playerConstantForce.force = normalGravity;
        } else
        {
            playerConstantForce.force = jumpDescentGravity;
        }
        
        // Cayote Time implementation
        if (!isGrounded ) // You are not colliding with the floor
        {
            // Coyote time goes off
            cayoteTime += Time.deltaTime;
        } else {cayoteTime = 0; }
       
        // Jump Logic
        if (jumpAction.WasPressedThisFrame())
        {
            isJumpRequested = true;
        }

    }

    void Jump()
    {
        // Jumping Logic
        if (cayoteTime <= maxCayoteTime && hasJumped == false)
        {
            Vector3 force = Vector3.up * jumpForce * Time.deltaTime;
            rigidBody.AddForce(force, ForceMode.Impulse);           
            cayoteTime = 0f;
            hasJumped = true;
            isJumpRequested = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isFalling = false;
            hasJumped = false;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        // Jump Logic here
        if (isJumpRequested)
        {
            Jump();
        }

        if (playerLinearVelocity.y <= 0)
        {
            playerConstantForce.force = jumpDescentGravity;
        }

        float currentVelocityY = rigidBody.linearVelocity.y;
        if (previousVelocityY > 0f && currentVelocityY <= 0f && !isAtPeak)
        {
            isAtPeak= true;
        }
        if (currentVelocityY > 0f) 
            {
                isAtPeak = false;
            }
        previousVelocityY = currentVelocityY;


        // Mostly just the movement of the player here
        if (moveAction.IsPressed())
        {
            cameraForward = cameraObject.gameObject.transform.forward;
            cameraRight = cameraObject.gameObject.transform.right;
            
            // Flatten so that camera's y doesn't have an effect on movement speed.
            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            // Smoothing out to make it so that the camera doesn't have such a strong influence on movement
            newCameraForward = Vector3.Slerp(newCameraForward, cameraForward, directionSmoothingSpeed * Time.deltaTime);
            newCameraRight = Vector3.Slerp(newCameraRight, cameraRight, directionSmoothingSpeed * Time.deltaTime);
            
            Vector3 tempPos = (newCameraForward * inputDirection.z) + (newCameraRight * inputDirection.x);
            Vector3 moveDirection = tempPos * movementSpeed * Time.deltaTime;
            rigidBody.MovePosition(rigidBody.position + moveDirection);

            Quaternion rotation = Quaternion.LookRotation(moveDirection);
            rigidBody.rotation = Quaternion.Slerp(transform.rotation, rotation, bodyRotationSpeed *  Time.deltaTime);

        }

    }

}
