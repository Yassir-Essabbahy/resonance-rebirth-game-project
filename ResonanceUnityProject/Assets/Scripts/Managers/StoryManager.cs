using System;
using System.Collections.Generic;
using UnityEngine;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance { get; private set; }

    // ── Events ────────────────────────────────────────────────────────────────
    /// <summary>Fires when the story act advances. Int = new act number (0–3).</summary>
    public static event Action<int> OnActChanged;

    /// <summary>Fires when any flag is set. String = flag name.</summary>
    public static event Action<string> OnFlagSet;

    // ── State ─────────────────────────────────────────────────────────────────
    [Header("Debug — read only")]
    [SerializeField] private int currentAct = 0;
    private readonly HashSet<string> flags = new();

    // ── Story flag constants — use these everywhere ───────────────────────────
    public const string FLAG_INTRO_DONE    = "intro_done";
    public const string FLAG_FIGHT1_WON   = "fight1_won";
    public const string FLAG_NPC2_SPOKEN  = "npc1_spoken";
    public const string FLAG_FIGHT2_WON   = "fight2_won";
    public const string FLAG_GAME_COMPLETE = "game_complete";

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public int CurrentAct => currentAct;

    public void SetFlag(string flag)
    {
        if (flags.Add(flag))
        {
            Debug.Log($"[Story] Flag set: {flag}");
            OnFlagSet?.Invoke(flag);
            CheckActAdvance();
        }
    }

    public bool HasFlag(string flag) => flags.Contains(flag);

    public void AdvanceAct()
    {
        currentAct = Mathf.Min(currentAct + 1, 3);
        Debug.Log($"[Story] Act advanced to {currentAct}");
        OnActChanged?.Invoke(currentAct);
    }

    // ── Internal ──────────────────────────────────────────────────────────────
    void CheckActAdvance()
    {
        // Act 0 → Act 1: intro done
        if (currentAct == 0 && HasFlag(FLAG_INTRO_DONE))
            AdvanceAct();

        // Act 1 → Act 2: first fight won
        else if (currentAct == 1 && HasFlag(FLAG_FIGHT1_WON))
            AdvanceAct();

        // Act 2 → Act 3: second fight won
        else if (currentAct == 2 && HasFlag(FLAG_FIGHT2_WON))
            AdvanceAct();
    }
}