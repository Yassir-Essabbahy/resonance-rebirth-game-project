using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

// ═══════════════════════════════════════════════════════════════
//  MenuButton.cs  —  hover feedback for any button
//  Attach to each Button GameObject alongside its Button component
// ═══════════════════════════════════════════════════════════════
public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                         IPointerDownHandler, IPointerUpHandler
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Color normalColor  = new Color(1f,1f,1f,0.45f);
    [SerializeField] private Color hoverColor   = new Color(1f,1f,1f,1.00f);

    [Header("Dash Line (optional)")]
    [Tooltip("A thin horizontal RectTransform Image that slides out on hover")]
    [SerializeField] private RectTransform dashLine;
    [SerializeField] private float dashWidth = 20f;

    [Header("Slide Offset")]
    [SerializeField] private float hoverSlide = 6f;   // pixels to slide right on hover

    private Vector2      _startPos;
    private Coroutine    _anim;

    void Start()
    {
        if (label)    label.color = normalColor;
        if (dashLine) SetDashWidth(dashLine, 0f);
        _startPos = GetComponent<RectTransform>().anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData _)
    {
        RestartAnim(true);
    }

    public void OnPointerExit(PointerEventData _)
    {
        RestartAnim(false);
    }

    public void OnPointerDown(PointerEventData _)
    {
        // Tiny press-down scale
        transform.localScale = Vector3.one * 0.96f;
    }

    public void OnPointerUp(PointerEventData _)
    {
        transform.localScale = Vector3.one;
    }

    private void RestartAnim(bool hovering)
    {
        if (_anim != null) StopCoroutine(_anim);
        _anim = StartCoroutine(Animate(hovering));
    }

    private IEnumerator Animate(bool hovering)
    {
        Color   fromColor = label ? label.color : normalColor;
        Color   toColor   = hovering ? hoverColor : normalColor;

        float   fromDash  = dashLine ? dashLine.sizeDelta.x : 0f;
        float   toDash    = hovering ? dashWidth : 0f;

        var rt = GetComponent<RectTransform>();
        float   fromX     = rt.anchoredPosition.x;
        float   toX       = hovering ? _startPos.x + hoverSlide : _startPos.x;

        float t = 0f, dur = 0.22f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = EaseOut(Mathf.Clamp01(t));

            if (label) label.color = Color.Lerp(fromColor, toColor, e);
            if (dashLine) SetDashWidth(dashLine, Mathf.Lerp(fromDash, toDash, e));
            rt.anchoredPosition = new Vector2(Mathf.Lerp(fromX, toX, e), rt.anchoredPosition.y);
            yield return null;
        }
    }

    private void SetDashWidth(RectTransform rt, float w)
    {
        rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);
    }

    private float EaseOut(float t) { return 1f - (1f-t)*(1f-t); }
}
