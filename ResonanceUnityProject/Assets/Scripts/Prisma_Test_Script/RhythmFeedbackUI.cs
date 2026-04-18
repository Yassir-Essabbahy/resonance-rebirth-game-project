using UnityEngine;
using TMPro;
using System.Collections;

public class RhythmFeedbackUI : MonoBehaviour
{
    public TMP_Text feedBackUi;
    public float feedbackDisplayTime = 0.5f;
    public FightProgress fightProgress;

    [Header("Combo")]
    public RhythmComboUI comboUI;

    // ── colours ───────────────────────────────────────────────────────────────
    private static readonly Color ColPerfect = new Color(1f, 0.84f, 0f);
    private static readonly Color ColGood    = Color.green;
    private static readonly Color ColBad     = Color.red;
    private static readonly Color ColMiss    = Color.grey;

    // ── state ─────────────────────────────────────────────────────────────────
    private Coroutine currentRoutine;
    private Vector2   basePos;
    private bool      basePosSet;

    // ═════════════════════════════════════════════════════════════════════════
    public void DisplayFeedback(string feedback)
    {
        ApplyGameLogic(feedback);

        if (feedBackUi == null) return;

        if (!basePosSet)
        {
            basePos    = feedBackUi.rectTransform.anchoredPosition;
            basePosSet = true;
        }

        if (currentRoutine != null) StopCoroutine(currentRoutine);

        feedBackUi.rectTransform.localScale       = Vector3.zero;
        feedBackUi.rectTransform.anchoredPosition = basePos;

        currentRoutine = StartCoroutine(FeedbackRoutine(feedback));
    }

    void ApplyGameLogic(string feedback)
    {
        bool isHit = feedback == "Perfect" || feedback == "Good";

        // ── ONLY CHANGE FROM YOUR ORIGINAL ────────────────────────────────────
        // Was: if (isHit) fightProgress.PlayerHit(); else fightProgress.PlayerMiss();
        // Now: passes the full string so FightProgress counts Perfects separately
        if (fightProgress != null)
            fightProgress.RegisterResult(feedback);
        // ──────────────────────────────────────────────────────────────────────

        if (comboUI != null)
        {
            if (isHit) comboUI.OnHit();
            else       comboUI.OnMiss();
        }
    }

    // Everything below is identical to your original ──────────────────────────

    IEnumerator FeedbackRoutine(string feedback)
    {
        RectTransform rt = feedBackUi.rectTransform;

        Color baseColor;
        float punchScale;
        bool  doShake;

        switch (feedback)
        {
            case "Perfect":
                baseColor  = ColPerfect;
                punchScale = 1.55f;
                doShake    = false;
                break;
            case "Good":
                baseColor  = ColGood;
                punchScale = 1.3f;
                doShake    = false;
                break;
            case "Bad":
                baseColor  = ColBad;
                punchScale = 1.15f;
                doShake    = true;
                break;
            default: // Miss
                baseColor  = ColMiss;
                punchScale = 1.1f;
                doShake    = true;
                break;
        }

        feedBackUi.text  = feedback;
        feedBackUi.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);
        feedBackUi.gameObject.SetActive(true);

        float totalTime = feedbackDisplayTime;
        float punchIn   = 0.10f;
        float punchOut  = 0.08f;
        float fadeStart = totalTime * 0.55f;
        float floatDist = 35f;
        float t         = 0f;

        while (t < totalTime)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / totalTime);

            float s;
            if (t < punchIn)
                s = Mathf.SmoothStep(0f, punchScale, t / punchIn);
            else if (t < punchIn + punchOut)
                s = Mathf.SmoothStep(punchScale, 1f, (t - punchIn) / punchOut);
            else
                s = 1f;
            rt.localScale = new Vector3(s, s, 1f);

            float floatY = basePos.y + floatDist * Mathf.SmoothStep(0f, 1f, progress);

            float shakeX = 0f;
            if (doShake && t < 0.28f)
                shakeX = Mathf.Sin(t * 130f) * 9f * (1f - t / 0.28f);

            rt.anchoredPosition = new Vector2(basePos.x + shakeX, floatY);

            float alpha = t >= fadeStart
                ? Mathf.SmoothStep(1f, 0f, (t - fadeStart) / (totalTime - fadeStart))
                : 1f;
            feedBackUi.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        feedBackUi.gameObject.SetActive(false);
        rt.localScale       = Vector3.one;
        rt.anchoredPosition = basePos;
        currentRoutine      = null;
    }
}