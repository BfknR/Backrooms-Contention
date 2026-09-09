using System;
using Spine.Unity;
using UnityEngine;

[RequireComponent(typeof(PatientMovement), typeof(PatientTimer))]
public class Patient : MonoBehaviour
{
    [SerializeField] private AudioClip grabVoiceClip;
    [SerializeField] private SkeletonAnimation spirit;
    [SerializeField] private string[] walkAnimationNames;
    [SerializeField] private string grabAnimationName;
    [SerializeField] private string movingLayer;
    [SerializeField] private string grabbedLayer;

    public event Action OnCorrectlySorted;
    public PatientColor Color { get; private set; }

    private PatientMovement _movement;
    private PatientTimer _timer;
    private PatientDeathAnimation _deathAnimation;
    private SkeletonAnimation _skeletonAnimation;
    private Vector3 _entryTarget;
    private Collider2D _collider;
    private MeshRenderer _renderer;
    private bool _isEntering;
    private bool _isFrozen;

    private string _walkingAnimationName;

    private void Awake()
    {
        _movement = GetComponent<PatientMovement>();
        _renderer = GetComponent<MeshRenderer>();
        _timer = GetComponent<PatientTimer>();
        _deathAnimation = GetComponent<PatientDeathAnimation>();
        _collider = GetComponent<Collider2D>();
        _skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    public void Initialize(PatientColor color, Vector3 entryTarget)
    {
        Color = color;
        _entryTarget = entryTarget;
        SetColor(color);
        _walkingAnimationName = walkAnimationNames[UnityEngine.Random.Range(0, walkAnimationNames.Length)];
        _skeletonAnimation.AnimationState.SetAnimation(0, _walkingAnimationName, true);
        _timer.Initialize();

        _isEntering = true;
        _isFrozen = false;
    }

    private void Update()
    {
        if(!_isEntering || _isFrozen) return;

        float entrySpeed = DifficultyController.Instance.GetCurrentPatientSpeed();
        transform.position = Vector3.MoveTowards(transform.position, _entryTarget, entrySpeed * Time.deltaTime);

        if(transform.position == _entryTarget)
        {
            _isEntering = false;
            _movement.Initialize();
            _timer.Initialize();
        }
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
        _isFrozen = true;
        _movement.Freeze();
        _collider.enabled = false;
        AudioManager.Instance.PlayVoice(grabVoiceClip);
        _renderer.sortingLayerName = grabbedLayer;
        _skeletonAnimation.AnimationState.SetAnimation(0, grabAnimationName, true);
    }

    public void StopTimer()
    {
        _timer.Toggle(false);
    }
    public void Unfreeze()
    {
        _isFrozen = false;
        _movement.Unfreeze();   
        _collider.enabled = true;
        _renderer.sortingLayerName = movingLayer;
        _skeletonAnimation.AnimationState.SetAnimation(0, _walkingAnimationName, true);
    }

    public void SetColor(PatientColor color)
    {
        _skeletonAnimation.skeleton.SetSkin(color == PatientColor.Blue ? "03_blue" : "02_red");
        spirit.skeleton.SetSkin(color == PatientColor.Blue ? "02.blue" : "01.red");
        spirit.gameObject.SetActive(false);
    }

    public void NotifyCorrectlySorted()
    {
        OnCorrectlySorted?.Invoke();
    }

}