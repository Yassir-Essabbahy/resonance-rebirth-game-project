using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;


public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup menuGroup;   // the whole menu fades in

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings Panel (simple)")]
    [SerializeField] private GameObject settingsPanel;  // optional, assign if you have one

    [Header("Transition")]
    [SerializeField] private Image    fadeOverlay;       // full-screen black Image
    [SerializeField] private string   gameSceneName = "GameplayScene";
    [SerializeField] private float    fadeInDuration  = 1.4f;
    [SerializeField] private float    fadeOutDuration = 1.0f;

    // ─────────────────────────────────────────────────────────────
    void Start()
    {
        // Start invisible
        if (menuGroup)    menuGroup.alpha = 0f;
        if (fadeOverlay)  SetAlpha(fadeOverlay, 1f);
        if (settingsPanel) settingsPanel.SetActive(false);

        // Wire up buttons
        startButton?.onClick.AddListener(OnStart);
        settingsButton?.onClick.AddListener(OnSettings);
        quitButton?.onClick.AddListener(OnQuit);

        // Fade in
        StartCoroutine(FadeIn());
    }

    // ─────────────────────────────────────────────────────────────
    //  Button callbacks
    // ─────────────────────────────────────────────────────────────
    private void OnStart()
    {
       OpeningSequence opening = FindObjectOfType<OpeningSequence>();
       opening.PlayOpening();
    }

    private void OnSettings()
    {
        if (settingsPanel)
            settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    private void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ─────────────────────────────────────────────────────────────
    //  Transitions
    // ─────────────────────────────────────────────────────────────
    private IEnumerator FadeIn()
    {
        // Fade black overlay out
        yield return StartCoroutine(FadeImage(fadeOverlay, 1f, 0f, 0.8f));
        // Fade menu group in
        yield return StartCoroutine(FadeCanvasGroup(menuGroup, 0f, 1f, fadeInDuration));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        // Disable buttons so player can't click twice
        startButton.interactable    = false;
        settingsButton.interactable = false;
        quitButton.interactable     = false;

        // Fade everything to black
        yield return StartCoroutine(FadeCanvasGroup(menuGroup, 1f, 0f, fadeOutDuration * 0.6f));
        yield return StartCoroutine(FadeImage(fadeOverlay, 0f, 1f, fadeOutDuration));

        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    // ─────────────────────────────────────────────────────────────
    //  Helpers
    // ─────────────────────────────────────────────────────────────
    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.alpha = from;
        while (t < 1f)
        {
            t      += Time.deltaTime / dur;
            cg.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }
        cg.alpha = to;
    }

    private IEnumerator FadeImage(Image img, float from, float to, float dur)
    {
        if (img == null) yield break;
        float t = 0f;
        Color c = img.color;
        while (t < 1f)
        {
            t     += Time.deltaTime / dur;
            c.a    = Mathf.Lerp(from, to, t);
            img.color = c;
            yield return null;
        }
        c.a = to; img.color = c;
    }

    private void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        Color c = img.color; c.a = a; img.color = c;
    }
}


