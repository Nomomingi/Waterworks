using System;
using System.Runtime.CompilerServices;
using Unity.Cinemachine;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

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
    public CinemachineCamera cinemachineCamera; // For targetting in the throwstate
    public Transform bone; // For the head

    [Header("Movement")]
    [Space]
    public Boolean bigWater = false;
    public Vector3 moveDirection;
    public float movementSpeed = 10f;
    public float slideSpeed = 15f;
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
    public float jumpCount = 1;

    public float massiveJumpTimer = 0;
    public float maxMassiveJumpTime = 0.5f;
    public float massiveJumpForce = 120f;
    public float cayoteTimer = 0;
    public float maxCayoteTime = 0.5f;


    [Space]
    [Header("Gravity")]
    public Vector3 playerGravity = new Vector3(0, -1, 0);
    public float ordinaryGravity = 10f;
    public float jumpAscentGravity = 30f;
    public float jumpDescentGravity = 60f;
    public float jumpDescentLerp = 10f;

    [Space]
    [Header("New head variables")]
    public Boolean newHeadDebug = true;
    public GameObject newHead;
    public LineRenderer lineRenderer;
    public int maxPhysicsFramesIterations = 100;
    public float tileMultiplier = 2f;
    public HeadDetector headDetector; 
    public Rigidbody newHeadRigidBody;
    public Collider newHeadCollider;
    public ConstantForce newHeadConstantForce;
    public float disableTimer = 0;
    public float maxDisabledTime = 0.5f;
    public PhysicsMaterial headPhysicsMaterial;
    public PhysicsMaterial bodyPhysicsMaterial;
    public GameObject cameraPivot;
    public CinemachineController cinemachineControllerScript;
    public int hitCount = 3; // The number of hits before the head breaks. 

    [Space]
    [Header("Slow down time")]
    public float ordinaryScale = 1;
    public float slowScale = 0.2f;
    public float scaleLerp = 10;
    public float fixedDeltaTime = 0.2f;
    public float mouseScrollMultiplier = 3.0f;
    public float origMouseSpeedX, origMouseSpeedY;

    [Space]
    [Header("Death State")]
    public float deathTimer = 0;
    public float maxDeathTime = 1f;
    public Boolean hasActuallyDied = false;
    public Boolean isInvincible = false;


    [Space]
    [Header("Input Stuff")]
    public PlayerBaseState _currentState;
    public Vector3 inputDirection;
    public Boolean isMoving;
    public Boolean isJumping;
    public Boolean isPotentialJumping;
    public Boolean isSliding = false;
    public Boolean isAiming = false;
    public Boolean isThrowing = false;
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

    [Space]
    [Header("Raycast stuff")] 
    public LayerMask groundLayer;
    public float rayLength = 0.3f;

    [Space]
    [Header("Sounds")]
    public AudioSource audioSource;

    [Space]
    [Header("One Shots")]
    public AudioClip jumpSound;
    public AudioClip landedSound;
    public AudioClip skullLeavingSound;
    public AudioClip skullSuccessfulLandSound;
    public AudioClip skullHitSound;

    [Space]
    [Header("Continuous")]
    public AudioClip skullFlyingSound;
    public AudioClip movingSound;
    public AudioClip descentSound;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        headRigidBody = head.GetComponent<Rigidbody>();
        playerConstantForce = GetComponent<ConstantForce>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        lineRenderer = GetComponent<LineRenderer>();
        
        cinemachineControllerScript = cameraObject.GetComponent<CinemachineController>();
        cinemachineCamera = cameraObject.GetComponent<CinemachineCamera>();
        rigidBody.useGravity = false; // Gravity to be handled in states, not here.
        origMouseSpeedX = cinemachineControllerScript.cameraSpeedX;
        origMouseSpeedY = cinemachineControllerScript.cameraSpeedY;

        // Input actions
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        slidingAction = InputSystem.actions.FindAction("Sprint");
        aimAction = InputSystem.actions.FindAction("RightClick");
        throwAction = InputSystem.actions.FindAction("Attack");

        EnableActions();
    }

    private void Start()
    {
        // Start in the Idle state
        TransitionTo(new IdleState(this));
        lineRenderer.enabled = false;
    }

    void OnEnable()
    {
        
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
        if (PlayerAbilities.isJumpFound) { isJumping = jumpAction.WasPressedThisFrame(); } 
        isPotentialJumping = slidingAction.WasPressedThisFrame();
        if (PlayerAbilities.isThrowFound) {
            isAiming = aimAction.IsPressed();
            isThrowing = throwAction.WasPressedThisFrame();
        }
        
        CheckGroundCollider();

        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        inputDirection = new Vector3(moveVector.x, 0, moveVector.y);

        if (bigWater) // This would ideally move somewhere else
        {
            rigidBody.AddForce(transform.up , ForceMode.Force );
        }
        
        

        // Delegate the rest to the current state
        _currentState?.Update();
    }

    public Vector3 launchDirection = Vector3.up;
    public float launchForce = 12f;
    public float maxLaunchSpeed = 10f;
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Big Water")) {
            Vector3 dir = transform.TransformDirection(launchDirection.normalized);
            float speedInDir = Vector3.Dot(rigidBody.linearVelocity, dir);

            if (speedInDir < maxLaunchSpeed)
            {
                rigidBody.AddForce(dir * launchForce, ForceMode.Acceleration);
            }
        }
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

    /*public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            
        } else if (collision.gameObject.CompareTag("Water"))
        {
            isInWater = true;
            jumpCount = 1;
            
        }
        
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;

        } 
        if (collision.gameObject.CompareTag("Water") )
        {
            isInWater = false;
        }
    } */

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            isInWater = true;
            jumpCount = 1;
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

    // Disables all the input actions.
    public void DisableActions ()
    {
        moveAction.Disable(); 
        jumpAction.Disable(); 
        slidingAction.Disable(); 
        aimAction.Disable(); 
        throwAction.Disable(); 
    }

    // Enables all the input Actions.
    public void EnableActions ()
    {
        moveAction.Enable(); 
        jumpAction.Enable(); 
        slidingAction.Enable(); 
        aimAction.Enable(); 
        throwAction.Enable(); 
    }

    void CheckGroundCollider()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        RaycastHit hit;

        if (Physics.Raycast(origin, Vector3.down, out hit, rayLength))
        {
            if (hit.collider.gameObject.CompareTag("Water"))
            {
                isInWater = true;
                isGrounded = false;
                jumpCount = 1;
            }
            else if (hit.collider.gameObject.CompareTag("Ground"))
            {
                isGrounded = true;
                isInWater = false;
            } 
        }
            else // Midair
        {
            isGrounded = false;
            isInWater = false;
        }

        Debug.DrawRay(origin, Vector3.down * rayLength, Color.red);
    }

    // Plays the audio clip of a specific state that a player is in. Preferable for this to be assigned in the Update
        // or Enter methods for a state. 
        public void PlayAudioClip(AudioClip clip, float minPitch, float maxPitch, float volume)
        {
            audioSource.loop = true;
            audioSource.clip = clip;
            audioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
            audioSource.volume = volume;
            audioSource.Play();
        }

        public void StopAudioClip()
        {
            audioSource.loop = false;
            audioSource.Stop();
        }
        public void PlayOneShot(AudioClip clip, float minPitch, float maxPitch, float volume)
        {
            audioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
            audioSource.volume = volume;
            audioSource.PlayOneShot(clip);
        }


    /* void OnDrawGizmosSelected()
    {
        // To see the raycast in the engine
        Gizmos.color = Color.red;

        if (newHead) {
            Debug.Log("Poop");
            Vector3 origin = newHead.transform.position;
            Vector3 direction = newHead.transform.forward;
            Vector3 endPos = origin + direction * maxDistance;

            // Start and end spheres of the sweep
            Gizmos.DrawWireSphere(origin, sphereRadius);
            Gizmos.DrawWireSphere(endPos, sphereRadius);

            // Connect them so you can see the cylinder "tunnel"
            Vector3 right = newHead.transform.right * sphereRadius;
            Vector3 up = newHead.transform.up * sphereRadius;

            Gizmos.DrawLine(origin + right, endPos + right);
            Gizmos.DrawLine(origin - right, endPos - right);
            Gizmos.DrawLine(origin + up, endPos + up);
            Gizmos.DrawLine(origin - up, endPos - up);
        }
    } */
    

}