using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Attach to a full-screen Canvas Image (stretch anchors, last child of Canvas so it's on top).
/// Set the Image color to black in the Inspector — alpha is driven by this script.
///
/// Canvas setup:
///   1. Create UI → Image inside your Canvas
///   2. Set anchor to stretch/stretch (all four corners)
///   3. Set color to black (0,0,0)
///   4. Set Image Type = Simple, Raycast Target = OFF
///   5. Attach this script, drag enemy transforms into 'enemies' array
/// </summary>
public class ScreenVignette : MonoBehaviour
{
    public static ScreenVignette Instance { get; private set; }

    [Header("References")]
    public Transform   player;
    public Transform[] enemies;     // drag all enemies here

    [Header("Proximity vignette")]
    [Tooltip("Distance at which vignette starts appearing.")]
    public float startDistance  = 12f;
    [Tooltip("Distance at which vignette is at maximum.")]
    public float fullDistance   = 4f;
    [Tooltip("Maximum alpha from proximity alone. Keep low (0.35).")]
    public float maxProxAlpha   = 0.35f;

    [Header("Flash")]
    [Tooltip("Alpha of the red flash on a miss.")]
    public float flashAlpha     = 0.55f;
    public float flashDuration  = 0.35f;

    // ── internals ─────────────────────────────────────────────────────────────
    private Image     img;
    private Color     baseColor;
    private float     proximityAlpha  = 0f;
    private float     flashValue      = 0f;
    private Coroutine flashRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance  = this;
        img       = GetComponent<Image>();
        baseColor = img != null ? img.color : Color.black;
        baseColor.a = 0f;
    }

    void Update()
    {
        UpdateProximityAlpha();
        ApplyColor();
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>Flash red — call from RhythmFeedbackUI on Miss.</summary>
    public void FlashRed()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(new Color(0.7f, 0f, 0f)));
    }

    /// <summary>Flash white — call on act change.</summary>
    public void FlashWhite()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(Color.white));
    }

    // ── Internal ──────────────────────────────────────────────────────────────
    void UpdateProximityAlpha()
    {
        if (player == null || enemies == null || enemies.Length == 0)
        {
            proximityAlpha = 0f;
            return;
        }

        float closestDist = float.MaxValue;
        foreach (var e in enemies)
        {
            if (e == null) continue;
            float d = Vector3.Distance(player.position, e.position);
            if (d < closestDist) closestDist = d;
        }

        float t = Mathf.InverseLerp(startDistance, fullDistance, closestDist);
        proximityAlpha = Mathf.Lerp(proximityAlpha,
            Mathf.Lerp(0f, maxProxAlpha, t),
            Time.deltaTime * 3f);
    }

    void ApplyColor()
    {
        if (img == null) return;
        float total = Mathf.Clamp01(proximityAlpha + flashValue);
        Color c     = baseColor;
        c.a         = total;
        img.color   = c;
    }

    IEnumerator FlashRoutine(Color flashColor)
    {
        if (img != null) img.color = new Color(flashColor.r, flashColor.g, flashColor.b, flashAlpha);
        flashValue = flashAlpha;

        float t = 0f;
        while (t < flashDuration)
        {
            t          += Time.deltaTime;
            flashValue  = Mathf.Lerp(flashAlpha, 0f, t / flashDuration);
            yield return null;
        }
        flashValue   = 0f;
        flashRoutine = null;
    }
}
