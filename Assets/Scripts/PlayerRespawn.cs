using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    #region Variables: Spawn Settings
    [Header("Spawn Location")]
    [SerializeField] 
    [Tooltip("Drag the object you want to act as the starting location here.")]
    private Transform spawnPoint;
    #endregion

    #region Private Fields
    private CharacterController controller; // Reference to our player's controller
    #endregion

    #region Unity Methods
    private void Awake()
    {
        // Find the CharacterController on the player when the script wakes up
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        // When the game officially starts playing, teleport the player
        SpawnPlayer();
    }
    #endregion

    #region Teleport Logic
    // We make this 'public' so other scripts (like a Kill Zone) can trigger it later!
    public void SpawnPlayer()
    {
        // 1. Safety Check: If we forgot to assign a spawn point, yell at us in the console
        if (spawnPoint == null)
        {
            Debug.LogWarning("HEY! You forgot to assign the Spawn Point to the Player!");
            return;
        }

        // 2. Disable the controller so it doesn't fight the teleportation
        controller.enabled = false;

        // 3. Move the player to the exact position and rotation of the spawn point
        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        // 4. Re-enable the controller so the player can walk and jump again
        controller.enabled = true;
    }
    #endregion

    // ========================================================================================
    // DETAILED IMPLEMENTATION INSTRUCTIONS:
    // ========================================================================================
    // 1. CREATE THE SPAWN POINT OBJECT:
    //    - Right-click in an empty space in your Hierarchy window.
    //    - Select "Create Empty".
    //    - Rename this new object to "SpawnPoint".
    //    - Use the Move tool (W) to place it exactly where you want the player to start.
    //    - Use the Rotate tool (E) to point its Blue Arrow (Z-axis) the way you want the player to face.
    //
    // 2. ATTACH THE SCRIPT:
    //    - Select your Player object in the Hierarchy.
    //    - Drag this new "PlayerRespawn" script onto the Player's Inspector.
    //
    // 3. LINK THE SPAWN POINT:
    //    - With the Player still selected, look at the PlayerRespawn script in the Inspector.
    //    - Click and drag the "SpawnPoint" object from the Hierarchy into the "Spawn Point" slot.
    //
    // 4. TEST IT:
    //    - Move your Player model somewhere totally random in the scene.
    //    - Hit Play. The player should instantly vanish and reappear at the SpawnPoint!
    // ========================================================================================
}