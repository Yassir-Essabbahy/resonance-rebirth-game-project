using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Attach to the SAME Enemy GameObject as EnemyWander.
/// When the Player walks into the enemy:
///   1. EnemyWander stops (enemy freezes in place)
///   2. Enemy turns to face the player (same as NPCFacePlayer)
///   3. InteractPulse icon appears above the enemy
///   4. A dialogue box slides in with enemy lines
///   5. Player presses [E] or taps to advance dialogue
///   6. After the last line, ScreenVignette flashes + CameraShake fires
///   7. Unity loads "FightScene1" (or whatever name you set)
///
/// SETUP:
///   1. Add a Collider to the Enemy (e.g. Sphere Collider, radius ~1.5).
///      Tick "Is Trigger" ON.
///   2. Make sure the Player has the tag "Player" and its own Collider.
///   3. In your Canvas, create a dialogue panel (see DialoguePanel setup below).
///   4. Assign the fields in the Inspector.
///   5. Set "fightSceneName" to the exact name of your fight scene
///      (must be added to File → Build Settings → Scenes In Build).
///
/// DIALOGUE PANEL SETUP (Canvas):
///   Create UI → Panel, name it "EnemyDialoguePanel"
///     └─ TMP_Text child → "EnemyNameText"   (enemy name, small)
///     └─ TMP_Text child → "EnemyLineText"   (dialogue line, larger)
///     └─ TMP_Text child → "PromptText"      (e.g. "[E] Continue")
///   Attach a CanvasGroup to the panel for fade in/out.
///   Assign all three texts + the panel's RectTransform below.
/// </summary>
public class EnemyCollision : MonoBehaviour
{
    // ── Inspector fields ───────────────────────────────────────────────────────

        [Header("Unique Identification")]
        public PlayerSpawnManager player;
public string enemyID;

    [Header("Fight Scene")]
    [Tooltip("Exact name of your fight scene (must be in Build Settings).")]
    public string fightSceneName = "FightScene1";

    [Header("Dialogue Lines")]
    [Tooltip("Lines the enemy says before the fight. Last line transitions to fight.")]
    public string[] dialogueLines = new string[]
    {
        "So… you dare enter my domain.",
        "You reek of the frequency. I can feel it.",
        "No matter. Your resonance ends HERE.",
    };

    [Tooltip("Name shown above the dialogue (e.g. the enemy's name).")]
    public string enemyName = "Shadow Wraith";

    [Header("Dialogue UI (assign in Inspector)")]
    public GameObject    dialoguePanel;    // the whole panel GameObject
    public TMP_Text      nameText;         // enemy name label
    public TMP_Text      lineText;         // main dialogue text
    public TMP_Text      promptText;       // "[E] Continue" hint
    private PlayerMovementRB_AAA playerMovement; // reference to disable player movement during dialogue

    [Header("Timing")]
    public float panelFadeInDuration  = 0.3f;
    public float panelFadeOutDuration = 0.4f;
    [Tooltip("Delay before loading the fight scene after last dialogue line.")]
    public float fightTransitionDelay = 0.8f;

    [Header("Input Key")]
    [Tooltip("Key the player presses to advance dialogue.")]
    public KeyCode advanceKey = KeyCode.E;

    [Header("Enemy Facing (same settings as NPCFacePlayer)")]
    public float turnSpeed  = 5f;
    public bool  flipFacing = true;

    // ── internals ──────────────────────────────────────────────────────────────
    private EnemyWander   wander;
    private CanvasGroup   panelCG;
    private Transform     playerTransform;

    private Animator animator;

    private bool   inDialogue   = false;
    private bool   playerWaiting = false;   // waiting for key press
    private int    currentLine  = 0;
    private bool   triggered    = false;    // prevent re-trigger

    // ══════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        wander = GetComponent<EnemyWander>();

        if (dialoguePanel != null)
        {
            panelCG = dialoguePanel.GetComponent<CanvasGroup>();
            if (panelCG == null) panelCG = dialoguePanel.AddComponent<CanvasGroup>();
            dialoguePanel.SetActive(false);
        }
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Advance dialogue on key press
        if (inDialogue && playerWaiting && Input.GetKeyDown(advanceKey))
            AdvanceLine();

        // Also support mouse click / tap
        if (inDialogue && playerWaiting && Input.GetMouseButtonDown(0))
            AdvanceLine();

