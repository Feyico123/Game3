using UnityEngine;
using UnityEngine.InputSystem; // Required to read the Mouse directly

public class RotatableCameraFollow : MonoBehaviour
{
    #region Variables: Target Settings
    [Header("Follow Target")]
    [SerializeField] 
    [Tooltip("Drag your Player object here from the Hierarchy.")]
    private Transform playerTransform;
    #endregion

    #region Variables: Offset Settings
    [Header("Position Offsets")]
    [SerializeField] 
    [Tooltip("Distance behind the player.")]
    private float distance = 10.0f;

    [SerializeField] 
    [Tooltip("Height above the player.")]
    private float height = 5.0f;

    [Header("Tilt Setting")]
    [SerializeField] 
    [Range(0, 90)]
    [Tooltip("The angle the camera tilts down to look at the player.")]
    private float tiltAngle = 20.0f;
    #endregion

    #region Variables: Rotation & Smoothing Settings
    [Header("Mouse Control")]
    [SerializeField] 
    [Tooltip("How fast the camera rotates when you drag the mouse.")]
    private float rotationSpeed = 2.0f;

    [Header("Movement Speed")]
    [SerializeField] 
    [Tooltip("How smoothly the camera catches up to the player.")]
    private float smoothSpeed = 10.0f;
    #endregion

    #region Private Logic Variables
    private Vector3 currentVelocity = Vector3.zero; 
    private float currentOrbitAngle = 0f; // Keeps track of our left/right rotation
    #endregion

    #region Unity Methods
    private void LateUpdate()
    {
        // 1. Safety check
        if (playerTransform == null) return;

        // 2. Check for mouse input to rotate
        HandleMouseInput();

        // 3. Move and rotate the camera
        ApplyCameraPositionAndRotation();
    }
    #endregion

    #region Camera Logic
    private void HandleMouseInput()
    {
        // Safety check: Make sure a mouse is actually plugged in/detected
        if (Mouse.current == null) return;

        // Check if the Right Mouse Button is currently being held down
        if (Mouse.current.rightButton.isPressed)
        {
            // Read how much the mouse has moved left or right (the X delta)
            float mouseX = Mouse.current.delta.x.ReadValue();

            // Add that movement to our orbit angle
            currentOrbitAngle += mouseX * rotationSpeed;
        }
    }

    private void ApplyCameraPositionAndRotation()
    {
        // 1. Calculate the rotation we want (Tilt for Up/Down, Orbit for Left/Right)
        Quaternion rotation = Quaternion.Euler(tiltAngle, currentOrbitAngle, 0);

        // 2. Calculate the offset position based on that rotation
        // We multiply the rotation by our back/up distances to keep the camera in the right spot
        Vector3 offset = rotation * new Vector3(0, height, -distance);
        Vector3 targetPosition = playerTransform.position + offset;

        // 3. Smoothly move to the target position
        transform.position = Vector3.SmoothDamp(
            transform.position, 
            targetPosition, 
            ref currentVelocity, 
            1f / smoothSpeed
        );

        // 4. Snap the rotation so it always looks directly at the center of the player
        transform.rotation = rotation;
    }
    #endregion

    // ========================================================================================
    // DETAILED IMPLEMENTATION INSTRUCTIONS:
    // ========================================================================================
    // 1. CLEANUP: On your Main Camera, click the three dots on the old 'SimpleCameraFollow' 
    //    script and select "Remove Component". You only want ONE script moving the camera.
    // 2. ATTACH: Drag this new 'RotatableCameraFollow' script onto your Main Camera.
    // 3. LINK: Drag your Player object into the "Player Transform" slot.
    // 4. SETTINGS: Set Distance to 10, Height to 5, and Tilt Angle to 20.
    // 5. TEST: Hit Play. Hold the Right Mouse Button and drag left/right to orbit the player!
    // ========================================================================================
}