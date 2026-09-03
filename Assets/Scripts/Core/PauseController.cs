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
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
            InputBlocker.SetBlocking(true);
    }
}