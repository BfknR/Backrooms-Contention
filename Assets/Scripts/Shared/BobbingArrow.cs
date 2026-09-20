using DG.Tweening;
using UnityEngine;

public class BobbingArrow : MonoBehaviour
{
    [SerializeField] private float distance = 10f;
    [SerializeField] private float duration = 0.5f;

    private RectTransform rect;
    private Vector2 basePosition;
    private Tween tween;

    private void Awake()
    {
        rect = (RectTransform)transform;
        basePosition = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        rect.anchoredPosition = basePosition;
        tween = rect.DOAnchorPosY(basePosition.y + distance, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        tween?.Kill();
        rect.anchoredPosition = basePosition;
    }
}
