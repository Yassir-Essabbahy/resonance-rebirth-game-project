using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpeningSequence : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────────────
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI actText;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI subtitleText;

    [Header("UI")]
    [SerializeField] private Image dividerLine;
    [SerializeField] private Image fadeOverlay;

    [Header("Menu")]
    [SerializeField] private GameObject menuUI; // Main Menu Canvas

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip heartbeatClip;
    [SerializeField] private AudioClip whooshClip;
    [SerializeField] private AudioClip toneClip;

    [Header("Settings")]
    [SerializeField] private string nextSceneName = "Gameplay";
    [SerializeField] private float dividerWidth = 200f;

    private bool hasStarted = false;

    // ─────────────────────────────────────────────────────────────
    void Start()
    {
        // Prepare visuals but DO NOT start sequence
        SetAlpha(actText, 0f);
        SetAlpha(titleText, 0f);
        SetAlpha(subtitleText, 0f);

        SetAlpha(fadeOverlay, 1f);
        SetDividerWidth(0f);
    }

    // ─────────────────────────────────────────────────────────────
    // Called by Start Button
    // ─────────────────────────────────────────────────────────────
    public void PlayOpening()
    {
        if (hasStarted) return;

        hasStarted = true;

        // Hide Menu
        if (menuUI != null)
            menuUI.SetActive(false);

        // Start sequence
        StartCoroutine(PlaySequence());
    }

    // ─────────────────────────────────────────────────────────────
    // Main Sequence
    // ─────────────────────────────────────────────────────────────
    private IEnumerator PlaySequence()
    {
        // Fade from black
        yield return StartCoroutine(FadeImage(fadeOverlay, 1f, 0f, 1.0f));

        // Heartbeats
        for (int i = 0; i < 4; i++)
        {
            PlaySound(heartbeatClip, 0.2f + i * 0.05f);
            yield return new WaitForSeconds(0.9f);
        }

        yield return new WaitForSeconds(0.5f);

        // ACT text
        PlaySound(whooshClip, 0.5f);
        yield return StartCoroutine(FadeText(actText, 0f, 1f, 1.8f));

        yield return new WaitForSeconds(0.4f);

        // Divider expands
        yield return StartCoroutine(ExpandDivider(dividerWidth, 1.2f));

        yield return new WaitForSeconds(0.5f);

        // Title text
        PlaySound(whooshClip, 0.4f);
        PlaySound(toneClip, 0.3f);

        yield return StartCoroutine(FadeText(titleText, 0f, 1f, 2.2f));

        yield return new WaitForSeconds(0.8f);

        // Subtitle
        yield return StartCoroutine(FadeText(subtitleText, 0f, 1f, 1.5f));

        yield return new WaitForSeconds(2.5f);

        // Fade to black
        yield return StartCoroutine(FadeImage(fadeOverlay, 0f, 1f, 2.5f));

        yield return new WaitForSeconds(0.5f);

        // Load next scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }

    // ─────────────────────────────────────────────────────────────
    // Fade Text
    // ─────────────────────────────────────────────────────────────
    private IEnumerator FadeText(TextMeshProUGUI tmp, float from, float to, float duration)
    {
        if (tmp == null) yield break;

        float t = 0f;
        Color c = tmp.color;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            c.a = Mathf.Lerp(from, to, t);
            tmp.color = c;
            yield return null;
        }

        c.a = to;
        tmp.color = c;
    }

    // ─────────────────────────────────────────────────────────────
    // Fade Image
    // ─────────────────────────────────────────────────────────────
    private IEnumerator FadeImage(Image img, float from, float to, float duration)
    {
        if (img == null) yield break;

        float t = 0f;
        Color c = img.color;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            c.a = Mathf.Lerp(from, to, t);
            img.color = c;
            yield return null;
        }

        c.a = to;
        img.color = c;
    }

    // ─────────────────────────────────────────────────────────────
    // Divider Animation
    // ─────────────────────────────────────────────────────────────
    private IEnumerator ExpandDivider(float targetWidth, float duration)
    {
        if (dividerLine == null) yield break;

        float t = 0f;
        var rt = dividerLine.rectTransform;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;

            float w = Mathf.Lerp(0f, targetWidth, EaseOut(t));
            rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);

            yield return null;
        }

        rt.sizeDelta = new Vector2(targetWidth, rt.sizeDelta.y);
    }

    // ─────────────────────────────────────────────────────────────
    // Utilities
    // ─────────────────────────────────────────────────────────────
    private void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (audioSource == null || clip == null) return;

        audioSource.PlayOneShot(clip, volume);
    }

    private void SetAlpha(TextMeshProUGUI tmp, float a)
    {
        if (tmp == null) return;

        Color c = tmp.color;
        c.a = a;
        tmp.color = c;
    }

    private void SetAlpha(Image img, float a)
    {
        if (img == null) return;

        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    private void SetDividerWidth(float w)
    {
        if (dividerLine == null) return;

        var rt = dividerLine.rectTransform;
        rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);
    }

    private float EaseOut(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }
}