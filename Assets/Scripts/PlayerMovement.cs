using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    #region Variables: Components & Camera
    [Header("References")]
    [SerializeField] 
    [Tooltip("Drag your Main Camera here so the player knows which way is forward.")]
    private Transform cameraTransform;

    [SerializeField] 
    [Tooltip("Drag the Animator component (usually on your 3D model) into this slot.")]
    private Animator animator;
    #endregion

    #region Variables: Movement Settings
    [Header("Speeds")]
    [SerializeField] [Tooltip("Movement speed when walking.")] 
    private float walkSpeed = 3.0f;

    [SerializeField] [Tooltip("Movement speed when holding Shift.")] 
    private float sprintSpeed = 10.0f;

    [SerializeField] [Tooltip("How fast the player turns to face movement direction.")] 
    private float rotationSpeed = 10.0f;
    #endregion

    #region Variables: Physics & Grounding
    [Header("Physics")]
    [SerializeField] [Tooltip("Strength of gravity pulling the player down.")] 
    private float gravity = -19.62f;

    [SerializeField] [Tooltip("How high the player can jump.")] 
    private float jumpHeight = 2.0f;

    [SerializeField] [Tooltip("Transform point at the feet to check if player is grounded.")] 
    private Transform groundCheck;

    [SerializeField] [Tooltip("Distance from groundCheck point to look for ground.")] 
    private float groundDistance = 0.4f;

    [SerializeField] [Tooltip("Which layer is considered 'Ground'.")] 
    private LayerMask groundMask;
    #endregion

    #region Variables: Animation Settings
    [Header("Animation State Names")]
    [SerializeField] [Tooltip("Exact name of your Idle animation state in the Animator.")]
    private string idleStateName = "Idle";

    [SerializeField] [Tooltip("Exact name of your Walk animation state in the Animator.")]
    private string walkStateName = "Walk";

    [SerializeField] [Tooltip("Exact name of your Run animation state in the Animator.")]
    private string runStateName = "Run";

    [SerializeField] [Tooltip("How long it takes to smoothly blend between animations.")]
    private float animationBlendDuration = 0.1f;
    #endregion

    #region Private Fields
    private CharacterController controller; 
    private Vector2 moveInput;              
    private Vector3 velocity;               
    private bool isGrounded;                
    private float currentSpeed; 
    private string currentAnimationState; 
    #endregion

    #region Unity Methods
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        currentSpeed = walkSpeed;
    }

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        CheckGroundStatus(); 
        UpdateSpeedBasedOnInput(); // Checks the Shift key hardware directly every single frame!
        ApplyMovement();     
        ApplyGravity();      
    }
    #endregion

    #region Movement & Animation Logic
    private void CheckGroundStatus()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
    }

    private void UpdateSpeedBasedOnInput()
    {
        // DIRECT HARDWARE CHECK: As long as your finger is holding Shift, speed is sprintSpeed.
        // The exact millisecond you let go, it drops back to walkSpeed.
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
        {
            currentSpeed = sprintSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }
    }

    private void ApplyMovement()
    {
        // 1. Calculate Camera-Relative Movement
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;
        
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = (cameraForward * moveInput.y) + (cameraRight * moveInput.x);

        // 2. Check if we are trying to move
        bool isMoving = moveDirection.magnitude > 0.1f;

        if (isMoving)
        {
            // Move and Rotate the player
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // 3. Decide which animation to smoothly fade into based on our current speed
            if (currentSpeed == sprintSpeed)
            {
                ChangeAnimationState(runStateName);
            }
            else
            {
                ChangeAnimationState(walkStateName);
            }
        }
        else
        {
            // If we are NOT pressing WASD, blend back into the Idle animation
            ChangeAnimationState(idleStateName);
        }
    }

    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void ChangeAnimationState(string newState)
    {
        if (animator == null || currentAnimationState == newState) return;

        // The CrossFade command handles the smooth blending automatically!
        animator.CrossFade(newState, animationBlendDuration);
        currentAnimationState = newState;
    }
    #endregion

    #region Input System Callbacks
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
    #endregion
}