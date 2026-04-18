using UnityEngine;

public class RhythmChartManager : MonoBehaviour
{
    [Header("Lane References")]
    public LaneSpawnerSingle[] lanes;

    [Header("Chart Notes")]
    public ChartNote[] chart;

    [Header("Song Timing")]
    public float songTimer = 0f;
    public bool playOnStart = true;

    [Header("Travel Settings")]
    public float noteTravelTime = 1.5f;

    private int nextNoteIndex = 0;
    private bool isPlaying = false;
    private bool chartFinished = false;

    void Start()
    {
        if (playOnStart)
        {
            StartChart();
        }
    }

    void Update()
    {
        if (!isPlaying) return;
        if (chart == null || chart.Length == 0) return;
        if (lanes == null || lanes.Length == 0) return;

        songTimer += Time.deltaTime;

        while (nextNoteIndex < chart.Length)
        {
            ChartNote nextNote = chart[nextNoteIndex];
            float spawnTime = nextNote.hitTime - noteTravelTime;

            if (songTimer >= spawnTime)
            {
                SpawnChartNote(nextNote);
                nextNoteIndex++;
            }
            else
            {
                break;
            }
        }

        if (nextNoteIndex >= chart.Length)
        {
            for (int i = 0; i < lanes.Length; i++)
            {
                if (lanes[i] != null)
                {
                    lanes[i].allNotesSpawned = true;
                }
            }
        }
    }

    public bool HasMoreNotes()
    {
        return nextNoteIndex < chart.Length;
    }

    public void TryFinishChart(FightProgress fightProgress)
    {
        if (chartFinished) return;
        if (chart == null || chart.Length == 0) return;
        if (lanes == null || lanes.Length == 0) return;
        if (nextNoteIndex < chart.Length) return;

        for (int i = 0; i < lanes.Length; i++)
        {
            LaneSpawnerSingle lane = lanes[i];
            if (lane != null && lane.HasAnyNotes())
            {
                return;
            }
        }

        chartFinished = true;
        Debug.Log("Game Finished");

        if (fightProgress != null)
        {
            fightProgress.CheckResult();
        }
    }

    public void StartChart()
    {
        songTimer = 0f;
        nextNoteIndex = 0;
        isPlaying = true;
        chartFinished = false;
    }

    public void StopChart()
    {
        isPlaying = false;
    }

    void SpawnChartNote(ChartNote note)
    {
        if (note.laneIndex < 0 || note.laneIndex >= lanes.Length)
        {
            Debug.LogWarning($"Invalid lane index: {note.laneIndex}");
            return;
        }

        if (lanes[note.laneIndex] == null)
        {
            Debug.LogWarning($"Lane {note.laneIndex} is null.");
            return;
        }

        lanes[note.laneIndex].SpawnNote();
    }
}
