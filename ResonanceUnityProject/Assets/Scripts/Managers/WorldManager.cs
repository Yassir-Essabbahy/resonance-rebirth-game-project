using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;


public class WorldMoodManager : MonoBehaviour
{
    [Header("References (all optional)")]
    public Camera    mainCamera;
    public Light     sunLight;
    public Material  skyboxMaterial;     // Skybox/Procedural material

    [Header("Music (optional)")]
    [Tooltip("One clip per act. Can have fewer than 4 — missing acts keep previous song.")]
    public AudioClip[] songs;
    [Tooltip("Two AudioSources on this GameObject for crossfading.")]
    public AudioSource audioSourceA;
    public AudioSource audioSourceB;
    [Tooltip("How long the crossfade takes in seconds.")]
    public float crossfadeDuration = 2f;

    [Header("Transition")]
    public float transitionDuration = 4f;

    // ── Mood preset ───────────────────────────────────────────────────────────
    [System.Serializable]
    public struct WorldMood
    {
        public string label;

        [Header("Sun")]
        public Color lightColor;
        [Range(0f, 3f)] public float lightIntensity;
        public float lightRotationX;

        [Header("Ambient")]
        public Color ambientColor;

        [Header("Fog")]
        public Color  fogColor;
        [Range(0f, 0.1f)] public float fogDensity;

        [Header("Skybox (Procedural shader properties)")]
        public Color  skyTint;        // _SkyTint
        public Color  groundColor;    // _GroundColor
        [Range(0f, 5f)] public float exposure;       // _Exposure
        [Range(0f, 1f)] public float atmosphereThickness; // _AtmosphereThickness
    }

    [Header("Moods (Act 0 → Act 3)")]
    public WorldMood[] moods = new WorldMood[]
    {
        // ── Act 0: Suppressed ─────────────────────────────────────────────────
        new WorldMood
        {
            label              = "Suppressed",
            lightColor         = new Color(0.55f, 0.52f, 0.60f),
            lightIntensity     = 0.08f,
            lightRotationX     = 15f,
            ambientColor       = new Color(0.04f, 0.04f, 0.06f),
            fogColor           = new Color(0.10f, 0.09f, 0.11f),
            fogDensity         = 0.045f,
            skyTint            = new Color(0.10f, 0.09f, 0.12f),
            groundColor        = new Color(0.05f, 0.04f, 0.05f),
            exposure           = 0.3f,
            atmosphereThickness= 0.4f,
        },

        // ── Act 1: Awakening ──────────────────────────────────────────────────
        new WorldMood
        {
            label              = "Awakening",
            lightColor         = new Color(0.40f, 0.55f, 0.90f),
            lightIntensity     = 0.35f,
            lightRotationX     = 30f,
            ambientColor       = new Color(0.04f, 0.06f, 0.14f),
            fogColor           = new Color(0.08f, 0.12f, 0.28f),
            fogDensity         = 0.028f,
            skyTint            = new Color(0.08f, 0.14f, 0.35f),
            groundColor        = new Color(0.04f, 0.06f, 0.10f),
            exposure           = 0.6f,
            atmosphereThickness= 0.7f,
        },

        // ── Act 2: Resonance ──────────────────────────────────────────────────
        new WorldMood
        {
            label              = "Resonance",
            lightColor         = new Color(1.00f, 0.80f, 0.45f),
            lightIntensity     = 0.85f,
            lightRotationX     = 45f,
            ambientColor       = new Color(0.18f, 0.12f, 0.06f),
            fogColor           = new Color(0.70f, 0.52f, 0.28f),
            fogDensity         = 0.015f,
            skyTint            = new Color(0.60f, 0.42f, 0.18f),
            groundColor        = new Color(0.22f, 0.14f, 0.06f),
            exposure           = 1.1f,
            atmosphereThickness= 0.85f,
        },

        // ── Act 3: Synesthesia ────────────────────────────────────────────────
        new WorldMood
        {
            label              = "Synesthesia",
            lightColor         = new Color(1.00f, 0.96f, 0.88f),
            lightIntensity     = 1.40f,
            lightRotationX     = 65f,
            ambientColor       = new Color(0.22f, 0.24f, 0.32f),
            fogColor           = new Color(0.62f, 0.76f, 0.98f),
            fogDensity         = 0.005f,
            skyTint            = new Color(0.38f, 0.60f, 0.95f),
            groundColor        = new Color(0.18f, 0.22f, 0.16f),
            exposure           = 1.45f,
            atmosphereThickness= 1.0f,
        },
    };

