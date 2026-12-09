using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class CourtPause : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;

    private static int resumeFrame = -1;
    private float previousTimeScale;
    private bool paused;
    private bool loading;

    public static bool GameplayInputBlocked =>
        Time.timeScale <= 0f || Time.frameCount == resumeFrame;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInputGate()
    {
        resumeFrame = -1;
    }

    private void Awake()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (loading || pausePanel == null || Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (paused)
        {
            Resume();
            return;
        }

        previousTimeScale = Time.timeScale;
        paused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        if (resumeButton != null)
            resumeButton.Select();
    }

    public void Resume()
    {
        if (!paused || loading)
            return;

        RestoreClock();
        pausePanel.SetActive(false);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void RestartLevel()
    {
        if (!paused || loading)
            return;

        loading = true;
        RestoreClock();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        if (!paused || loading)
            return;

        loading = true;
        RestoreClock();
        GameFlowData.ResetSession();
        SceneManager.LoadScene("MainMenu");
    }

    private void RestoreClock()
    {
        paused = false;
        Time.timeScale = previousTimeScale;
        resumeFrame = Time.frameCount;
    }

    private void OnDisable()
    {
        if (paused)
        {
            RestoreClock();
            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
    }
}
