using UnityEngine;


public class PlayerSpawnManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The player Transform to teleport. Leave null to use this object's transform.")]
    public Transform playerTransform;

    // ── PlayerPrefs keys ──────────────────────────────────────────────────────
    private const string KEY_HAS_LAUNCHED = "HasLaunchedBefore";
    private const string KEY_POS_X        = "PreFightPosX";
    private const string KEY_POS_Y        = "PreFightPosY";
    private const string KEY_POS_Z        = "PreFightPosZ";

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        if (playerTransform == null)
            playerTransform = transform;
    }

    void Start()
    {
        bool firstLaunch = PlayerPrefs.GetInt(KEY_HAS_LAUNCHED, 0) == 0;

        if (firstLaunch)
        {
            // Mark that the game has been launched at least once
            PlayerPrefs.SetInt(KEY_HAS_LAUNCHED, 1);
            PlayerPrefs.Save();
            Debug.Log("[SpawnManager] First launch — spawning at default position.");
            return;
        }

        // Not the first launch — restore pre-fight position if one was saved
        if (PlayerPrefs.HasKey(KEY_POS_X))
        {
            Vector3 saved = new Vector3(
                PlayerPrefs.GetFloat(KEY_POS_X),
                PlayerPrefs.GetFloat(KEY_POS_Y),
                PlayerPrefs.GetFloat(KEY_POS_Z)
            );

            playerTransform.position = saved;
            Debug.Log($"[SpawnManager] Restored player to pre-fight position {saved}");
        }
        else
        {
            Debug.Log("[SpawnManager] No pre-fight position saved — spawning at default.");
        }
    }

    // ── Static API — call this just before triggering a fight ─────────────────

    /// <summary>
    /// Save the player's current world position so we can return here after the fight.
    /// Call this right before you load the combat scene or start the encounter.
    /// </summary>
    public static void SavePreFightPosition(Vector3 position)
    {
        PlayerPrefs.SetFloat(KEY_POS_X, position.x);
        PlayerPrefs.SetFloat(KEY_POS_Y, position.y);
        PlayerPrefs.SetFloat(KEY_POS_Z, position.z);
        PlayerPrefs.Save();
        Debug.Log($"[SpawnManager] Pre-fight position saved: {position}");
    }

    /// <summary>
    /// Clear the saved position (e.g. after a clean new-game start).
    /// </summary>
    public static void ClearSavedPosition()
    {
        PlayerPrefs.DeleteKey(KEY_POS_X);
        PlayerPrefs.DeleteKey(KEY_POS_Y);
        PlayerPrefs.DeleteKey(KEY_POS_Z);
        PlayerPrefs.Save();
    }
}