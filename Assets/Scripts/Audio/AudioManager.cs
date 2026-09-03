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
        HandleStateChanged(GameStateManager.Instance.CurrentState);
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

    public void ToggleSounds()
    {
        sfxSource.mute = !sfxSource.mute;
        voiceSource.mute = !voiceSource.mute;
    }

    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }
}