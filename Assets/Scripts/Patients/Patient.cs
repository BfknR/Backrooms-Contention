using System;
using Spine.Unity;
using UnityEngine;

public enum PatientState {Pooled, Walking, Held, Docked, Exiting, Dying}

[RequireComponent(typeof(ErrandMovement), typeof(PatientTimer))]
public class Patient : MonoBehaviour
{
    [SerializeField] private AudioClip grabVoiceClip;
    [SerializeField] private SkeletonAnimation spirit;
    [SerializeField] private GameConfig config;
    [SerializeField] private string[] walkAnimationNames;
    [SerializeField] private string grabAnimationName;
    [SerializeField] private string movingLayer;
    [SerializeField] private string grabbedLayer;

    private ErrandMovement _movement;
    private PatientTimer _timer;
    private PatientDeathAnimation _deathAnimation;
    private PatientWarningEffect _warningEffect;
    private SkeletonAnimation _skeletonAnimation;
    private Collider2D _collider;
    private MeshRenderer _renderer;
    private PendulumSwing _pendulumSwing;
    private GroundShadow _groundShadow;

    private string _walkingAnimationName;

    public event Action OnCorrectlySorted;
    public PatientColor Color { get; private set; }
    public PatientState State { get; private set; } = PatientState.Pooled;

    private void Awake()
    {
        _movement = GetComponent<ErrandMovement>();
        _renderer = GetComponent<MeshRenderer>();
        _timer = GetComponent<PatientTimer>();
        _deathAnimation = GetComponent<PatientDeathAnimation>();
        _collider = GetComponent<Collider2D>();
        _skeletonAnimation = GetComponent<SkeletonAnimation>();
        _pendulumSwing = GetComponent<PendulumSwing>();
        _groundShadow = GetComponent<GroundShadow>();
        _warningEffect = GetComponent<PatientWarningEffect>();
    }

    private void OnEnable()
    {
        _timer.OnTimeout += HandleTimeout;
        _deathAnimation.OnDeathAnimationComplete += HandleDied;
        _movement.OnEntryComplete += HandleEntryComplete;
    }

    private void OnDisable()
    {
        _timer.OnTimeout -= HandleTimeout;
        _deathAnimation.OnDeathAnimationComplete -= HandleDied;
        _movement.OnEntryComplete -= HandleEntryComplete;
        State = PatientState.Pooled; // the pool deactivates released patients
    }

    private void HandleTimeout()
    {
        // Ends the game immediately, the same way a wrong-platform drop does. The game-over
        // sequence then plays this patient's death first, as the offender.
        _movement.Freeze();
        _collider.enabled = false;
        GameOverContext.Trigger(this);
    }

    private void HandleDied()
    {
        PatientPool.Instance.Release(this);
    }

    private void HandleEntryComplete()
    {
        // Also fires when a patient reaches its spawn zone or a platform, so only exiting counts.
        if (State != PatientState.Exiting) return;
        PatientPool.Instance.Release(this);
    }

    public void Initialize(PatientColor color)
    {
        Color = color;
        State = PatientState.Walking;
        _warningEffect.ResetState();
        _movement.Initialize(ScreenBounds.GetCenterZone(config));
        SetColor(color);
        _walkingAnimationName = walkAnimationNames[UnityEngine.Random.Range(0, walkAnimationNames.Length)];
        _skeletonAnimation.AnimationState.SetAnimation(0, _walkingAnimationName, true);
        _timer.Initialize(config.baseTimeoutSeconds);
    }

    public void Pause()
    {
        _warningEffect.Stop();
        _movement.Freeze();
        _timer.Toggle(false);
    }

    public void PlayWarning(float duration)
    {
        _warningEffect.PlayManualPulse(duration);
    }

    public void Kill()
    {
        if (State == PatientState.Dying || State == PatientState.Pooled) return;

        State = PatientState.Dying;
        _movement.Freeze();
        _warningEffect.Stop();
        _collider.enabled = false;
        _deathAnimation.Play();
    }

    public void Freeze(){
        _movement.Freeze();
        _collider.enabled = false;
        AudioManager.Instance.PlayVoice(grabVoiceClip);
        _renderer.sortingLayerName = grabbedLayer;
        _skeletonAnimation.AnimationState.SetAnimation(0, grabAnimationName, true);
        _groundShadow.Show(transform.position);
        _timer.Toggle(false);
        State = PatientState.Held;
    }
    public void Unfreeze()
    {
        _pendulumSwing.StopImmediately();
        _movement.Unfreeze();   
        _collider.enabled = true;
        _renderer.sortingLayerName = movingLayer;
        _skeletonAnimation.AnimationState.SetAnimation(0, _walkingAnimationName, true);
        _groundShadow.UpdatePosition(_pendulumSwing.LastKnownBasePosition);
        _groundShadow.Hide();
        _timer.Toggle(true);
        State = PatientState.Walking;
    }
    public void StopTimer()
    {
        _timer.Toggle(false);
    }

    public void SetColor(PatientColor color)
    {
        _skeletonAnimation.skeleton.SetSkin(color == PatientColor.Blue ? "03_blue" : "02_red");
        spirit.skeleton.SetSkin(color == PatientColor.Blue ? "02.blue" : "01.red");
        spirit.gameObject.SetActive(false);
    }

    public void UpdateDragPosition(Vector3 worldPosition)
    {
        _pendulumSwing.SetBasePosition(worldPosition);
        _pendulumSwing.UpdateSwing(worldPosition);
        _groundShadow.UpdatePosition(transform.position);
    }

    public void Dock(Rect bounds)
    {
        _movement.SetBounds(bounds);
        Unfreeze();
        StopTimer();
        _collider.enabled = false;
        State = PatientState.Docked;
        OnCorrectlySorted?.Invoke();
    }

    public void ExitAndDespawn()
    {
        State = PatientState.Exiting;
        Vector3 exitPoint = ScreenBounds.GetNearestHorizontalScreenExitPoint(transform.position);
        _skeletonAnimation.skeleton.SetSkin("01_normal");
        _movement.MoveToPoint(exitPoint);
    }
}