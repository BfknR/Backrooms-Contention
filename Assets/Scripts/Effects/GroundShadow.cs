using DG.Tweening;
using UnityEngine;

/// <summary>
/// Shows a shadow sprite that follows this object at all times. While the object is
/// held/lifted, the shadow shrinks and fades slightly and stays anchored below at a
/// fixed ground offset, simulating the object being lifted above it. Call Show() when
/// picked up, UpdatePosition() every frame while dragging, and Hide() on release to
/// revert back to the resting look.
/// </summary>
public class GroundShadow : MonoBehaviour
{
    [SerializeField] private SpriteRenderer shadowRenderer;
    [SerializeField] private float groundYOffset = -0.5f;
    [SerializeField] private float shrinkAmount = 0.3f;
    [SerializeField] private float fadeAmount = 0.4f;
    [SerializeField] private float transitionDuration = 0.15f;

    private Vector3 baseScale;
    private Color baseColor;

    public Vector3 CurrentShadowPosition => shadowRenderer.transform.position;

    private void Awake()
    {
        baseScale = shadowRenderer.transform.localScale;
        baseColor = shadowRenderer.color;
    }

    private void LateUpdate()
    {
        // always follow the parent's resting position when not being actively driven by UpdatePosition()
        shadowRenderer.transform.rotation = Quaternion.identity;
    }

    public void Show(Vector3 currentPosition)
    {
        UpdatePosition(currentPosition);

        shadowRenderer.transform.DOKill();
        shadowRenderer.DOKill();

        shadowRenderer.transform.DOScale(baseScale * (1f - shrinkAmount), transitionDuration);
        shadowRenderer.DOColor(FadedColor(), transitionDuration);
    }

    public void UpdatePosition(Vector3 currentPosition)
    {
        shadowRenderer.transform.position = new Vector3(
            currentPosition.x,
            currentPosition.y + groundYOffset,
            shadowRenderer.transform.position.z
        );

        shadowRenderer.transform.rotation = Quaternion.identity;
    }

    public void Hide()
    {
        shadowRenderer.transform.DOKill();
        shadowRenderer.DOKill();

        shadowRenderer.transform.DOScale(baseScale, transitionDuration);
        shadowRenderer.DOColor(baseColor, transitionDuration);
    }

    private Color FadedColor()
    {
        Color c = baseColor;
        c.a = Mathf.Max(0f, baseColor.a - fadeAmount);
        return c;
    }
}