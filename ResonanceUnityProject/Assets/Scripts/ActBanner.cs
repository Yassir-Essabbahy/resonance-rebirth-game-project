using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Cinematic act title banner. Slides in from the left, holds, fades out.
/// Reacts automatically to StoryManager.OnActChanged.
///
/// Canvas setup:
///   1. Create an empty GameObject inside your Canvas, name it "ActBanner"
///   2. RectTransform: anchor left-center (X=0, Y=0.5), pivot (0,0.5)
///   3. Width: ~500, Height: 90
///   4. Add two TMP_Text children:
///        - "ActLabel"  → small text, e.g. "act ii"
///        - "ActTitle"  → large text, e.g. "awakening"
///   5. Attach this script and wire the two text fields + the RectTransform
///
/// The banner appears automatically when StoryManager fires OnActChanged.
/// </summary>
public class ActBanner : MonoBehaviour
{
    [Header("References")]
    public RectTransform bannerRect;    // the banner panel RectTransform
    public TMP_Text      actLabel;      // small top text  e.g. "act ii"
    public TMP_Text      actTitle;      // large bottom text e.g. "awakening"

    [Header("Timing")]
    public float slideInDuration  = 0.45f;
    public float holdDuration     = 2.8f;
    public float fadeOutDuration  = 0.60f;
    public float slideSpeed       = 12f;

    [Header("Act Names")]
    [Tooltip("One entry per act (index matches act number 0–3).")]
    public string[] actLabels = { "prologue", "act i", "act ii", "act iii" };
    public string[] actTitles = { "silence", "awakening", "resonance", "synesthesia" };

    [Header("Colors per act")]
    public Color[] actColors = new Color[]
    {
        new Color(0.55f, 0.52f, 0.60f),   // grey
        new Color(0.40f, 0.55f, 0.90f),   // blue
        new Color(1.00f, 0.80f, 0.45f),   // gold
        new Color(0.75f, 0.55f, 1.00f),   // violet
    };

    // ── internals ─────────────────────────────────────────────────────────────
    private float      hiddenX;
    private float      shownX  = 0f;
    private Coroutine  showRoutine;
    private CanvasGroup cg;

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

        // Calculate off-screen X — panel width + margin
        if (bannerRect != null)
            hiddenX = -(bannerRect.rect.width + 60f);
        else
            hiddenX = -600f;

        HideInstant();
    }

    void OnEnable()  => StoryManager.OnActChanged += OnActChanged;
    void OnDisable() => StoryManager.OnActChanged -= OnActChanged;

    void Start()
    {
        // Also show Act 0 banner on game start after a short delay
        StartCoroutine(DelayedShow(0, 1.2f));
    }

    // ── Public API ────────────────────────────────────────────────────────────
    public void ShowAct(int actIndex)
    {
        if (showRoutine != null) StopCoroutine(showRoutine);
        showRoutine = StartCoroutine(ShowRoutine(actIndex));
    }

    // ── Internal ──────────────────────────────────────────────────────────────
    void OnActChanged(int newAct)
    {
        CameraShake.Instance?.ShakeActChange();
        ScreenVignette.Instance?.FlashWhite();
        ShowAct(newAct);
    }

    void HideInstant()
    {
        if (bannerRect != null)
            bannerRect.anchoredPosition = new Vector2(hiddenX, 0f);
        if (cg != null) cg.alpha = 0f;
    }

    IEnumerator DelayedShow(int actIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        ShowAct(actIndex);
    }

    IEnumerator ShowRoutine(int actIndex)
    {
        // Set text and color
        Color col = actIndex < actColors.Length ? actColors[actIndex] : Color.white;

        if (actLabel != null)
        {
            actLabel.text  = actIndex < actLabels.Length ? actLabels[actIndex] : $"act {actIndex}";
            actLabel.color = col;
        }
        if (actTitle != null)
        {
            actTitle.text  = actIndex < actTitles.Length ? actTitles[actIndex] : "";
            actTitle.color = Color.white;
        }

        // Slide in
        if (bannerRect != null)
            bannerRect.anchoredPosition = new Vector2(hiddenX, 0f);
        if (cg != null) cg.alpha = 0f;

        float t = 0f;
        while (t < slideInDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / slideInDuration);
            if (bannerRect != null)
                bannerRect.anchoredPosition = new Vector2(Mathf.Lerp(hiddenX, shownX, p), 0f);
            if (cg != null) cg.alpha = p;
            yield return null;
        }

        if (bannerRect != null) bannerRect.anchoredPosition = new Vector2(shownX, 0f);
        if (cg != null) cg.alpha = 1f;

        // Hold
        yield return new WaitForSecondsRealtime(holdDuration);

        // Fade out (no slide — just fades in place)
        t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.unscaledDeltaTime;
            if (cg != null) cg.alpha = Mathf.Lerp(1f, 0f, t / fadeOutDuration);
            yield return null;
        }

        HideInstant();
        showRoutine = null;
    }
}
