using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to your Player GameObject.
/// Creates a soft point light at the player's feet automatically.
///
/// ── TWO PULSE MODES ──────────────────────────────────────────────────────────
///
///   pulseMode = Sine   → smooth breathing oscillation (original feel)
///   pulseMode = BPM    → pulse beats at a musical BPM (great for rhythm games
///                        or UI that should feel alive and rhythmic)
///   pulseMode = Both   → BPM envelope × sine breathe layered together
///
/// ── ACT PROGRESSION ──────────────────────────────────────────────────────────
///
///   If you HAVE StoryManager: uncomment the two lines marked [StoryManager]
///   and delete the manual advance section — it hooks back in automatically.
///
///   If you DON'T have StoryManager: call playerAura.AdvanceAct() from anywhere
///   (e.g. your dialogue system, a trigger zone, a quest complete callback).
///   Or set currentAct directly and call RefreshAct().
///
/// ── SETUP ────────────────────────────────────────────────────────────────────
///   1. Attach to Player — done. Light is created in code.
///   2. Optionally assign a flat disc mesh to discObject.
/// </summary>
[RequireComponent(typeof(Transform))]
public class PlayerAura : MonoBehaviour
{
    // ── Pulse mode ─────────────────────────────────────────────────────────────
    public enum PulseMode { Sine, BPM, Both }

    [Header("Pulse Mode")]
    public PulseMode pulseMode = PulseMode.Sine;

    [Header("Sine Pulse (active in Sine and Both modes)")]
    [Tooltip("Speed of the gentle breathing oscillation.")]
    public float sineSpeed  = 1.4f;
    [Tooltip("How much brightness oscillates (0 = none, 0.5 = ±50%).")]
    public float sineAmount = 0.25f;

    [Header("BPM Pulse (active in BPM and Both modes)")]
    [Tooltip("Beats per minute — try 80 (calm), 120 (energetic), 140 (tense).")]
    public float bpm        = 80f;
    [Tooltip("Sharpness of the BPM beat — higher = snappier attack, slower decay.")]
    [Range(1f, 20f)]
    public float bpmSharpness = 6f;

    [Header("Aura Light")]
    public float lightRange     = 4.5f;
    public float lightIntensity = 1.2f;
    [Tooltip("Color of the aura. White is subtle; try pale gold or lavender for story beats.")]
    public Color lightColor     = Color.white;

    [Header("Act Progression (manual — or hook into StoryManager below)")]
    [Tooltip("Current act index. 0 = dim (story start), 3 = bright (story climax).")]
    [Range(0, 3)]
    public int currentAct = 0;

    [Header("Disc (optional)")]
    [Tooltip("Optional flat disc GameObject as child of player.")]
    public GameObject discObject;

    // ── Act brightness multipliers ─────────────────────────────────────────────
    private static readonly float[] ActMultiplier = { 0.5f, 0.8f, 1.1f, 1.5f };

    // ── internals ──────────────────────────────────────────────────────────────
    private Light auraLight;
    private float baseIntensity;

    // ══════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        GameObject lightObj = new GameObject("_AuraLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = new Vector3(0f, 0.15f, 0f);

        auraLight           = lightObj.AddComponent<Light>();
        auraLight.type      = LightType.Point;
        auraLight.color     = lightColor;
        auraLight.range     = lightRange;
        auraLight.intensity = lightIntensity * GetActMultiplier();
        auraLight.shadows   = LightShadows.None;
        auraLight.renderMode = LightRenderMode.ForcePixel;

        baseIntensity = lightIntensity;

        if (discObject != null) discObject.SetActive(true);
    }

    // ── [StoryManager] Uncomment these two lines if you have StoryManager: ────
    // void OnEnable()  => StoryManager.OnActChanged += OnActChanged;
    // void OnDisable() => StoryManager.OnActChanged -= OnActChanged;

    void Update()
    {
        if (auraLight == null) return;
        auraLight.color     = lightColor; // support runtime color change
        auraLight.intensity = baseIntensity * GetActMultiplier() * GetPulseMultiplier();
    }

    // ── Pulse calculation ──────────────────────────────────────────────────────

    float GetPulseMultiplier()
    {
        switch (pulseMode)
        {
            case PulseMode.Sine:
                return SinePulse();

            case PulseMode.BPM:
                return BPMPulse();

            case PulseMode.Both:
                // Layer them: BPM sets the tempo envelope, sine adds slow breathe on top
                float bpmVal  = BPMPulse();
                float sineVal = 1f + (sineAmount * 0.5f) * Mathf.Sin(Time.time * sineSpeed);
                return bpmVal * sineVal;

            default:
                return 1f;
        }
    }

    float SinePulse()
    {
        return 1f + sineAmount * Mathf.Sin(Time.time * sineSpeed);
    }

    float BPMPulse()
    {
        // Phase goes 0→1 every beat
        float beatsPerSec = bpm / 60f;
        float phase       = (Time.time * beatsPerSec) % 1f;

        // Exponential decay: sharp attack at phase=0, falls off quickly
        // Higher bpmSharpness = snappier beat
        float pulse = Mathf.Exp(-bpmSharpness * phase);

        // Scale so it adds intensity on the beat (1.0 at phase=0, ~0 at phase=1)
        return 1f + sineAmount * pulse;
    }

    float GetActMultiplier()
    {
        int idx = Mathf.Clamp(currentAct, 0, ActMultiplier.Length - 1);
        return ActMultiplier[idx];
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Call this from your dialogue system / quest complete / trigger zone
    /// to advance to the next act (makes the aura brighter + flares).
    /// </summary>
    public void AdvanceAct()
    {
        if (currentAct < ActMultiplier.Length - 1)
        {
            currentAct++;
            StartCoroutine(FlareRoutine());
        }
    }

    /// <summary>
    /// Set a specific act index directly (0–3) and trigger flare.
    /// </summary>
    public void SetAct(int act)
    {
        currentAct = Mathf.Clamp(act, 0, ActMultiplier.Length - 1);
        StartCoroutine(FlareRoutine());
    }

    /// <summary>
    /// Called automatically if StoryManager lines are uncommented above.
    /// </summary>
    void OnActChanged(int newAct) => SetAct(newAct);

    // ── Flare on act change ────────────────────────────────────────────────────
    IEnumerator FlareRoutine()
    {
        float multiplier = GetActMultiplier();
        float flarePeak  = baseIntensity * multiplier * 3f;
        float current    = auraLight != null ? auraLight.intensity : 0f;
        float t = 0f;

        // Flash up quickly
        while (t < 0.15f)
        {
            t += Time.deltaTime;
            if (auraLight != null)
                auraLight.intensity = Mathf.Lerp(current, flarePeak, t / 0.15f);
            yield return null;
        }

        // Fall back slowly
        t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            float target = baseIntensity * multiplier;
            if (auraLight != null)
                auraLight.intensity = Mathf.Lerp(flarePeak, target, t / 0.6f);
            yield return null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.95f, 0.6f, 0.15f);
        Gizmos.DrawSphere(transform.position, lightRange);
    }
}