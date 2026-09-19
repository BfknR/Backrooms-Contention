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

    public event Action OnDeathAnimationComplete;

    public void Play()
    {
        patientSkeleton.AnimationState.SetAnimation(0, "dead", false);
        HapticsManager.Instance.LightTap();
        StartGhost();
    }

    private void StartGhost()
    {
        ghostSkeleton.gameObject.SetActive(true);
        ghostSkeleton.AnimationState.SetAnimation(0, "flagelante", true);

        Vector3 startPos = ghostSkeleton.transform.position;
        Vector3 endPos = startPos + Vector3.up * ghostRiseDistance;

        Sequence seq = DOTween.Sequence();
        seq.Join(ghostSkeleton.transform.DOMove(endPos, ghostRiseDuration).SetEase(Ease.OutSine));
        seq.Join(DOFadeSkeleton(ghostSkeleton, 0f, ghostRiseDuration));
        seq.OnComplete(() =>
        {
            ghostSkeleton.gameObject.SetActive(false);
            OnDeathAnimationComplete?.Invoke();
        });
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