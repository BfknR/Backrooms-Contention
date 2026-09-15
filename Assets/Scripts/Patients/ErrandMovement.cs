using UnityEngine;

public class ErrandMovement : MonoBehaviour
{
    public event System.Action OnEntryComplete;

    [SerializeField] private float noiseFrequency = 0.3f;
    [SerializeField] private float entrySpeed = 0.3f;
    [SerializeField] private float speed = 3f;

    private Rect _bounds;

    private float _noiseSeedX;
    private float _noiseSeedY;
    private float _noiseTime;
    private bool _isFrozen = true;
    private bool _isEntering;


    public void SetBounds(Rect bounds)
    {
        _bounds = bounds;
        _isEntering = true;
    }

    public void ClearMovementSquare()
    {
        _bounds = new Rect();
    }

    public void MoveToPoint(Vector3 target)
    {
        _isEntering = true;
        _bounds = new Rect((Vector2)target, new Vector2(1, 1));
    }
    public void Initialize(Rect startingBounds)
    {
        SetBounds(startingBounds);

        _isFrozen = false;
    }

    public void Freeze() => _isFrozen = true;
    public void Unfreeze() => _isFrozen = false;

    private void Update()
    {
        if (_isFrozen) return;

        if (_isEntering)
        {
            AdvanceEntry();
            return;
        }

        AdvanceWander();
    }

    private void AdvanceEntry()
    {
        transform.position = Vector3.MoveTowards(transform.position, _bounds.center, entrySpeed * Time.deltaTime);

        if (InsideBounds())
        {
            _isEntering = false;
            _noiseSeedX = Random.Range(0f, 1000f);
            _noiseSeedY = Random.Range(0f, 1000f);
            _noiseTime = 0f;

            OnEntryComplete?.Invoke();
        }
    }

    private void AdvanceWander()
    {
        _noiseTime += Time.deltaTime * noiseFrequency;

        float noiseX = Mathf.PerlinNoise(_noiseSeedX + _noiseTime, 0f) * 2f - 1f;
        float noiseY = Mathf.PerlinNoise(_noiseSeedY + _noiseTime, 0f) * 2f - 1f;

        Vector2 direction = new Vector2(noiseX, noiseY);
        if(direction.sqrMagnitude > 0.0001f)
            direction.Normalize();

        Vector3 offset = (Vector3)direction * speed * Time.deltaTime;

        Vector3 newPosition = transform.position + offset;

        if(newPosition.x < _bounds.xMin || newPosition.x > _bounds.xMax)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, _bounds.xMin, _bounds.xMax);
            _noiseSeedX += 500f; // jump to a different region of the noise
        }

        if(newPosition.y < _bounds.yMin || newPosition.y > _bounds.yMax)
        {
            newPosition.y = Mathf.Clamp(newPosition.y, _bounds.yMin, _bounds.yMax);
            _noiseSeedY += 500f; // jump to a different region of the noise
        }

        transform.position = newPosition;
    }

    private bool InsideBounds() => transform.position.x >= _bounds.xMin && transform.position.x <= _bounds.xMax
                      && transform.position.y >= _bounds.yMin && transform.position.y <= _bounds.yMax;

}