using UnityEngine;

/// <summary>
/// Attach to your Player. Spawns expanding ring ripples on the ground while walking.
/// Zero assets required — rings are drawn with LineRenderers created in code.
///
/// Setup: attach to Player, done.
/// Tweak 'stepDistance' to match your character's stride.
/// </summary>
public class FootstepRipple : MonoBehaviour
{
    [Header("Step Detection")]
    [Tooltip("How far the player walks between ripples (world units).")]
    public float stepDistance   = 1.4f;

    [Header("Ring")]
    public float maxRadius      = 1.2f;
    public float expandDuration = 0.5f;
    public int   segments       = 32;
    public float lineWidth      = 0.04f;

    [Header("Color")]
    public Color rippleColor    = new Color(1f, 1f, 1f, 0.6f);

    [Header("Ground offset")]
    [Tooltip("Y offset above the player's position so the ring sits on the ground.")]
    public float groundY        = 0.05f;

    // ── internals ─────────────────────────────────────────────────────────────
    private Vector3 lastStepPos;
    private float   distSinceStep = 0f;

    // ═════════════════════════════════════════════════════════════════════════
    void Start() => lastStepPos = transform.position;

    void Update()
    {
        float moved = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(lastStepPos.x,        0, lastStepPos.z));

        distSinceStep += moved;
        lastStepPos    = transform.position;

        if (distSinceStep >= stepDistance)
        {
            distSinceStep = 0f;
            SpawnRipple();
        }
    }

    void SpawnRipple()
    {
        GameObject go = new GameObject("_Ripple");
        go.transform.position = new Vector3(transform.position.x, transform.position.y + groundY, transform.position.z);

        LineRenderer lr            = go.AddComponent<LineRenderer>();
        lr.useWorldSpace           = true;
        lr.positionCount           = segments + 1;
        lr.startWidth              = lineWidth;
        lr.endWidth                = lineWidth;
        lr.loop                    = true;
        lr.shadowCastingMode       = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows          = false;
        lr.material                = new Material(Shader.Find("Sprites/Default"));
        lr.startColor              = rippleColor;
        lr.endColor                = rippleColor;
        lr.numCornerVertices       = 4;

        StartCoroutine(ExpandRipple(go, lr));
    }

    System.Collections.IEnumerator ExpandRipple(GameObject go, LineRenderer lr)
    {
        Vector3 center = go.transform.position;
        float   t      = 0f;

        while (t < expandDuration)
        {
            if (go == null) yield break;
            t += Time.deltaTime;
            float p      = t / expandDuration;
            float radius = Mathf.Lerp(0f, maxRadius, p);
            float alpha  = Mathf.Lerp(rippleColor.a, 0f, p);

            // Draw ring
            for (int i = 0; i <= segments; i++)
            {
                float angle = i / (float)segments * Mathf.PI * 2f;
                lr.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
            }

            Color c = rippleColor; c.a = alpha;
            lr.startColor = c; lr.endColor = c;

            yield return null;
        }

        Destroy(go);
    }
}
