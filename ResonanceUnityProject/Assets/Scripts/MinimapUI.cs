using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fixed MinimapUI — camera follows the player, dots track correctly.
///
/// ── SETUP (follow exactly) ──────────────────────────────────────────────────
///
///  1. RENDER TEXTURE (IMPORTANT FIX FOR THE DEPTH BUFFER WARNING):
///     Project panel → right-click → Create → Render Texture
///     In the Inspector set:
///       • Size: 256 × 256
///       • Depth Buffer: "At least 16 bits depth" ← this fixes the warning
///     Assign this texture to both MinimapCamera's "Output Texture" slot
///     AND to the Raw Image's "Texture" slot.
///
///  2. MINIMAP CAMERA (MinimapCamera in your hierarchy — already correct):
///     Rotation      = (90, 0, 0)   ← looking straight down  ✓
///     Projection    = Orthographic  ✓
///     Size          = 30            ✓
///     Clear Flags   = Solid Color, Background = black  ✓
///     Output Texture = your RenderTexture (from step 1)
///     ⚠ Do NOT assign a Target Display — leave it as RenderTexture only.
///
///  3. CANVAS HIERARCHY:
///     UICanvas (Screen Space - Overlay)
///       └─ Circular Mask  (Image with Mask component, Knob sprite, ~180×180)
///            └─ MinimapUI  ← attach this script here (RawImage, same size)
///
///  4. DRAG SLOTS in Inspector:
///     • minimapCamera  = MinimapCamera
///     • playerTransform = Player
///     • enemyTransforms / npcTransforms = fill as needed
/// </summary>
public class MinimapUI : MonoBehaviour
{
    [Header("Minimap Camera")]
    public Camera    minimapCamera;
    [Tooltip("Height above the player the camera hovers.")]
    public float     cameraHeight = 25f;

    [Header("Tracked objects")]
    public Transform   playerTransform;
    public Transform[] enemyTransforms;
    public Transform[] npcTransforms;

    [Header("Dot sizes (pixels on the minimap)")]
    public float playerDotSize = 12f;
    public float enemyDotSize  = 9f;
    public float npcDotSize    = 7f;

    [Header("Colors")]
    public Color playerColor = Color.white;
    public Color enemyColor  = new Color(1f, 0.25f, 0.25f);
    public Color npcColor    = new Color(1f, 0.90f, 0.30f);

    // ── internals ──────────────────────────────────────────────────────────────
    private RectTransform rt;
    private GameObject    playerDot;
    private GameObject[]  enemyDots;
    private GameObject[]  npcDots;

    // ══════════════════════════════════════════════════════════════════════════
    void Start()
    {
        rt = GetComponent<RectTransform>();

        playerDot = CreateDot("PlayerDot", playerColor, playerDotSize);
        enemyDots = CreateDots("EnemyDot", enemyColor, enemyDotSize, enemyTransforms?.Length ?? 0);
        npcDots   = CreateDots("NPCDot",   npcColor,   npcDotSize,   npcTransforms?.Length  ?? 0);
    }

    void LateUpdate()
    {
        if (minimapCamera == null || playerTransform == null) return;

        // ── KEY FIX: camera follows the player ────────────────────────────────
        // Keep X/Z locked to player, keep Y at a fixed height above them.
        Vector3 camPos = minimapCamera.transform.position;
        camPos.x = playerTransform.position.x;
        camPos.z = playerTransform.position.z;
        camPos.y = playerTransform.position.y + cameraHeight;
        minimapCamera.transform.position = camPos;

        // ── Update dots ───────────────────────────────────────────────────────
        UpdateDot(playerDot, playerTransform);

        if (enemyTransforms != null)
            for (int i = 0; i < enemyTransforms.Length; i++)
                UpdateDot(enemyDots?[i], enemyTransforms[i]);

        if (npcTransforms != null)
            for (int i = 0; i < npcTransforms.Length; i++)
                UpdateDot(npcDots?[i], npcTransforms[i]);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────
    void UpdateDot(GameObject dot, Transform tracked)
    {
        if (dot == null || tracked == null || minimapCamera == null) return;

        Vector3 vp = minimapCamera.WorldToViewportPoint(tracked.position);

        // Only show the dot when it's within the camera's view
        bool onMap = vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f && vp.z > 0f;
        dot.SetActive(onMap);
        if (!onMap) return;

        // Convert viewport (0–1) → RectTransform local space
        RectTransform dotRt   = dot.GetComponent<RectTransform>();
        Vector2       mapSize = rt.rect.size;
        dotRt.anchoredPosition = new Vector2(
            (vp.x - 0.5f) * mapSize.x,
            (vp.y - 0.5f) * mapSize.y);
    }

    GameObject CreateDot(string name, Color color, float size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);

        RectTransform drt = go.AddComponent<RectTransform>();
        drt.sizeDelta  = new Vector2(size, size);
        drt.anchorMin  = drt.anchorMax = new Vector2(0.5f, 0.5f);
        drt.pivot      = new Vector2(0.5f, 0.5f);

        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        // Assign a circle sprite here if you have one:
        // img.sprite = Resources.Load<Sprite>("circle");
        return go;
    }

    GameObject[] CreateDots(string prefix, Color color, float size, int count)
    {
        var dots = new GameObject[count];
        for (int i = 0; i < count; i++)
            dots[i] = CreateDot($"{prefix}_{i}", color, size);
        return dots;
    }
}