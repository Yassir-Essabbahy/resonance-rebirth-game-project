using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// RhythmChartManager – upgraded for Feel Invincible fight
///
/// NEW vs original:
///   • missCount / maxMisses (10) – lose condition
///   • OnMiss() – call this from your note-hit evaluator whenever
///     the player misses a note (same place you'd deduct HP, etc.)
///   • GlitchStop() – pitches down + chops the AudioSource like a
///     cartridge-pull, then calls WinLoseUI.ShowDefeat()
///   • WinLoseUI reference wired in Inspector
/// </summary>
public class RhythmChartManager : MonoBehaviour
{
    // ── existing fields ────────────────────────────────────────────────────
    [Header("Lane References")]
    public LaneSpawnerSingle[] lanes;

    [Header("Chart Notes")]
    public ChartNote[] chart;

    [Header("Song Timing")]
    public float songTimer  = 0f;
    public bool  playOnStart = true;

    [Header("Travel Settings")]
    public float noteTravelTime = 1.5f;

    // ── NEW: miss / lose ───────────────────────────────────────────────────
    [Header("── Miss / Lose ──────────────────────────────")]
    [Tooltip("How many misses before the player loses. Default: 10")]
    public int maxMisses = 10;

    [Tooltip("Drag your main music AudioSource here so we can glitch-stop it on defeat.")]
    public AudioSource musicSource;

    [Tooltip("Drag your WinLoseUI component here.")]
    public WinLoseUI winLoseUI;

    // ── NEW: miss counter (read-only in Inspector) ─────────────────────────
    [Header("── Read-Only ────────────────────────────────")]
    [SerializeField] private int missCount = 0;

    // ── private state ──────────────────────────────────────────────────────
    private int  nextNoteIndex = 0;
    private bool isPlaying     = false;
    private bool chartFinished = false;
    private bool defeatTriggered = false;   // guard so we only lose once

    // ══════════════════════════════════════════════════════════════════════
void Start()
{
    // Always load the chart directly
    chart = RhythmChart_FeelInvincible.GetChart();
        SortChartByHitTime();

    if (playOnStart)
    {
        StartChart();
    }
}

    void Update()
    {
        if (!isPlaying) return;
        if (chart  == null || chart.Length  == 0) return;
        if (lanes  == null || lanes.Length  == 0) return;

        songTimer += Time.deltaTime;

        while (nextNoteIndex < chart.Length)
        {
            ChartNote nextNote = chart[nextNoteIndex];
            float spawnTime    = nextNote.hitTime - noteTravelTime;

            if (songTimer >= spawnTime)
            {
                SpawnChartNote(nextNote);
                nextNoteIndex++;
            }
            else { break; }
        }

        if (nextNoteIndex >= chart.Length)
        {
            for (int i = 0; i < lanes.Length; i++)
                if (lanes[i] != null)
                    lanes[i].allNotesSpawned = true;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  PUBLIC API
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Call this from your note evaluator every time the player misses.
    /// </summary>
    public void OnMiss()
    {
        if (defeatTriggered) return;

        missCount++;

        if (missCount >= maxMisses)
            TriggerDefeat();
    }

    public bool HasMoreNotes() => nextNoteIndex < chart.Length;

    public void TryFinishChart(FightProgress fightProgress)
    {
        if (chartFinished)     return;
        if (defeatTriggered)   return;
        if (chart  == null || chart.Length  == 0) return;
        if (lanes  == null || lanes.Length  == 0) return;
        if (nextNoteIndex < chart.Length)          return;

        for (int i = 0; i < lanes.Length; i++)
        {
            LaneSpawnerSingle lane = lanes[i];
            if (lane != null && lane.HasAnyNotes()) return;
        }

        chartFinished = true;
        Debug.Log("[RhythmChart] Chart finished – checking result.");

        fightProgress?.CheckResult();
    }

    public void StartChart()
    {
        songTimer       = 0f;
        nextNoteIndex   = 0;
        missCount       = 0;
        isPlaying       = true;
        chartFinished   = false;
        defeatTriggered = false;
        SortChartByHitTime();
    }

    public void StopChart() => isPlaying = false;

    // ══════════════════════════════════════════════════════════════════════
    //  DEFEAT – glitch stop → ShowDefeat
    // ══════════════════════════════════════════════════════════════════════

    void TriggerDefeat()
    {
        if (defeatTriggered) return;
        defeatTriggered = true;
        isPlaying       = false;

        Debug.Log("[RhythmChart] Player lost – 10 misses reached.");

        StartCoroutine(GlitchStop());
    }

    /// <summary>
    /// Simulates a "cartridge pull" / USO-style glitch:
    ///   pitch spikes briefly → drops fast → audio cuts → defeat screen.
    /// </summary>
    IEnumerator GlitchStop()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            float originalPitch  = musicSource.pitch;
            float originalVolume = musicSource.volume;

            // 1. Tiny pitch spike (tape-stretch feel)
            float spikeTimer = 0f;
            while (spikeTimer < 0.06f)
            {
                spikeTimer        += Time.unscaledDeltaTime;
                musicSource.pitch  = Mathf.Lerp(originalPitch, originalPitch + 0.25f,
                                                spikeTimer / 0.06f);
                yield return null;
            }

            // 2. Pitch + volume crash down
            float crashTimer = 0f;
            float crashDur   = 0.22f;
            while (crashTimer < crashDur)
            {
                crashTimer        += Time.unscaledDeltaTime;
                float t            = Mathf.Clamp01(crashTimer / crashDur);
                musicSource.pitch  = Mathf.Lerp(originalPitch + 0.25f, -0.4f, t);
                musicSource.volume = Mathf.Lerp(originalVolume,          0f,   t);
                yield return null;
            }

            // 3. Stutter chop (3 rapid toggles like a skipping CD)
            for (int i = 0; i < 3; i++)
            {
                musicSource.volume = 0.15f;
                yield return new WaitForSecondsRealtime(0.04f);
                musicSource.volume = 0f;
                yield return new WaitForSecondsRealtime(0.04f);
            }

            // 4. Hard stop & reset pitch so the source is clean for the next scene
            musicSource.Stop();
            musicSource.pitch  = originalPitch;
            musicSource.volume = originalVolume;
        }

        // Small pause so the silence lands before the UI slams in
        yield return new WaitForSecondsRealtime(0.18f);

        // 5. Hand off to the defeat screen
        //    WinLoseUI.ShowDefeat() handles the red flash + glitch text
        winLoseUI?.ShowDefeat();
    }

    // ══════════════════════════════════════════════════════════════════════
    //  PRIVATE HELPERS
    // ══════════════════════════════════════════════════════════════════════

    void SpawnChartNote(ChartNote note)
    {
        if (note.laneIndex < 0 || note.laneIndex >= lanes.Length)
        {
            Debug.LogWarning($"[RhythmChart] Invalid lane index: {note.laneIndex}");
            return;
        }
        if (lanes[note.laneIndex] == null)
        {
            Debug.LogWarning($"[RhythmChart] Lane {note.laneIndex} is null.");
            return;
        }

        lanes[note.laneIndex].SpawnNote();
    }

    void SortChartByHitTime()
    {
        if (chart == null || chart.Length < 2) return;

        Array.Sort(chart, (left, right) =>
        {
            if (left == null && right == null) return 0;
            if (left == null) return 1;
            if (right == null) return -1;

            int timeComparison = left.hitTime.CompareTo(right.hitTime);
            if (timeComparison != 0) return timeComparison;

            return left.laneIndex.CompareTo(right.laneIndex);
        });
    }
}