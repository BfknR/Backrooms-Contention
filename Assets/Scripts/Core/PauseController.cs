using System;
using UnityEngine;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private VHSEffectController vhsEffect;
    [SerializeField] private ToggleButton musicButton;
    [SerializeField] private ToggleButton soundButton;


    public void Resume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        InputBlocker.SetBlocking(false);
        vhsEffect.ToggleEffect(false);
    }

    public void Pause()
    {
        AnalyticsService.Instance.LogEvent("game_paused");
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        InputBlocker.SetBlocking(true);
        vhsEffect.ToggleEffect(true);
        musicButton.SetOverlay(AudioManager.Instance.IsMusicMuted());
        soundButton.SetOverlay(AudioManager.Instance.IsSoundMuted());
    }
}