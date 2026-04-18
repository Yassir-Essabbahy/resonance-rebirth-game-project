using UnityEngine;

/// <summary>
/// Bridge between your existing FightProgress and the StoryManager.
/// Attach this to the same GameObject as FightProgress.
///
/// Usage — in your FightProgress.CheckResult(), after the player wins, call:
///
///     GetComponent<FightWinConnector>()?.OnFightWon();
///
/// Or if you prefer, just drag this component in the Inspector and call it directly.
/// </summary>
public class FightWinConnector : MonoBehaviour
{
    [Header("Which fight is this?")]
    [Tooltip("1 = first fight in the world, 2 = second fight, etc.")]
    public int fightNumber = 1;

    [Header("Optional — load scene on win")]
    [Tooltip("Leave empty to stay in current scene after win.")]
    public string returnToSceneName = "";

    // ── State ─────────────────────────────────────────────────────────────────
    private bool alreadyWon = false;

    // ═════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Call this from FightProgress.CheckResult() when the player wins.
    /// </summary>
    public void OnFightWon()
    {
        if (alreadyWon) return;
        alreadyWon = true;

        if (StoryManager.Instance == null)
        {
            Debug.LogWarning("[FightWinConnector] StoryManager not found in scene.");
            return;
        }

        switch (fightNumber)
        {
            case 1:
                StoryManager.Instance.SetFlag(StoryManager.FLAG_FIGHT1_WON);
                break;
            case 2:
                StoryManager.Instance.SetFlag(StoryManager.FLAG_FIGHT2_WON);
                break;
            default:
                StoryManager.Instance.SetFlag($"fight{fightNumber}_won");
                break;
        }

        Debug.Log($"[FightWinConnector] Fight {fightNumber} won — story flag set.");

        if (!string.IsNullOrEmpty(returnToSceneName))
        {
            StartCoroutine(ReturnToSandbox());
        }
    }

    System.Collections.IEnumerator ReturnToSandbox()
    {
        yield return new WaitForSeconds(1.5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(returnToSceneName);
    }
}