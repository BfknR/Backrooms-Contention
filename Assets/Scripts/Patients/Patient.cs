using System;
using Spine.Unity;
using UnityEngine;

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

    public event Action OnCorrectlySorted;
    public PatientColor Color { get; private set; }

    private ErrandMovement _movement;
    private PatientTimer _timer;
    private PatientDeathAnimation _deathAnimation;
    private SkeletonAnimation _skeletonAnimation;
    private Collider2D _collider;
    private MeshRenderer _renderer;
    private PendulumSwing _pendulumSwing;
    private GroundShadow _groundShadow;

    private string _walkingAnimationName;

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
    }

    public void Initialize(PatientColor color)
    {
        Color = color;
        _movement.Initialize(ScreenBounds.GetCenterZone(config));
        SetColor(color);
        _walkingAnimationName = walkAnimationNames[UnityEngine.Random.Range(0, walkAnimationNames.Length)];
        _skeletonAnimation.AnimationState.SetAnimation(0, _walkingAnimationName, true);
        _timer.Initialize(config.baseTimeoutSeconds);
    }

    private void OnEnable()
    {
        _timer.OnTimeout += HandleTimeout;
        _deathAnimation.OnDeathAnimationComplete += TriggerGameOver;
    }

    private void OnDisable()
    {
        _timer.OnTimeout -= HandleTimeout;
        _deathAnimation.OnDeathAnimationComplete -= TriggerGameOver;
    }

    private void HandleTimeout()
    {
        _movement.Freeze();
        _collider.enabled = false;
        _deathAnimation.Play();
    }

    private void TriggerGameOver()
    {
        GameStateManager.Instance.SetState(GameState.GameOver);
        PatientPool.Instance.Release(this);
    }

    public void Freeze(){
        _movement.Freeze();
        _collider.enabled = false;
        AudioManager.Instance.PlayVoice(grabVoiceClip);
        _renderer.sortingLayerName = grabbedLayer;
        _skeletonAnimation.AnimationState.SetAnimation(0, grabAnimationName, true);
        _groundShadow.Show(transform.position);
        _timer.Toggle(false);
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
        OnCorrectlySorted?.Invoke();
    }

    public void ExitAndDespawn()
    {
        Vector3 exitPoint = ScreenBounds.GetNearestHorizontalScreenExitPoint(transform.position);
        _skeletonAnimation.skeleton.SetSkin("01_normal");
        _movement.OnEntryComplete += HandleExitComplete;
        _movement.MoveToPoint(exitPoint);
    }

    private void HandleExitComplete()
    {
        _movement.OnEntryComplete -= HandleExitComplete;
        PatientPool.Instance.Release(this);
    }
}