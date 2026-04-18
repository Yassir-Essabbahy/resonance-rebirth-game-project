using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrequencyGuide : MonoBehaviour
{
    [System.Serializable]
    public class GuideTarget
    {
        public string activateOnFlag;
        public Transform target;
        public float deactivateRange = 4f;

        [HideInInspector] public bool activated = false;
        [HideInInspector] public bool completed = false;
    }

    [Header("References")]
    public Transform player;

    [Header("Guide Targets")]
    public List<GuideTarget> guideTargets = new List<GuideTarget>();

    [Header("Wave Shape")]
    public float frequency = 2.5f;
    public float amplitude = 0.6f;
    public float waveSpeed = 2.2f;
    public int segments = 40;
    public float lineHeight = 0.8f;

    [Header("Appearance")]
    public float lineWidth = 0.06f;
    public Color lineColor = new Color(0.75f, 0.55f, 1.00f, 1f);

    private LineRenderer lr;
    private GuideTarget currentTarget = null;

    private bool isActive = false;
    private float alpha = 0f;
    private float wavePhase = 0f;
    private Coroutine fadeRoutine;

    void Awake()
    {
        lr = gameObject.AddComponent<LineRenderer>();
        lr.positionCount = segments;
        lr.useWorldSpace = true;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth * 0.4f;
        lr.numCornerVertices = 4;
        lr.numCapVertices = 4;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        lr.material = new Material(Shader.Find("Sprites/Default"));

        SetAlpha(0f);
    }

    void OnEnable() => StoryManager.OnFlagSet += OnFlagSet;
    void OnDisable() => StoryManager.OnFlagSet -= OnFlagSet;

    void OnFlagSet(string flag)
    {
        foreach (var guide in guideTargets)
        {
            if (!guide.completed && guide.activateOnFlag == flag)
            {
                currentTarget = guide;
                currentTarget.activated = true;
                Activate();
                break;
            }
        }
    }

    void Activate()
    {
        if (currentTarget == null || currentTarget.target == null) return;

        isActive = true;
        lr.positionCount = segments;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(1f, 1.2f));
    }

    void Deactivate()
    {
        if (!isActive || currentTarget == null) return;

        currentTarget.completed = true;
        isActive = false;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeAndDisableRoutine());
    }

    void Update()
    {
        if (!isActive || player == null || currentTarget == null || currentTarget.target == null)
            return;

        float dist = Vector3.Distance(player.position, currentTarget.target.position);

        if (dist <= currentTarget.deactivateRange)
        {
            Deactivate();
            return;
        }

        wavePhase += Time.deltaTime * waveSpeed;
        DrawWave(player.position, currentTarget.target.position);
    }

    void DrawWave(Vector3 playerPos, Vector3 targetPos)
    {
        Vector3 start = playerPos + Vector3.up * lineHeight;
        Vector3 end = targetPos + Vector3.up * lineHeight;

        Vector3 forward = (end - start).normalized;
        Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;

        for (int i = 0; i < segments; i++)
        {
            float t = (float)i / (segments - 1);
            float wave = Mathf.Sin(t * frequency * Mathf.PI * 2f - wavePhase);
            float taper = Mathf.Sin(t * Mathf.PI);
            float disp = wave * amplitude * taper;

            Vector3 pos = Vector3.Lerp(start, end, t) + right * disp;
            lr.SetPosition(i, pos);
        }

        SetAlpha(alpha);
    }

    void SetAlpha(float a)
    {
        alpha = a;
        Color c1 = lineColor;
        c1.a = a;

        Color c2 = lineColor;
        c2.a = a * 0.2f;

        lr.startColor = c1;
        lr.endColor = c2;
    }

    IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        float startAlpha = alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, t / duration));
            yield return null;
        }

        SetAlpha(targetAlpha);
        fadeRoutine = null;
    }

    IEnumerator FadeAndDisableRoutine()
    {
        yield return StartCoroutine(FadeRoutine(0f, 0.8f));
        lr.positionCount = 0;
        fadeRoutine = null;
    }
}