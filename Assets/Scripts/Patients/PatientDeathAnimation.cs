using System;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;

public class PatientDeathAnimation : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation patientSkeleton;
    [SerializeField] private SkeletonAnimation ghostSkeleton;

    [SerializeField] private float ghostRiseDistance = 2f;
    [SerializeField] private float ghostRiseDuration = 2f;

    private Vector3 _ghostRestLocalPosition;
    private Sequence _ghostSequence;

    public event Action OnDeathAnimationComplete;

    private void Awake()
    {
        _ghostRestLocalPosition = ghostSkeleton.transform.localPosition;
    }

    private void OnDisable()
    {
        // A released patient must not finish a tween later, once it may have been reused.
        _ghostSequence?.Kill();
    }

    public void Play()
    {
        patientSkeleton.AnimationState.SetAnimation(0, "dead", false);
        HapticsManager.Instance.LightTap();
        StartGhost();
    }

    private void StartGhost()
    {
        // The ghost is left risen and faded by the previous death, so restore it on every use.
        _ghostSequence?.Kill();
        ghostSkeleton.transform.localPosition = _ghostRestLocalPosition;
        ghostSkeleton.skeleton.A = 1f;

        ghostSkeleton.gameObject.SetActive(true);
        ghostSkeleton.AnimationState.SetAnimation(0, "flagelante", true);

        Vector3 startPos = ghostSkeleton.transform.position;
        Vector3 endPos = startPos + Vector3.up * ghostRiseDistance;

        Sequence seq = DOTween.Sequence();
        seq.Join(ghostSkeleton.transform.DOMove(endPos, ghostRiseDuration).SetEase(Ease.OutSine));
        seq.Join(DOFadeSkeleton(ghostSkeleton, 0f, ghostRiseDuration));
        seq.OnComplete(() =>
        {
            _ghostSequence = null; // finished tweens auto-kill, so don't hold a reference that may be recycled
            ghostSkeleton.gameObject.SetActive(false);
            OnDeathAnimationComplete?.Invoke();
        });
        _ghostSequence = seq;
    }

    private Tweener DOFadeSkeleton(SkeletonAnimation skeleton, float targetAlpha, float duration)
    {
        return DOTween.To(
            () => skeleton.skeleton.A,
            a => skeleton.skeleton.A = a,
            targetAlpha,
            duration
        );
    }
}
