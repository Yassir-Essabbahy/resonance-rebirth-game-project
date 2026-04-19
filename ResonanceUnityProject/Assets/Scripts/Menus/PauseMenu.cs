using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Pause Panel")]
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private Image       dimOverlay;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    [Header("Settings Panel (optional)")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Transition")]
    [SerializeField] private Image  fadeOverlay;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Settings")]
    [SerializeField] private float animDuration = 0.25f;

    private bool _isPaused = false;

    void Awake()
    {
        HidePanelInstant();

        if (fadeOverlay)   SetAlpha(fadeOverlay, 0f);
        if (settingsPanel) settingsPanel.SetActive(false);

        resumeButton?.onClick.AddListener(Resume);
        settingsButton?.onClick.AddListener(OnSettings);
        mainMenuButton?.onClick.AddListener(OnMainMenu);
        quitButton?.onClick.AddListener(OnQuit);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused) Resume();
            else           Pause();
        }
    }

    public void Pause()
    {
        if (_isPaused) return;
        _isPaused      = true;
        Time.timeScale = 0f;
        if (settingsPanel) settingsPanel.SetActive(false);
        StopAllCoroutines();
        StartCoroutine(AnimateIn());
    }

    public void Resume()
    {
        if (!_isPaused) return;
        StopAllCoroutines();
        StartCoroutine(AnimateOut(() =>
        {
            _isPaused      = false;
            Time.timeScale = 1f;
        }));
    }

    private void OnSettings()
    {
        if (settingsPanel)
            settingsPanel.SetActive(!settingsPanel.activeSelf);
    }

    private void OnMainMenu()
    {
        Time.timeScale = 1f;
        StopAllCoroutines();
        StartCoroutine(GoToMainMenu());
    }

    private void OnQuit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ─────────────────────────────────────────────────────────────
    //  Animations
    // ─────────────────────────────────────────────────────────────
    private IEnumerator AnimateIn()
    {
        // Make buttons clickable BEFORE the fade starts
        if (panelGroup != null)
        {
            panelGroup.interactable   = true;
            panelGroup.blocksRaycasts = true;
        }

        yield return StartCoroutine(FadeImage(dimOverlay, 0f,    0.65f, animDuration));
        yield return StartCoroutine(FadeAlpha(panelGroup, 0f,    1f,    animDuration));
    }

    private IEnumerator AnimateOut(System.Action onDone)
    {
        // Disable clicks while closing
        if (panelGroup != null)
        {
            panelGroup.interactable   = false;
            panelGroup.blocksRaycasts = false;
        }

        yield return StartCoroutine(FadeAlpha(panelGroup, 1f,    0f,    animDuration * 0.7f));
        yield return StartCoroutine(FadeImage(dimOverlay, 0.65f, 0f,    animDuration * 0.7f));
        onDone?.Invoke();
    }

    private IEnumerator GoToMainMenu()
    {
        yield return StartCoroutine(FadeImage(fadeOverlay, 0f, 1f, 0.8f));
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }

    // ─────────────────────────────────────────────────────────────
    //  Helpers
    // ─────────────────────────────────────────────────────────────
    private void HidePanelInstant()
    {
        if (panelGroup != null)
        {
            panelGroup.alpha          = 0f;
            panelGroup.interactable   = false;
            panelGroup.blocksRaycasts = false;
        }
        if (dimOverlay) SetAlpha(dimOverlay, 0f);
    }

    // Fades only the alpha — does NOT touch interactable/blocksRaycasts
    private IEnumerator FadeAlpha(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.alpha = from;
        while (t < 1f)
        {
            t        += Time.unscaledDeltaTime / dur;
            cg.alpha  = Mathf.Lerp(from, to, Mathf.Clamp01(t));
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
            t  += Time.unscaledDeltaTime / dur;
            c.a = Mathf.Lerp(from, to, Mathf.Clamp01(t));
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