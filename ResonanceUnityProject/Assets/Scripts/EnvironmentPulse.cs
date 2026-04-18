using UnityEngine;

/// <summary>
/// Attach to any Point Light in your scene — streetlights, lamps, etc.
/// They will pulse to the song BPM and brighten as the act advances.
///
/// Setup:
///   1. Attach to any GameObject that has a Light component
///   2. Set BPM to match your song
///   3. Stagger 'phase' across nearby lights (0.0, 0.25, 0.5, 0.75)
///      so they don't all pulse at the exact same time
/// </summary>
[RequireComponent(typeof(Light))]
public class EnvironmentPulse : MonoBehaviour
{
    [Header("Rhythm")]
    public float bpm        = 120f;
    [Range(0f, 1f)]
    public float phase      = 0f;

    [Header("Intensity")]
    public float baseIntensity = 0.6f;
    public float pulseAmount   = 0.35f;
    [Range(1f, 14f)]
    public float sharpness     = 5f;

    [Header("Act brightening (one per act)")]
    public float[] actMultipliers = { 0.3f, 0.6f, 0.9f, 1.3f };

    private Light lt;
    private int   currentAct = 0;

    void Awake()     => lt = GetComponent<Light>();
    void OnEnable()  => StoryManager.OnActChanged += OnActChanged;
    void OnDisable() => StoryManager.OnActChanged -= OnActChanged;
    void OnActChanged(int a) => currentAct = a;

    void Update()
    {
        if (lt == null) return;
        float t       = ((Time.time * bpm / 60f) + phase) % 1f;
        float pulse   = Mathf.Pow(1f - t, sharpness) * pulseAmount;
        float mult    = currentAct < actMultipliers.Length ? actMultipliers[currentAct] : 1f;
        lt.intensity  = (baseIntensity + pulse) * mult;
    }
}
