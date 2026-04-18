using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to your Main Camera.
/// Call CameraShake.Instance.Shake(intensity, duration) from anywhere.
///
/// Pre-wired shake presets:
///   CameraShake.Instance.ShakeMiss()      — on rhythm miss
///   CameraShake.Instance.ShakeFightStart() — when entering fight
///   CameraShake.Instance.ShakeActChange() — on world mood transition
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("Multiplier applied to all shake calls. 1 = normal.")]
    public float globalMultiplier = 1f;

    private Vector3   originPos;
    private Coroutine shakeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance  = this;
        originPos = transform.localPosition;
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void Shake(float intensity, float duration)
    {
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine(intensity * globalMultiplier, duration));
    }

    public void ShakeMiss()       => Shake(0.06f, 0.18f);
    public void ShakeFightStart() => Shake(0.22f, 0.45f);
    public void ShakeActChange()  => Shake(0.10f, 0.30f);

    // ── Coroutine ─────────────────────────────────────────────────────────────
    IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float decay = 1f - (t / duration);
            transform.localPosition = originPos + (Vector3)Random.insideUnitCircle * intensity * decay;
            yield return null;
        }
        transform.localPosition = originPos;
        shakeRoutine = null;
    }
}
