using UnityEngine;

public class InteractPulse : MonoBehaviour
{
    public static InteractPulse Instance;

    [Header("Offset above NPC")]
    public Vector3 worldOffset = new Vector3(0, 2.2f, 0);

    [Header("Animation")]
    public float fadeSpeed = 8f;
    public float breatheSpeed = 2f;
    public float breatheAmount = 0.08f;

    private RectTransform rt;
    private CanvasGroup cg;
    private Camera cam;
    private Vector3 baseScale;

    private Transform target;

    void Awake()
    {
        Instance = this;

        rt = GetComponent<RectTransform>();
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

        cam = Camera.main;
        baseScale = transform.localScale;

        gameObject.SetActive(false);
    }

    void Update()
    {
        if (target == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(target.position + worldOffset);
        rt.position = screenPos;

        // fade in
        cg.alpha = Mathf.Lerp(cg.alpha, 1f, Time.deltaTime * fadeSpeed);

        // breathing
        float breathe = 1f + Mathf.Sin(Time.time * breatheSpeed) * breatheAmount;
        transform.localScale = baseScale * breathe;
    }

    // ─────────────────────────────
    // PUBLIC API
    // ─────────────────────────────

    public static void Show(Transform t)
    {
        if (Instance == null) return;

        Instance.target = t;
        Instance.gameObject.SetActive(true);
        Instance.cg.alpha = 0f;
    }

    public static void Hide()
    {
        if (Instance == null) return;

        Instance.target = null;
        Instance.gameObject.SetActive(false);
    }

    public void OnPressed()
    {
        StartCoroutine(PressAnim());
    }

    System.Collections.IEnumerator PressAnim()
    {
        float t = 0f;
        float dur = 0.12f;

        while (t < dur)
        {
            t += Time.deltaTime;
            float p = t / dur;

            float s = 1f + Mathf.Sin(p * Mathf.PI) * 0.4f;
            transform.localScale = baseScale * s;

            yield return null;
        }
    }
}