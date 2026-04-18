using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Singleton. Slides a dialogue panel in from the top of the screen.
///
/// Unity setup:
///   1. Canvas (Screen Space - Overlay)
///      └── DialoguePanel  (RectTransform)
///            Anchor preset: top-center  (anchor min/max X=0.5, Y=1)
///            Pivot: (0.5, 1)  ← top-center pivot is critical
///            Height: 160    Width: stretch or fixed
///            ├── PortraitImage   (Image)
///            ├── SpeakerNameText (TMP_Text)
///            ├── DialogueText    (TMP_Text)
///            └── ContinueHint   (TMP_Text  "[E] Continue")
///   2. Attach DialogueManager to any GameObject, wire all slots below.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    // ── Inspector ─────────────────────────────────────────────────────────────
    [Header("Panel")]
    public RectTransform dialoguePanel;
    public float          slideSpeed = 10f;

    [Header("UI Elements")]
    public Image    portraitImage;
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;
    public TMP_Text continueHint;

    [Header("Typewriter")]
    public float typewriterSpeed = 0.03f;

    [Header("Input")]
    public KeyCode advanceKey = KeyCode.E;

    // ── Events ────────────────────────────────────────────────────────────────
    public static event Action OnDialogueEnd;

    // ── State ─────────────────────────────────────────────────────────────────
    private string[]  currentLines;
    private Sprite[]  currentPortraits;
    private string    currentSpeaker;
    private int       lineIndex;
    private bool      isShowing;
    private bool      typewriterDone;
    private Coroutine typewriterRoutine;
    private Coroutine slideRoutine;

    // Y positions for the panel:
    //   hiddenY  = panel is above the screen (positive = up with top-pivot)
    //   shownY   = panel sits at top of screen
    private float hiddenY;
    private const float ShownY = 0f;
    private bool  panelReady = false;

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Wait one frame so Unity finishes its layout pass — then rect.height is correct
        StartCoroutine(InitPanel());
    }

    IEnumerator InitPanel()
    {
        // Force a layout rebuild and wait for the end of frame
        Canvas.ForceUpdateCanvases();
        yield return new WaitForEndOfFrame();

        if (dialoguePanel == null)
        {
            Debug.LogError("[DialogueManager] dialoguePanel is not assigned!");
            yield break;
        }

        float h = dialoguePanel.rect.height;
        if (h <= 0f)
        {
            // Fallback if height still can't be read — use a safe default
            h = 160f;
            Debug.LogWarning("[DialogueManager] Could not read panel height, using 160px default. " +
                             "Make sure DialoguePanel has a fixed height set in its RectTransform.");
        }

        hiddenY   = h;                   // above screen
        panelReady = true;

        // Start hidden above screen
        dialoguePanel.anchoredPosition = new Vector2(0f, hiddenY);
        if (continueHint != null) continueHint.gameObject.SetActive(false);

        Debug.Log($"[DialogueManager] Panel ready. hiddenY={hiddenY:F1}, panel at top-of-screen when shown.");
    }

    void Update()
    {
        if (!isShowing) return;
        if (!typewriterDone && dialogueText != null)
        {
            // E skips typewriter
            if (Input.GetKeyDown(advanceKey)) SkipTypewriter();
        }
        else if (typewriterDone)
        {
            if (Input.GetKeyDown(advanceKey)) AdvanceLine();
        }
    }

    // ── Public API ────────────────────────────────────────────────────────────
    public void StartDialogue(string speakerName, string[] lines, Sprite[] portraits = null)
    {
        if (isShowing)
        {
            Debug.LogWarning("[DialogueManager] Already showing dialogue, ignoring new request.");
            return;
        }
        if (!panelReady)
        {
            Debug.LogWarning("[DialogueManager] Panel not ready yet — try again next frame.");
            return;
        }

        currentLines     = lines;
        currentPortraits = portraits;
        currentSpeaker   = speakerName;
        lineIndex        = 0;
        isShowing        = true;

        SlidePanel(true);
        ShowLine(0);
    }

    // ── Internal ──────────────────────────────────────────────────────────────
    void ShowLine(int index)
    {
        if (index >= currentLines.Length) { EndDialogue(); return; }

        // Portrait
        if (portraitImage != null && currentPortraits != null && currentPortraits.Length > 0)
        {
            int i = currentPortraits.Length == 1 ? 0 : Mathf.Min(index, currentPortraits.Length - 1);
            portraitImage.sprite  = currentPortraits[i];
            portraitImage.enabled = currentPortraits[i] != null;
        }

        // Name
        if (speakerNameText != null) speakerNameText.text = currentSpeaker.ToUpper();

        // Typewriter
        if (typewriterRoutine != null) StopCoroutine(typewriterRoutine);
        typewriterDone = false;
        if (continueHint != null) continueHint.gameObject.SetActive(false);
        typewriterRoutine = StartCoroutine(TypewriterRoutine(currentLines[index]));
    }

    void SkipTypewriter()
    {
        if (typewriterRoutine != null) StopCoroutine(typewriterRoutine);
        if (dialogueText != null) dialogueText.text = currentLines[lineIndex];
        typewriterDone = true;
        if (continueHint != null) continueHint.gameObject.SetActive(true);
    }

    void AdvanceLine()
    {
        lineIndex++;
        ShowLine(lineIndex);
    }

    void EndDialogue()
    {
        isShowing = false;
        SlidePanel(false);
        OnDialogueEnd?.Invoke();
    }

    void SlidePanel(bool show)
    {
        if (slideRoutine != null) StopCoroutine(slideRoutine);
        slideRoutine = StartCoroutine(SlidePanelRoutine(show ? ShownY : hiddenY));
    }

    // ── Coroutines ────────────────────────────────────────────────────────────
    IEnumerator SlidePanelRoutine(float targetY)
    {
        while (true)
        {
            if (dialoguePanel == null) yield break;
            Vector2 pos = dialoguePanel.anchoredPosition;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.unscaledDeltaTime * slideSpeed);
            dialoguePanel.anchoredPosition = pos;

            if (Mathf.Abs(pos.y - targetY) < 0.5f)
            {
                dialoguePanel.anchoredPosition = new Vector2(pos.x, targetY);
                yield break;
            }
            yield return null;
        }
    }

    IEnumerator TypewriterRoutine(string fullText)
    {
        if (dialogueText == null) yield break;
        dialogueText.text = "";
        foreach (char c in fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSecondsRealtime(typewriterSpeed);
        }
        typewriterDone = true;
        if (continueHint != null) continueHint.gameObject.SetActive(true);
    }
} 