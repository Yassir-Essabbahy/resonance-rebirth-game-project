using UnityEngine;

/// <summary>
/// Attach to any NPC or interactive object.
/// NO Rigidbody or Collider required — uses distance check instead.
///
/// Setup:
///   1. Attach this script to the NPC GameObject
///   2. Fill in speakerName, lines, portrait
///   3. Set interactRange (how close the player needs to be)
///   4. The player GameObject must be tagged "Player" in the Inspector
/// </summary>
public class DialogueTrigger : MonoBehaviour
{
    [Header("Speaker")]
    public string speakerName = "???";
    public Sprite portrait;

    [Header("Dialogue Lines")]
    [TextArea(2, 5)]
    public string[] lines = new string[]
    {
        "Hello, stranger.",
        "Can you hear it? The colour in the air?"
    };

    [Header("Interaction")]
    [Tooltip("How close (in Unity units) the player must be to trigger dialogue.")]
    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Story Conditions")]
    [Tooltip("Leave empty to always trigger.")]
    public string requireFlag = "";
    [Tooltip("Set this flag when dialogue ends. Leave empty for none.")]
    public string setFlagOnEnd = "";
    public bool triggerOnce = true;

    [Header("Interaction Hint")]
    [Tooltip("Optional GameObject to show when player is in range (e.g. '[E] Talk' prompt).")]
    public GameObject interactionHintObject;

    // ── State ─────────────────────────────────────────────────────────────────
    private Transform playerTransform;
    private bool playerInRange  = false;
    private bool hasTriggered   = false;

    // ═════════════════════════════════════════════════════════════════════════
    void Start()
    {
        // Find player once by tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogWarning($"[DialogueTrigger] on '{gameObject.name}': No GameObject with tag 'Player' found. " +
                             "Make sure your player has the 'Player' tag set in the Inspector.");
        }

        if (interactionHintObject != null)
            interactionHintObject.SetActive(false);
    }

    void Update()
    {
        if (playerTransform == null) return;
        if (triggerOnce && hasTriggered) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        bool inRange = dist <= interactRange;

        // Show/hide hint when entering or leaving range
        if (inRange != playerInRange)
        {
            playerInRange = inRange;
            if (interactionHintObject != null)
                interactionHintObject.SetActive(inRange);
        }

        // Wait for key press when in range
        if (inRange && Input.GetKeyDown(interactKey))
        {
            TryStartDialogue();
        }
    }

    // ── Gizmo so you can see the range in the Scene view ─────────────────────
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.4f, 0.9f, 0.4f, 0.3f);
        Gizmos.DrawSphere(transform.position, interactRange);
        Gizmos.color = new Color(0.4f, 0.9f, 0.4f, 0.9f);
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }

    // ── Internal ──────────────────────────────────────────────────────────────
    void TryStartDialogue()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("[DialogueTrigger] DialogueManager not found in scene.");
            return;
        }
        if (lines == null || lines.Length == 0) return;

        // Story flag gate
        if (!string.IsNullOrEmpty(requireFlag) && StoryManager.Instance != null)
        {
            if (!StoryManager.Instance.HasFlag(requireFlag))
            {
                Debug.Log($"[DialogueTrigger] Blocked — flag '{requireFlag}' not set yet.");
                return;
            }
        }

        hasTriggered = true;
        if (interactionHintObject != null) interactionHintObject.SetActive(false);

        Sprite[] portraits = portrait != null ? new Sprite[] { portrait } : null;

        DialogueManager.OnDialogueEnd += HandleDialogueEnd;
        DialogueManager.Instance.StartDialogue(speakerName, lines, portraits);
    }

    void HandleDialogueEnd()
    {
        DialogueManager.OnDialogueEnd -= HandleDialogueEnd;

        if (!string.IsNullOrEmpty(setFlagOnEnd) && StoryManager.Instance != null)
            StoryManager.Instance.SetFlag(setFlagOnEnd);
    }
}