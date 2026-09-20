using DG.Tweening;
using UnityEngine;

/// <summary>
/// Short shake for a UI root (the canvas is Screen Space Overlay, so the camera can't move it).
/// Call Shake repeatedly to keep it going: each call restarts from the rest position.
/// </summary>
public class ScreenShake : MonoBehaviour
{
    [SerializeField] private RectTransform target;
    [SerializeField] private float duration = 0.12f;
    [SerializeField] private float strength = 12f;
    [SerializeField] private int vibrato = 25;

    private Tween _active;

    public void Shake()
    {
        Stop();

        if (target == null)
        {
            Debug.LogError("ScreenShake: target is not assigned.");
            return;
        }

        _active = target.DOShakeAnchorPos(duration, strength, vibrato, 90f, false, true)
            .SetLink(target.gameObject);
    }

    // Completing a shake tween returns the target to its original position.
    public void Stop()
    {
        if (_active != null && _active.IsActive())
            _active.Complete();
        _active = null;
    }
}
