using UnityEngine;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    public void Resume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        InputBlocker.SetBlocking(false);
    }

    public void Pause()
    {
        AnalyticsService.Instance.LogEvent("game_paused");
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        InputBlocker.SetBlocking(true);
    }
}