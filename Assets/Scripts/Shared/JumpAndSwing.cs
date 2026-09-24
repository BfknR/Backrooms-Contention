using DG.Tweening;
using UnityEngine;

/// <summary>
/// Attention-grabber. Add to any object (UI or world): it hops up and down while swinging like a
/// pendulum around its Z axis, then rests for <see cref="pauseBetweenPlays"/> seconds and repeats.
/// The swing rotates around the object's pivot, so move the pivot (RectTransform Pivot) to change
/// where it hangs from.
/// Everything is relative to the object's position/rotation when it was enabled.
/// </summary>
public class JumpAndSwing : MonoBehaviour
{
    [Header("Jump")]
    [Tooltip("How many hops per play. 0 disables the jump.")]
    [SerializeField, Min(0)] private int jumpCount = 2;
    [Tooltip("Height of the first hop, in local units (pixels on a Canvas).")]
    [SerializeField] private float jumpHeight = 30f;
    [Tooltip("Seconds one full hop (up and down) takes.")]
    [SerializeField, Min(0.01f)] private float jumpDuration = 0.4f;
    [Tooltip("Each following hop is this fraction of the previous one's height.")]
    [SerializeField, Range(0f, 1f)] private float jumpDecay = 0.5f;
    [SerializeField] private Ease jumpUpEase = Ease.OutQuad;
    [SerializeField] private Ease jumpDownEase = Ease.InQuad;

    [Header("Swing")]
    [Tooltip("How many half-swings (one side to the other) per play. 0 disables the swing.")]
    [SerializeField, Min(0)] private int swingCount = 5;
    [Tooltip("Max rotation in degrees for the first half-swing. It fades out to zero.")]
    [SerializeField] private float swingAngle = 12f;
    [Tooltip("Seconds a single half-swing takes.")]
    [SerializeField, Min(0.01f)] private float swingHalfDuration = 0.25f;
    [Tooltip("Seconds to wait after the jump starts before the swing starts.")]
    [SerializeField, Min(0f)] private float swingDelay = 0f;
    [Tooltip("Which side the first half-swing goes to. Positive = counter-clockwise.")]
    [SerializeField] private bool startCounterClockwise = true;
    [SerializeField] private Ease swingEase = Ease.InOutSine;

    [Header("Timing")]
    [Tooltip("Seconds to wait before the very first play.")]
    [SerializeField, Min(0f)] private float initialDelay = 1f;
    [Tooltip("Seconds of rest after a play finishes before the next one (only when Loop is on).")]
    [SerializeField, Min(0f)] private float pauseBetweenPlays = 2f;
    [SerializeField] private bool loop = true;
    [SerializeField] private bool playOnEnable = true;
    [Tooltip("Keep animating while Time.timeScale is 0 (pause menus, game over screens...).")]
    [SerializeField] private bool useUnscaledTime = true;

    private Sequence sequence;
    private Vector3 basePosition;
    private Vector3 baseEuler;

    public bool Loop
    {
        get => loop;
        set => loop = value;
    }

    public bool IsPlaying => sequence != null && sequence.IsActive() && sequence.IsPlaying();

    private void OnEnable()
    {
        if (playOnEnable) Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    /// <summary>Restarts the animation from the object's current pose.</summary>
    public void Play()
    {
        Stop();

        basePosition = transform.localPosition;
        baseEuler = transform.localEulerAngles;

        sequence = BuildSequence();
    }

    /// <summary>Stops the animation and puts the object back where it started.</summary>
    public void Stop()
    {
        if (sequence == null) return;

        sequence.Kill();
        sequence = null;
        transform.localPosition = basePosition;
        transform.localEulerAngles = baseEuler;
    }

    private Sequence BuildSequence()
    {
        Sequence seq = DOTween.Sequence();

        // Jump and swing are two parallel tracks that both start at time 0.
        seq.Insert(0f, BuildJump());
        seq.Insert(swingDelay, BuildSwing());

        if (loop)
        {
            seq.AppendInterval(pauseBetweenPlays);
            seq.SetLoops(-1, LoopType.Restart);
        }

        return seq
            .SetDelay(initialDelay)
            .SetUpdate(useUnscaledTime)
            .SetLink(gameObject);
    }

    private Sequence BuildJump()
    {
        Sequence jump = DOTween.Sequence();
        float height = jumpHeight;

        for (int i = 0; i < jumpCount; i++)
        {
            jump.Append(transform.DOLocalMoveY(basePosition.y + height, jumpDuration * 0.5f).SetEase(jumpUpEase));
            jump.Append(transform.DOLocalMoveY(basePosition.y, jumpDuration * 0.5f).SetEase(jumpDownEase));
            height *= jumpDecay;
        }

        return jump;
    }

    private Sequence BuildSwing()
    {
        Sequence swing = DOTween.Sequence();
        float direction = startCounterClockwise ? 1f : -1f;

        for (int i = 0; i < swingCount; i++)
        {
            // Amplitude fades linearly so the last half-swing is the smallest.
            float amplitude = swingAngle * (1f - (float)i / swingCount);
            swing.Append(RotateTo(baseEuler.z + direction * amplitude).SetEase(swingEase));
            direction = -direction;
        }

        // Settle back to the resting rotation.
        if (swingCount > 0) swing.Append(RotateTo(baseEuler.z).SetEase(swingEase));

        return swing;
    }

    private Tween RotateTo(float zAngle)
    {
        return transform.DOLocalRotate(new Vector3(baseEuler.x, baseEuler.y, zAngle), swingHalfDuration);
    }
}
