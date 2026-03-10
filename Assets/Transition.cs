using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    #region Variables: Component References
    [Header("Component References")]
    [SerializeField] 
    [Tooltip("Drag the Animator component (usually on your 3D model) into this slot.")]
    private Animator animator;

    [SerializeField] 
    [Tooltip("Drag the Player object with the Character Controller into this slot.")]
    private CharacterController characterController;
    #endregion

    #region Variables: Animator Parameters
    [Header("Animator Setup")]
    [SerializeField] 
    [Tooltip("The EXACT spelling of the Boolean parameter you created in the Animator window.")]
    private string isWalkingParameter = "IsWalking";
    #endregion

    #region Unity Methods
    private void Awake()
    {
        // Safety net: If you forget to assign the components, try to find them on this object
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (characterController == null) characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Run our animation logic every single frame
        UpdateAnimationState();
    }
    #endregion

    #region Animation Logic
    private void UpdateAnimationState()
    {
        // 1. Safety check: If we don't have an Animator or Controller, stop to avoid errors
        if (animator == null || characterController == null) return;

        // 2. Find out how fast we are moving horizontally (ignoring falling/jumping on the Y axis)
        Vector3 horizontalVelocity = new Vector3(characterController.velocity.x, 0, characterController.velocity.z);
        float currentSpeed = horizontalVelocity.magnitude;

        // 3. If our speed is greater than a tiny number (0.1), we are considered moving!
        bool isMoving = currentSpeed > 0.1f;

        // 4. Tell the Animator to check or uncheck the "IsWalking" box based on if we are moving
        animator.SetBool(isWalkingParameter, isMoving);
    }
    #endregion

    // ========================================================================================
    // DETAILED IMPLEMENTATION INSTRUCTIONS:
    // ========================================================================================
    // 1. THE SCRIPT: 
    //    - Drag this 'PlayerAnimation' script onto your Player object.
    // 2. THE ANIMATOR CONTROLLER:
    //    - Right-click in your Project folder > Create > Animator Controller. Name it "PlayerAnim".
    //    - Select your 3D model in the Hierarchy, and drag "PlayerAnim" into its Animator component.
    // 3. THE ANIMATOR WINDOW:
    //    - Go to Window > Animation > Animator to open the node graph.
    //    - Drag your "Idle" animation and "Walk" animation into this window.
    //    - Right-click "Idle" > Make Transition, and click on "Walk".
    //    - Right-click "Walk" > Make Transition, and click back to "Idle".
    // 4. THE PARAMETER (CRITICAL):
    //    - In the top-left of the Animator window, click the "Parameters" tab.
    //    - Click the '+' button and select "Bool". Name it exactly: IsWalking
    // 5. THE TRANSITION RULES:
    //    - Click the arrow going from Idle to Walk. 
    //    - In the Inspector, click the '+' under "Conditions". Set it to: IsWalking -> true.
    //    - Click the arrow going from Walk to Idle.
    //    - In the Inspector, click the '+' under "Conditions". Set it to: IsWalking -> false.
    // ========================================================================================
}