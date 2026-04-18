using UnityEngine;
using UnityEngine.UI;

public class FightProgress : MonoBehaviour
{
    // ── Your original bar fields (unchanged) ──────────────────────────────────
    [Header("Progress Bar")]
    public Image         progressFill;
    public RectTransform progressSign;
    public RectTransform barRect;

    [Range(0f, 1f)]
    public float progress       = 0.5f;   // starts in the middle
    public float increaseAmount = 0.05f;
    public float decreaseAmount = 0.05f;

    // ── New: result UI ────────────────────────────────────────────────────────
    [Header("Result UI")]
    [Tooltip("Drag your WinLoseUI GameObject here.")]
    public WinLoseUI winLoseUI;

    // ── Score counters (read by WinLoseUI for the victory screen) ─────────────
    public int PerfectCount { get; private set; }
    public int GoodCount    { get; private set; }
    public int MissCount    { get; private set; }

    private bool gameEnded;

    // ═════════════════════════════════════════════════════════════════════════
    void Update()
    {
        // Your original Update — completely unchanged
        progress = Mathf.Clamp01(progress);
        progressFill.fillAmount = progress;
        UpdateIconPosition();
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Called by RhythmFeedbackUI instead of PlayerHit / PlayerMiss.
    /// Moves the bar AND records which kind of hit for the score screen.
    /// </summary>
    public void RegisterResult(string feedback)
    {
        if (gameEnded) return;

        switch (feedback)
        {
            case "Perfect":
                PerfectCount++;
                progress += increaseAmount;
                break;
            case "Good":
                GoodCount++;
                progress += increaseAmount;
                break;
            default:   // "Bad" or "Miss"
                MissCount++;
                progress -= decreaseAmount;
                break;
        }
    }

    // Legacy wrappers — still work if anything calls them directly
    public void PlayerHit()  => RegisterResult("Good");
    public void PlayerMiss() => RegisterResult("Miss");

    // ── Your original icon position logic (unchanged) ─────────────────────────
    void UpdateIconPosition()
    {
        if (progressSign == null || barRect == null) return;

        float barWidth = barRect.rect.width;
        float posX     = (progress - 0.5f) * barWidth;

        Vector2 targetPos = new Vector2(posX, progressSign.anchoredPosition.y);
        progressSign.anchoredPosition = Vector2.Lerp(
            progressSign.anchoredPosition, targetPos, Time.deltaTime * 10f);
    }

    // ── Your original CheckResult logic (win condition unchanged) ─────────────
    public void CheckResult()
    {
        if (gameEnded) return;
        gameEnded = true;

        if (progress >= 0.5f) ShowWin();
        else                   ShowLose();
    }

    void ShowWin()
    {
        Time.timeScale = 0f;                                         // freeze game
        winLoseUI?.ShowVictory(PerfectCount, GoodCount, MissCount);  // show UI
    }

    void ShowLose()
    {
        Time.timeScale = 0f;    // freeze game
        winLoseUI?.ShowDefeat();
    }
}