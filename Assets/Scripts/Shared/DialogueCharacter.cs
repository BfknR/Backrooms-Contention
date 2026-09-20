using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class HandFrames
{
    public HandPose pose;
    public Sprite eyesOpenMouthOpen;
    public Sprite eyesOpenMouthClosed;
    public Sprite eyesClosedMouthOpen;
    public Sprite eyesClosedMouthClosed;

    public Sprite Get(bool eyesOpen, bool mouthOpen)
    {
        if(eyesOpen) return mouthOpen ? eyesOpenMouthOpen : eyesOpenMouthClosed;
        return mouthOpen ? eyesClosedMouthOpen : eyesClosedMouthClosed;
    }
}

public class DialogueCharacter : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private List<HandFrames> handFrames;

    [Header("Blink")]
    [Tooltip("Minimum seconds between blinks.")]
    [SerializeField] private float minBlinkInterval = 2f;
    [Tooltip("Maximum seconds between blinks.")]
    [SerializeField] private float maxBlinkInterval = 5f;
    [Tooltip("How long the eyes stay closed during a blink, in seconds.")]
    [SerializeField] private float blinkDuration = 0.12f;

    [Header("Bounce")]
    [Tooltip("How far the character hops up on each talking tick, in canvas units.")]
    [SerializeField] private float bounceHeight = 12f;
    [Tooltip("Total hop time in seconds. Keep it below the time between talking ticks.")]
    [SerializeField] private float bounceDuration = 0.12f;
    [Tooltip("Vertical scale multiplier at the top of the hop. 1 = no squash and stretch.")]
    [SerializeField] private float stretchScale = 1.03f;

    private RectTransform rect;
    private Vector2 basePosition;
    private Vector3 baseScale;
    private Tween bounceTween;

    private HandPose currentPose;
    private bool eyesOpen = true;
    private bool mouthOpen;

    private void Awake()
    {
        rect = (RectTransform)transform;
        basePosition = rect.anchoredPosition;
        baseScale = rect.localScale;
    }

    private void OnEnable()
    {
        eyesOpen = true;
        mouthOpen = false;
        Refresh();
        StartCoroutine(BlinkLoop());
    }

    private void OnDisable()
    {
        ResetBounce();
    }

    public void SetHand(HandPose pose)
    {
        currentPose = pose;
        Refresh();
    }

    public void ToggleMouth()
    {
        mouthOpen = !mouthOpen;
        Refresh();
        Bounce();
    }

    public void CloseMouth()
    {
        if(!mouthOpen) return;

        mouthOpen = false;
        Refresh();
    }

    private void Bounce()
    {
        ResetBounce();

        float halfDuration = bounceDuration * 0.5f;
        bounceTween = DOTween.Sequence()
            .Join(rect.DOAnchorPosY(basePosition.y + bounceHeight, halfDuration).SetEase(Ease.OutQuad))
            .Join(rect.DOScaleY(baseScale.y * stretchScale, halfDuration).SetEase(Ease.OutQuad))
            .SetLoops(2, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void ResetBounce()
    {
        bounceTween?.Kill();
        rect.anchoredPosition = basePosition;
        rect.localScale = baseScale;
    }

    private IEnumerator BlinkLoop()
    {
        while(true)
        {
            yield return new WaitForSeconds(Random.Range(minBlinkInterval, maxBlinkInterval));

            eyesOpen = false;
            Refresh();

            yield return new WaitForSeconds(blinkDuration);

            eyesOpen = true;
            Refresh();
        }
    }

    private void Refresh()
    {
        foreach(HandFrames frames in handFrames)
        {
            if(frames.pose != currentPose) continue;

            Sprite sprite = frames.Get(eyesOpen, mouthOpen);
            if(sprite != null) image.sprite = sprite;
            return;
        }
    }
}
