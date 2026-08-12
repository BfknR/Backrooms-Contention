using UnityEngine;

public class PatientMovement : MonoBehaviour
{
    [SerializeField] private float noiseFrequency = 0.3f;
    [SerializeField] private GameConfig gameConfig;

    private float noiseSeedX;
    private float noiseSeedY;
    private float noiseTime;
    private bool isFrozen;

    public void Initialize()
    {
        noiseSeedX = Random.Range(0f, 1000f);
        noiseSeedY = Random.Range(0f, 1000f);
        noiseTime = 0f;
        isFrozen = false;
    }

    public void Freeze() => isFrozen = true;
    public void Unfreeze() => isFrozen = false;

    private void Update()
    {
        if (isFrozen) return;

        noiseTime += Time.deltaTime * noiseFrequency;

        float noiseX = Mathf.PerlinNoise(noiseSeedX + noiseTime, 0f) * 2f - 1f;
        float noiseY = Mathf.PerlinNoise(noiseSeedY + noiseTime, 0f) * 2f - 1f;

        float speed = DifficultyController.Instance.GetCurrentPatientSpeed();
        Vector3 offset = new Vector3(noiseX, noiseY, 0f) * speed * Time.deltaTime;

        Vector3 newPosition = transform.position + offset;
        Rect bounds = ScreenBounds.GetCenterZone(gameConfig);
        newPosition.x = Mathf.Clamp(newPosition.x, bounds.xMin, bounds.xMax);
        newPosition.y = Mathf.Clamp(newPosition.y, bounds.yMin, bounds.yMax);

        transform.position = newPosition;
    }
}