        // Smoothly face the player during dialogue
        if (inDialogue && playerTransform != null)
            FacePlayer();
    }

    // ── Collision detection ────────────────────────────────────────────────────

    void OnTriggerEnter(Collider other)
    {
        EnemyDeathOnReturn death = GetComponent<EnemyDeathOnReturn>();
if (death != null && death.IsDying())
    return;
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered       = true;

            // --- SAVE PLAYER POSITION ---
    // Save X, Y, and Z separately because PlayerPrefs doesn't support Vector3
            PlayerPrefs.SetFloat("PlayerResX", other.transform.position.x);
            PlayerPrefs.SetFloat("PlayerResY", other.transform.position.y);
            PlayerPrefs.SetFloat("PlayerResZ", other.transform.position.z);
            PlayerPrefs.SetFloat("PlayerResRotY", other.transform.rotation.eulerAngles.y);

            PlayerPrefs.SetString("LastEncounteredEnemy", enemyID);
            PlayerPrefs.Save(); // MUST happen BEFORE anything else

            playerMovement = other.GetComponent<PlayerMovementRB_AAA>();
            playerMovement.enabled = false;

        if (playerMovement.animator != null)
        {
            playerMovement.animator.SetFloat("Speed", 0);
            playerMovement.animator.SetBool("talking", true);
        }
        playerMovement.enabled = false; // disable player movement during dialogue

        playerTransform = other.transform;
        StartCoroutine(BeginEncounter());
        animator.SetBool("isTalking", true);
        animator.SetBool("isWalking", false);
    }

    // ── Encounter flow ─────────────────────────────────────────────────────────

    IEnumerator BeginEncounter()
    {
        // 1. Stop the enemy from wandering
        wander?.StopWandering();

        // 2. Show interact pulse above enemy (same as NPC system)
        InteractPulse.Show(transform);
        yield return new WaitForSeconds(0.4f);
        InteractPulse.Hide();

        // 3. Camera shake + vignette flash to signal danger
        CameraShake.Instance?.ShakeFightStart();
        ScreenVignette.Instance?.FlashRed();

        // 4. Small pause for drama
        yield return new WaitForSeconds(0.3f);

        // 5. Open dialogue
        inDialogue  = true;
        currentLine = 0;
        ShowDialoguePanel();
        ShowLine(currentLine);
    }

    void ShowDialoguePanel()
    {
        if (dialoguePanel == null) return;

        if (nameText != null) nameText.text = enemyName;

        dialoguePanel.SetActive(true);
        StartCoroutine(FadePanel(0f, 1f, panelFadeInDuration));
    }

    void ShowLine(int index)
    {
        if (lineText == null || index >= dialogueLines.Length) return;

        lineText.text = dialogueLines[index];

        bool isLast = (index == dialogueLines.Length - 1);
        if (promptText != null)
            promptText.text = isLast ? "[E] Fight!" : $"[E] Continue  ({index + 1}/{dialogueLines.Length})";

        playerWaiting = true;
    }

    void AdvanceLine()
    {
        playerWaiting = false;
        currentLine++;

        if (currentLine < dialogueLines.Length)
        {
            // Show next line
            ShowLine(currentLine);
        }
        else
        {
            // All lines done — transition to fight
            StartCoroutine(TransitionToFight());
        }
    }

    IEnumerator TransitionToFight()
    {
        inDialogue = false;

        // Dramatic exit — shake + white flash (same as act change in ActBanner)
        CameraShake.Instance?.ShakeFightStart();
        ScreenVignette.Instance?.FlashWhite();

        // Fade out dialogue panel
        yield return StartCoroutine(FadePanel(1f, 0f, panelFadeOutDuration));
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        // Brief pause before scene load
        yield return new WaitForSeconds(fightTransitionDelay);  
        
            PlayerPrefs.SetFloat("EnemyResX_" + enemyID, transform.position.x);
PlayerPrefs.SetFloat("EnemyResY_" + enemyID, transform.position.y);
PlayerPrefs.SetFloat("EnemyResZ_" + enemyID, transform.position.z);
PlayerPrefs.SetFloat("EnemyResRotY_" + enemyID, transform.eulerAngles.y);
PlayerPrefs.Save();
    PlayerSpawnManager.SavePreFightPosition(player.transform.position);

        // Load fight scene
        SceneManager.LoadScene(fightSceneName);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    void FacePlayer()
    {
        if (playerTransform == null) return;

        Vector3 dir = playerTransform.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion target = Quaternion.LookRotation(dir);
        if (flipFacing) target *= Quaternion.Euler(0f, 0f, 0f);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, target, Time.deltaTime * turnSpeed);
    }

    IEnumerator FadePanel(float from, float to, float duration)
    {
        if (panelCG == null) yield break;
        float t = 0f;
        panelCG.alpha = from;
        while (t < duration)
        {
            t           += Time.deltaTime;
            panelCG.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        panelCG.alpha = to;
    }

    // ── Editor helper ──────────────────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        // Visualise the trigger radius (matches sphere collider if used)
        Gizmos.color = new Color(1f, 0.15f, 0.15f, 0.25f);
        Gizmos.DrawSphere(transform.position, 1.5f);
    }
}

public static class GameSessionData
{
    // This list lives in RAM. It clears when you close the game.
    public static System.Collections.Generic.HashSet<string> DefeatedEnemies = new System.Collections.Generic.HashSet<string>();
}