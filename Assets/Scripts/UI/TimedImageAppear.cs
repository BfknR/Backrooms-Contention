using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Add to the same object as a UI Image. After <see cref="appearDelay"/> seconds the image appears
/// (using the chosen <see cref="appearMode"/>), stays visible for <see cref="visibleDuration"/> seconds,
/// then disappears (using the chosen <see cref="disappearMode"/>).
/// With <see cref="loop"/> enabled the cycle repeats forever.
/// </summary>
[RequireComponent(typeof(Image))]
public class TimedImageAppear : MonoBehaviour
{
    public enum AppearMode
    {
        Instant,
        FadeIn
    }

    public enum DisappearMode
    {
        Instant,
        FadeOut
    }

    [Header("Timing")]
    [Tooltip("Seconds hidden before the image appears (x).")]
    [SerializeField] private float appearDelay = 3f;
    [Tooltip("Seconds the image stays fully visible (y).")]
    [SerializeField] private float visibleDuration = 1.5f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Transitions")]
    [SerializeField] private AppearMode appearMode = AppearMode.FadeIn;
    [Tooltip("Seconds the appear transition takes (ignored for Instant).")]
    [SerializeField] private float appearDuration = 0.5f;
    [SerializeField] private DisappearMode disappearMode = DisappearMode.FadeOut;
    [Tooltip("Seconds the disappear transition takes (ignored for Instant).")]
    [SerializeField] private float disappearDuration = 0.5f;

    [Header("Behaviour")]
    [SerializeField] private bool loop = true;
    [SerializeField] private bool playOnEnable = true;

    private Image image;
    private Coroutine routine;
    private float baseAlpha = 1f;

    public bool Loop
    {
        get => loop;
        set => loop = value;
    }

    private float Dt => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

    private void Awake()
    {
        image = GetComponent<Image>();
        baseAlpha = image.color.a;
    }

    private void OnEnable()
    {
        if (playOnEnable) Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    public void Play()
    {
        Stop();
        routine = StartCoroutine(Cycle());
    }

    public void Stop()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        Hide();
    }

    private IEnumerator Cycle()
    {
        do
        {
            Hide();
            yield return Wait(appearDelay);

            yield return Appear();
            yield return Wait(visibleDuration);
            yield return Disappear();
        }
        while (loop);

        routine = null;
    }

    private IEnumerator Appear()
    {
        switch (appearMode)
        {
            case AppearMode.FadeIn:
                image.enabled = true;
                yield return FadeAlpha(0f, baseAlpha, appearDuration);
                break;

            default:
                Show();
                break;
        }
    }

    private IEnumerator Disappear()
    {
        switch (disappearMode)
        {
            case DisappearMode.FadeOut:
                yield return FadeAlpha(baseAlpha, 0f, disappearDuration);
                Hide();
                break;

            default:
                Hide();
                break;
        }
    }

    private IEnumerator FadeAlpha(float from, float to, float duration)
    {
        SetAlpha(from);
        for (float t = 0f; t < duration; t += Dt)
        {
            SetAlpha(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);
    }

    private object Wait(float seconds)
    {
        return useUnscaledTime ? new WaitForSecondsRealtime(seconds) : new WaitForSeconds(seconds);
    }

    private void Show()
    {
        SetAlpha(baseAlpha);
        image.enabled = true;
    }

    private void Hide()
    {
        if (image == null) return;
        image.enabled = false;
        SetAlpha(baseAlpha);
    }

    private void SetAlpha(float alpha)
    {
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }
}
