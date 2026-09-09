using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StateMusic
{
    public GameState state;
    public AudioClip clip;
}

public class AudioManager : MonoBehaviour
{
    const string musicPlayerPrefsKey = "musicActive";
    const string soundPlayerPrefsKey = "soundActive";

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource voiceSource;
    [SerializeField] private List<StateMusic> stateMusic;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
        LoadSettings();
        HandleStateChanged(GameStateManager.Instance.CurrentState);
    }

    private void LoadSettings()
    {
        bool soundsActive = PlayerPrefs.GetInt(soundPlayerPrefsKey, 1) == 1;
        bool musicActive = PlayerPrefs.GetInt(musicPlayerPrefsKey, 1) == 1;

        SetSoundsMute(!soundsActive);
        SetMusicMute(!musicActive);
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState newState)
    {
        AudioClip clip = stateMusic.Find(sm => sm.state == newState)?.clip;
        if (clip == null || musicSource.clip == clip) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if(clip != null) sfxSource.PlayOneShot(clip);
    }

    public void PlayVoice(AudioClip clip)
    {
        if(clip == null) return;
        voiceSource.pitch = Random.Range(0.85f, 1.15f);
        voiceSource.PlayOneShot(clip);
    }

    private void SetSoundsMute(bool mute)
    {
        sfxSource.mute = mute;
        voiceSource.mute = mute;
        PlayerPrefs.SetInt(soundPlayerPrefsKey, mute ? 0 : 1);
    }

    public bool IsSoundMuted () => sfxSource.mute;
    public bool IsMusicMuted () => musicSource.mute;

    private void SetMusicMute(bool mute)
    {
        musicSource.mute = mute;
        PlayerPrefs.SetInt(musicPlayerPrefsKey, mute ? 0 : 1);
    }

    public void ToggleSound() => SetSoundsMute(!IsSoundMuted());
    public void ToggleMusic() => SetMusicMute(!IsMusicMuted());
}