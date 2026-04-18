using UnityEngine;

/// <summary>
/// Attach to your Player GameObject.
/// Creates a soft white point light at the player's feet automatically.
/// No assets required — everything is created in code.
///
/// Setup:
///   1. Attach to Player
///   2. Done — it works immediately
///   The aura brightens each time an act advances (reacts to StoryManager).
/// </summary>
[RequireComponent(typeof(Transform))]
public class PlayerAura : MonoBehaviour
{
    [Header("Aura Light")]
    [Tooltip("How far the aura light reaches.")]
    public float lightRange     = 4.5f;
    [Tooltip("Base brightness of the aura.")]
    public float lightIntensity = 1.2f;
    [Tooltip("How fast it breathes in and out.")]
    public float pulseSpeed     = 1.4f;
    [Tooltip("How much the brightness oscillates.")]
    public float pulseAmount    = 0.25f;

    [Header("Disc (optional — assign a flat cylinder/plane mesh here)")]
    [Tooltip("Optional flat disc GameObject as child of player. If left empty, only the light is used.")]
    public GameObject discObject;

    // ── internals ─────────────────────────────────────────────────────────────
    private Light      auraLight;
    private float      baseIntensity;
    private int        currentAct = 0;

    // Intensity multiplier per act (world gets brighter, so does the aura)
    private static readonly float[] ActMultiplier = { 0.5f, 0.8f, 1.1f, 1.5f };

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        // Create a child GameObject with a Point Light
        GameObject lightObj = new GameObject("_AuraLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = new Vector3(0f, 0.15f, 0f); // just above ground

        auraLight                 = lightObj.AddComponent<Light>();
        auraLight.type            = LightType.Point;
        auraLight.color           = Color.white;
        auraLight.intensity       = lightIntensity * ActMultiplier[0];
        auraLight.range           = lightRange;
        auraLight.shadows         = LightShadows.None; // no shadow cost
        auraLight.renderMode      = LightRenderMode.ForcePixel;

        baseIntensity = lightIntensity;

        if (discObject != null) discObject.SetActive(true);
    }

    void OnEnable()  => StoryManager.OnActChanged += OnActChanged;
    void OnDisable() => StoryManager.OnActChanged -= OnActChanged;

    void Update()
    {
        if (auraLight == null) return;

        float multiplier = currentAct < ActMultiplier.Length
            ? ActMultiplier[currentAct] : ActMultiplier[ActMultiplier.Length - 1];

        // Soft breathing pulse
        float pulse = 1f + pulseAmount * Mathf.Sin(Time.time * pulseSpeed);
        auraLight.intensity = baseIntensity * multiplier * pulse;
    }

    void OnActChanged(int newAct)
    {
        currentAct = newAct;
        // Briefly flare when act changes
        StartCoroutine(FlareRoutine());
    }

    System.Collections.IEnumerator FlareRoutine()
    {
        float multiplier = currentAct < ActMultiplier.Length
            ? ActMultiplier[currentAct] : 1.5f;

        float flarePeak = baseIntensity * multiplier * 3f;
        float t = 0f;

        // Flash up
        while (t < 0.15f)
        {
            t += Time.deltaTime;
            if (auraLight != null)
                auraLight.intensity = Mathf.Lerp(baseIntensity * multiplier, flarePeak, t / 0.15f);
            yield return null;
        }

        // Fall back
        t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            if (auraLight != null)
                auraLight.intensity = Mathf.Lerp(flarePeak, baseIntensity * multiplier, t / 0.6f);
            yield return null;
        }
    }
}