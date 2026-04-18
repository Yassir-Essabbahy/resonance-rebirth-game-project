using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LaneSpawnerSingle : MonoBehaviour
{
    public enum ScrollDirection { TopToBottom, BottomToTop }

    [Header("Lane References")]
    public RectTransform spawnPoint;
    public RectTransform hitLine;
    public RectTransform notePrefab;
    public RectTransform notesContainer;
    public FightProgress fightProgress;
    public RhythmChartManager chartManager;

    [Header("Movement")]
    public float speed = 100f;
    public ScrollDirection scrollDirection = ScrollDirection.TopToBottom;

    [Header("Judgement Windows (pixels)")]
    public RhythmFeedbackUI feedbackUI;
    public float perfectWindow = 20f;
    public float goodWindow    = 45f;
    public float badWindow     = 80f;

    [Header("Miss Settings")]
    public float missAfter = 120f;
    public bool allNotesSpawned = false;

    [Header("Input")]
    public KeyCode hitKey = KeyCode.Space;

    // ── internals ─────────────────────────────────────────────────────────────
    private readonly List<RectTransform> activeNotes = new();
    private Coroutine hitLineFlashRoutine;

    // ── colours ───────────────────────────────────────────────────────────────
    private static readonly Color ColPerfect = new Color(1f,  0.84f, 0f);
    private static readonly Color ColGood    = new Color(0.2f, 0.9f, 0.3f);
    private static readonly Color ColBad     = new Color(1f,  0.3f, 0.3f);
    private static readonly Color ColMiss    = new Color(0.55f, 0.55f, 0.55f);

    // ═════════════════════════════════════════════════════════════════════════
    void Update()
    {
        MoveAllNotes();
        AutoMissNotes();
        HandleInput();
        if (chartManager != null)
            chartManager.TryFinishChart(fightProgress);
    }

    public bool HasAnyNotes() => activeNotes.Count > 0;

    // ── Spawn ─────────────────────────────────────────────────────────────────
    public void SpawnNote()
    {
        if (notePrefab == null || notesContainer == null || spawnPoint == null) return;

        RectTransform note = Instantiate(notePrefab, notesContainer);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            notesContainer,
            RectTransformUtility.WorldToScreenPoint(null, spawnPoint.position),
            null, out Vector2 localPoint);

        note.anchoredPosition = localPoint;
        note.localScale       = Vector3.zero;
        activeNotes.Add(note);

        StartCoroutine(NoteSpawnAnim(note));
    }

    // ── Movement ──────────────────────────────────────────────────────────────
    void MoveAllNotes()
    {
        float delta    = Mathf.Abs(speed) * Time.deltaTime;
        bool goingDown = scrollDirection == ScrollDirection.TopToBottom;

        for (int i = 0; i < activeNotes.Count; i++)
        {
            RectTransform note = activeNotes[i];
            if (note == null) continue;
            Vector2 pos = note.anchoredPosition;
            pos.y += goingDown ? -delta : delta;
            note.anchoredPosition = pos;
        }
    }

    // ── Auto-miss ─────────────────────────────────────────────────────────────
    void AutoMissNotes()
    {
        if (hitLine == null) return;
        bool goingDown = scrollDirection == ScrollDirection.TopToBottom;
        float missY    = goingDown
            ? hitLine.anchoredPosition.y - missAfter
            : hitLine.anchoredPosition.y + missAfter;

        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            RectTransform note = activeNotes[i];
            if (note == null) { activeNotes.RemoveAt(i); continue; }

            bool isMissed = goingDown
                ? note.anchoredPosition.y < missY
                : note.anchoredPosition.y > missY;

            if (isMissed)
            {
                feedbackUI?.DisplayFeedback("Miss");
                activeNotes.RemoveAt(i);                   // remove before coroutine
                StartCoroutine(NoteMissAnim(note));
            }
        }
    }

    // ── Input ─────────────────────────────────────────────────────────────────
    void HandleInput()
    {
        if (!Input.GetKeyDown(hitKey)) return;
        if (activeNotes.Count == 0) return;

        RectTransform closestNote = GetClosestNoteToHitLine();
        if (closestNote == null) return;

        float distance = Mathf.Abs(closestNote.anchoredPosition.y - hitLine.anchoredPosition.y);

        if (distance <= perfectWindow)
        {
            feedbackUI?.DisplayFeedback("Perfect");
            RegisterHit(closestNote, "Perfect");
        }
        else if (distance <= goodWindow)
        {
            feedbackUI?.DisplayFeedback("Good");
            RegisterHit(closestNote, "Good");
        }
        else if (distance <= badWindow)
        {
            feedbackUI?.DisplayFeedback("Bad");
            RegisterHit(closestNote, "Bad");
        }
        else
        {
            feedbackUI?.DisplayFeedback("Miss");
        }
    }

    void RegisterHit(RectTransform note, string judgment)
    {
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            if (activeNotes[i] == note) { activeNotes.RemoveAt(i); break; }
        }
        StartCoroutine(NoteHitAnim(note, judgment));
        FlashHitLine(judgment);
    }

    RectTransform GetClosestNoteToHitLine()
    {
        if (hitLine == null) return null;
        RectTransform best     = null;
        float         bestDist = float.MaxValue;
        for (int i = 0; i < activeNotes.Count; i++)
        {
            RectTransform note = activeNotes[i];
            if (note == null) continue;
            float dist = Mathf.Abs(note.anchoredPosition.y - hitLine.anchoredPosition.y);
            if (dist < bestDist) { bestDist = dist; best = note; }
        }
        return best;
    }

    // ═════════════════════════════════════════════════════════════════════════
    //  Visual coroutines  — only colour & note-local scale, never hitLine scale
    // ═════════════════════════════════════════════════════════════════════════

    // Pop in: scale 0 → 1, simple and clean
    IEnumerator NoteSpawnAnim(RectTransform note)
    {
        const float duration = 0.12f;
        float t = 0f;
        while (t < duration)
        {
            if (note == null) yield break;
            t += Time.deltaTime;
            float s = Mathf.SmoothStep(0f, 1f, t / duration);
            note.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        if (note != null) note.localScale = Vector3.one;
    }

    // Hit: flash colour, punch scale up then collapse + fade
    IEnumerator NoteHitAnim(RectTransform note, string judgment)
    {
        if (note == null) yield break;

        var img = note.GetComponent<Image>();
        if (img != null)
        {
            img.color = judgment switch
            {
                "Perfect" => ColPerfect,
                "Good"    => ColGood,
                "Bad"     => ColBad,
                _         => Color.white
            };
        }

        // Scale: punch to 1.4, then collapse to 0 while fading
        const float duration = 0.16f;
        const float punchAt  = 0.25f;          // fraction of duration spent punching up
        float t = 0f;

        while (t < duration)
        {
            if (note == null) yield break;
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);

            float s = p < punchAt
                ? Mathf.Lerp(1f,   1.4f, p / punchAt)
                : Mathf.Lerp(1.4f, 0f,  (p - punchAt) / (1f - punchAt));

            note.localScale = new Vector3(s, s, 1f);

            if (img != null)
            {
                Color c = img.color;
                c.a       = p < punchAt ? 1f : Mathf.Lerp(1f, 0f, (p - punchAt) / (1f - punchAt));
                img.color = c;
            }
            yield return null;
        }

        if (note != null) Destroy(note.gameObject);
    }

    // Miss: grey + fade out in place — NO position drift, NO scale fight
    IEnumerator NoteMissAnim(RectTransform note)
    {
        if (note == null) yield break;

        var img = note.GetComponent<Image>();
        if (img != null) img.color = ColMiss;

        const float duration = 0.20f;
        float t = 0f;

        while (t < duration)
        {
            if (note == null) yield break;
            t += Time.deltaTime;
            float p = t / duration;

            // Uniform shrink only — no drift so nothing fights MoveAllNotes
            float s = Mathf.Lerp(1f, 0f, p);
            note.localScale = new Vector3(s, s, 1f);

            if (img != null)
            {
                Color c = img.color;
                c.a       = Mathf.Lerp(1f, 0f, p);
                img.color = c;
            }
            yield return null;
        }

        if (note != null) Destroy(note.gameObject);
    }

    // Hit-line: colour flash ONLY — absolutely no scale change to avoid deformation
    void FlashHitLine(string judgment)
    {
        if (hitLine == null) return;
        if (hitLineFlashRoutine != null) StopCoroutine(hitLineFlashRoutine);
        hitLineFlashRoutine = StartCoroutine(HitLineFlashAnim(judgment));
    }

    IEnumerator HitLineFlashAnim(string judgment)
    {
        var img = hitLine.GetComponent<Image>();
        if (img == null) yield break;

        Color originalColor = img.color;
        Color flashColor    = judgment switch
        {
            "Perfect" => ColPerfect,
            "Good"    => ColGood,
            "Bad"     => ColBad,
            _         => Color.white
        };

        img.color = flashColor;

        const float duration = 0.18f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            img.color = Color.Lerp(flashColor, originalColor, t / duration);
            yield return null;
        }

        img.color           = originalColor;
        hitLineFlashRoutine = null;
    }
}