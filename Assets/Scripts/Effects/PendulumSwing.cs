using UnityEngine;

/// <summary>
/// Makes an object tilt like a pendulum in response to how fast it's being dragged,
/// swinging opposite to the direction of movement, and easing back to upright when
/// movement stops. Supports rotating around a custom pivot point (e.g. a head) instead
/// of the object's own origin, so it looks like it's hanging from that point.
///
/// Call SetBasePosition() + UpdateSwing() every frame while dragging, and
/// ReleaseSwing() when the drag ends.
/// </summary>
public class PendulumSwing : MonoBehaviour
{
    [Header("Swing")]
    [Tooltip("How strongly velocity translates into tilt angle, in degrees per unit of speed.")]
    [SerializeField] private float swingSensitivity = 15f;

    [Tooltip("Maximum tilt angle in either direction.")]
    [SerializeField] private float maxSwingAngle = 25f;

    [Tooltip("How quickly the tilt catches up to the target angle. Higher = snappier, lower = floatier.")]
    [SerializeField] private float swingSmoothing = 8f;

    [Tooltip("How quickly the object returns to upright once movement stops.")]
    [SerializeField] private float returnSmoothing = 5f;

    [Header("Pivot")]
    [Tooltip("Local-space point to rotate around, relative to this object's origin. (0,0,0) rotates around its own origin. A positive Y value (e.g. the head) makes it swing like it's hanging from that point.")]
    [SerializeField] private Vector3 pivotOffset = Vector3.zero;

    private Vector3 lastPosition;
    private Vector3 basePosition;
    private float currentAngle;
    private bool isSwinging;

    private void Awake()
    {
        basePosition = transform.localPosition;
    }

    /// <summary>Updates where the swing offsets from. Call this before UpdateSwing each frame while dragging.</summary>
    public void SetBasePosition(Vector3 worldPosition)
    {
        basePosition = transform.parent != null
            ? transform.parent.InverseTransformPoint(worldPosition)
            : worldPosition;
    }

    /// <summary>Call every frame while the object is being actively dragged/moved.</summary>
    public void UpdateSwing(Vector3 currentPosition)
    {
        if (!isSwinging)
        {
            lastPosition = currentPosition;
            isSwinging = true;
            return;
        }

        Vector3 delta = currentPosition - lastPosition;
        lastPosition = currentPosition;

        float horizontalVelocity = delta.x / Time.deltaTime;
        float targetAngle = Mathf.Clamp(-horizontalVelocity * swingSensitivity, -maxSwingAngle, maxSwingAngle);

        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * swingSmoothing);
        ApplyAngle();
    }

    /// <summary>Call when the object is released, so it eases back to upright over time.</summary>
    public void ReleaseSwing()
    {
        isSwinging = false;
    }

    public void StopImmediately()
    {
        isSwinging = false;
        currentAngle = 0;
        ApplyAngle();
    }

    public Vector3 LastKnownBasePosition => transform.parent != null ? transform.parent.TransformPoint(basePosition) : basePosition;

    private void Update()
    {
        if (isSwinging) return;
        if (Mathf.Approximately(currentAngle, 0f)) return;

        currentAngle = Mathf.Lerp(currentAngle, 0f, Time.deltaTime * returnSmoothing);
        ApplyAngle();
    }

    private void ApplyAngle()
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, currentAngle);
        transform.localRotation = rotation;
        transform.localPosition = basePosition - (rotation * pivotOffset);
    }
}