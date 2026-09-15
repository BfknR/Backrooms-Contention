using UnityEngine;

/// <summary>
/// Drives an object through two phases: entering toward the center of a target
/// area, then wandering organically within it using Perlin noise. Reusable across
/// any object that needs "walk to a zone, then idle-wander inside it" behavior.
/// </summary>
public class ErrandMovement : MonoBehaviour
{
    /// <summary>Raised once when the entry phase completes and wandering begins.</summary>
    public event System.Action OnEntryComplete;

    [Header("Wander")]
    [Tooltip("How quickly the wander direction changes. Higher = more erratic.")]
    [SerializeField] private float noiseFrequency = 0.3f;
    [Tooltip("Movement speed while wandering, in units per second.")]
    [SerializeField] private float speed = 3f;

    [Header("Entry")]
    [Tooltip("Movement speed while approaching the target area, in units per second.")]
    [SerializeField] private float entrySpeed = 0.3f;
    [Tooltip("0 = entry completes on entering the bounds. 1 = must reach the exact center.")]
    [SerializeField, Range(0f, 1f)] private float entryCompletionPercent = 0f;

    [Header("Collision")]
    [Tooltip("Half-width and half-height used to keep the object's visual edges inside the bounds, not just its center point.")]
    [SerializeField] private Vector2 collisionOffset = new Vector2(0.5f, 0.5f);

    private Rect bounds;
    private float noiseSeedX;
    private float noiseSeedY;
    private float noiseTime;
    private bool isFrozen = true;
    private bool isEntering;

    /// <summary>Sets the active wander area and begins the entry phase toward its center.</summary>
    public void SetBounds(Rect newBounds)
    {
        bounds = newBounds;
        isEntering = true;
    }

    /// <summary>Clears the current bounds. The object will have no valid wander area until SetBounds/MoveToPoint is called again.</summary>
    public void ClearBounds()
    {
        bounds = new Rect();
    }

    /// <summary>Moves toward a single point rather than wandering within an area once reached.</summary>
    public void MoveToPoint(Vector3 target)
    {
        isEntering = true;
        bounds = new Rect((Vector2)target, Vector2.one);
    }

    /// <summary>Sets the starting bounds and unfreezes movement. Call this once when the object becomes active.</summary>
    public void Initialize(Rect startingBounds)
    {
        SetBounds(startingBounds);
        isFrozen = false;
    }

    public void Freeze() => isFrozen = true;
    public void Unfreeze() => isFrozen = false;

    private void Update()
    {
        if (isFrozen) return;

        if (isEntering)
        {
            AdvanceEntry();
            return;
        }

        AdvanceWander();
    }

    private void AdvanceEntry()
    {
        transform.position = Vector3.MoveTowards(transform.position, bounds.center, entrySpeed * Time.deltaTime);

        if (!HasReachedEntryThreshold()) return;

        isEntering = false;
        noiseSeedX = Random.Range(0f, 1000f);
        noiseSeedY = Random.Range(0f, 1000f);
        noiseTime = 0f;

        OnEntryComplete?.Invoke();
    }

    private void AdvanceWander()
    {
        noiseTime += Time.deltaTime * noiseFrequency;

        float noiseX = Mathf.PerlinNoise(noiseSeedX + noiseTime, 0f) * 2f - 1f;
        float noiseY = Mathf.PerlinNoise(noiseSeedY + noiseTime, 0f) * 2f - 1f;

        Vector2 direction = new Vector2(noiseX, noiseY);
        if (direction.sqrMagnitude > 0.0001f)
            direction.Normalize();

        Vector3 offset = (Vector3)direction * speed * Time.deltaTime;
        Vector3 newPosition = transform.position + offset;

        float minX = bounds.xMin + collisionOffset.x;
        float maxX = bounds.xMax - collisionOffset.x;
        float minY = bounds.yMin + collisionOffset.y;
        float maxY = bounds.yMax - collisionOffset.y;

        if (newPosition.x < minX || newPosition.x > maxX)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            noiseSeedX += 500f; // jump to a different region of the noise, breaks sustained directional bias
        }

        if (newPosition.y < minY || newPosition.y > maxY)
        {
            newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);
            noiseSeedY += 500f;
        }

        transform.position = newPosition;
    }

    private bool IsInsideBounds()
    {
        return transform.position.x >= bounds.xMin && transform.position.x <= bounds.xMax
            && transform.position.y >= bounds.yMin && transform.position.y <= bounds.yMax;
    }

    private bool HasReachedEntryThreshold()
    {
        if (entryCompletionPercent <= 0f)
            return IsInsideBounds();

        float distanceToCenter = Vector3.Distance(transform.position, bounds.center);
        float boundsRadius = Mathf.Min(bounds.width, bounds.height) * 0.5f;
        float triggerDistance = boundsRadius * (1f - entryCompletionPercent);

        return distanceToCenter <= triggerDistance;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.7f, 0f, 0f);
        Gizmos.DrawWireCube(transform.position, new Vector3(collisionOffset.x * 2f, collisionOffset.y * 2f, 0f));
    }
}