    // ── State ─────────────────────────────────────────────────────────────────
    private Coroutine transitionRoutine;
    private Coroutine crossfadeRoutine;
    private AudioSource activeSource;   // whichever source is currently playing
    private int currentAct = 0;

    // Skybox property IDs (cached for performance)
    private static readonly int PropSkyTint    = Shader.PropertyToID("_SkyTint");
    private static readonly int PropGround     = Shader.PropertyToID("_GroundColor");
    private static readonly int PropExposure   = Shader.PropertyToID("_Exposure");
    private static readonly int PropAtmosphere = Shader.PropertyToID("_AtmosphereThickness");

    // ═════════════════════════════════════════════════════════════════════════
    void OnEnable()  => StoryManager.OnActChanged += OnActChanged;
    void OnDisable() => StoryManager.OnActChanged -= OnActChanged;

    void Start()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.fog         = true;
        RenderSettings.fogMode     = FogMode.Exponential;

        // Start first song immediately (no fade)
        if (audioSourceA != null && songs != null && songs.Length > 0 && songs[0] != null)
        {
            audioSourceA.clip   = songs[0];
            audioSourceA.loop   = true;
            audioSourceA.volume = 1f;
            audioSourceA.Play();
            activeSource = audioSourceA;
        }

        if (moods.Length > 0) ApplyMoodInstant(moods[0]);
    }

    // ── Story reaction ────────────────────────────────────────────────────────
    void OnActChanged(int newAct)
    {
        if (newAct < 0 || newAct >= moods.Length) return;
        currentAct = newAct;

        // Visual transition
        if (transitionRoutine != null) StopCoroutine(transitionRoutine);
        transitionRoutine = StartCoroutine(TransitionRoutine(moods[newAct]));

        // Music crossfade
        if (songs != null && newAct < songs.Length && songs[newAct] != null)
        {
            if (crossfadeRoutine != null) StopCoroutine(crossfadeRoutine);
            crossfadeRoutine = StartCoroutine(CrossfadeRoutine(songs[newAct]));
        }
    }

    // ── Apply instant ─────────────────────────────────────────────────────────
    void ApplyMoodInstant(WorldMood mood)
    {
        if (sunLight != null)
        {
            sunLight.color     = mood.lightColor;
            sunLight.intensity = mood.lightIntensity;
            Vector3 rot = sunLight.transform.eulerAngles;
            rot.x = mood.lightRotationX;
            sunLight.transform.eulerAngles = rot;
        }

        RenderSettings.ambientLight = mood.ambientColor;
        RenderSettings.fogColor     = mood.fogColor;
        RenderSettings.fogDensity   = mood.fogDensity;

        if (mainCamera != null)
            mainCamera.backgroundColor = mood.skyTint;

        ApplySkybox(mood);
    }

    void ApplySkybox(WorldMood mood)
    {
        if (skyboxMaterial == null) return;
        skyboxMaterial.SetColor(PropSkyTint,    mood.skyTint);
        skyboxMaterial.SetColor(PropGround,     mood.groundColor);
        skyboxMaterial.SetFloat(PropExposure,   mood.exposure);
        skyboxMaterial.SetFloat(PropAtmosphere, mood.atmosphereThickness);
        DynamicGI.UpdateEnvironment();   // tells URP to re-bake GI from new skybox
    }

    // ── Visual transition ─────────────────────────────────────────────────────
    IEnumerator TransitionRoutine(WorldMood target)
    {
        // Capture start
        Color startLightCol   = sunLight != null ? sunLight.color              : target.lightColor;
        float startLightInten = sunLight != null ? sunLight.intensity           : target.lightIntensity;
        float startLightRotX  = sunLight != null ? sunLight.transform.eulerAngles.x : target.lightRotationX;
        Color startAmbient    = RenderSettings.ambientLight;
        Color startFog        = RenderSettings.fogColor;
        float startFogDensity = RenderSettings.fogDensity;
        Color startCamBg      = mainCamera != null ? mainCamera.backgroundColor : target.skyTint;

        Color startSkyTint    = skyboxMaterial != null ? skyboxMaterial.GetColor(PropSkyTint)    : target.skyTint;
        Color startGround     = skyboxMaterial != null ? skyboxMaterial.GetColor(PropGround)     : target.groundColor;
        float startExposure   = skyboxMaterial != null ? skyboxMaterial.GetFloat(PropExposure)   : target.exposure;
        float startAtmos      = skyboxMaterial != null ? skyboxMaterial.GetFloat(PropAtmosphere) : target.atmosphereThickness;

        float t = 0f;
        while (t < transitionDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / transitionDuration);

            if (sunLight != null)
            {
                sunLight.color     = Color.Lerp(startLightCol,   target.lightColor,     p);
                sunLight.intensity = Mathf.Lerp(startLightInten, target.lightIntensity, p);
                Vector3 rot = sunLight.transform.eulerAngles;
                rot.x = Mathf.Lerp(startLightRotX, target.lightRotationX, p);
                sunLight.transform.eulerAngles = rot;
            }

            RenderSettings.ambientLight = Color.Lerp(startAmbient,    target.ambientColor, p);
            RenderSettings.fogColor     = Color.Lerp(startFog,        target.fogColor,     p);
            RenderSettings.fogDensity   = Mathf.Lerp(startFogDensity, target.fogDensity,   p);

            if (mainCamera != null)
                mainCamera.backgroundColor = Color.Lerp(startCamBg, target.skyTint, p);

            if (skyboxMaterial != null)
            {
                skyboxMaterial.SetColor(PropSkyTint,    Color.Lerp(startSkyTint,  target.skyTint,              p));
                skyboxMaterial.SetColor(PropGround,     Color.Lerp(startGround,   target.groundColor,          p));
                skyboxMaterial.SetFloat(PropExposure,   Mathf.Lerp(startExposure, target.exposure,             p));
                skyboxMaterial.SetFloat(PropAtmosphere, Mathf.Lerp(startAtmos,    target.atmosphereThickness,  p));
                DynamicGI.UpdateEnvironment();
            }

            yield return null;
        }

        ApplyMoodInstant(target);
        transitionRoutine = null;
    }

    // ── Music crossfade ───────────────────────────────────────────────────────
    IEnumerator CrossfadeRoutine(AudioClip nextClip)
    {
        // Pick the inactive source as the next one
        AudioSource nextSource = (activeSource == audioSourceA) ? audioSourceB : audioSourceA;

        if (nextSource == null) yield break;

        // Start new song silently
        nextSource.clip   = nextClip;
        nextSource.loop   = true;
        nextSource.volume = 0f;
        nextSource.Play();

        // Crossfade
        float t = 0f;
        float startVol = activeSource != null ? activeSource.volume : 0f;

        while (t < crossfadeDuration)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / crossfadeDuration);

            if (activeSource != null) activeSource.volume = Mathf.Lerp(startVol, 0f, p);
            nextSource.volume = Mathf.Lerp(0f, 1f, p);

            yield return null;
        }

        // Stop old source cleanly
        if (activeSource != null)
        {
            activeSource.Stop();
            activeSource.clip = null;
        }

        activeSource     = nextSource;
        crossfadeRoutine = null;
    }
}