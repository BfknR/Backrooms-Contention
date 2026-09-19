using UnityEngine;

public class SettingToggleButton : MonoBehaviour
{
    public enum Setting { Music, Sound, Haptics }

    [SerializeField] private Setting setting;
    [SerializeField] private GameObject offOverlay;

    private bool _started;

    // Start runs after every manager's Awake/OnEnable, so the first refresh
    // never reads state before AudioManager has loaded its PlayerPrefs.
    private void Start()
    {
        _started = true;
        Refresh();
    }

    // Covers re-showing a panel (e.g. the pause menu)
    private void OnEnable()
    {
        if(_started) Refresh();
    }

    public void OnClick()
    {
        switch(setting)
        {
            case Setting.Music: AudioManager.Instance.ToggleMusic(); break;
            case Setting.Sound: AudioManager.Instance.ToggleSound(); break;
            case Setting.Haptics: HapticsManager.Instance.ToggleHaptics(); break;
        }
        Refresh();
    }

    private void Refresh() => offOverlay.SetActive(IsOff());

    private bool IsOff() => setting switch
    {
        Setting.Music => AudioManager.Instance.IsMusicMuted(),
        Setting.Sound => AudioManager.Instance.IsSoundMuted(),
        _ => !HapticsManager.Instance.IsEnabled,
    };
}
