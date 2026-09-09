using UnityEngine;

public class DifficultyController : MonoBehaviour
{
    public static DifficultyController Instance { get; private set; }
    public float SecondDoorActivationTime => difficultyCurves.secondDoorActivationTime; 
    [SerializeField] private DifficultyCurves difficultyCurves;

    private float elapsedTime;
    private bool isRunning;

    private int cachedFrame = -1;
    private float cachedSpawnInterval;
    private float cachedSpeed;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (!isRunning) return;
        elapsedTime += Time.deltaTime;
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    public float GetCurrentSpawnInterval()
    {
        EnsureCacheUpToDate();
        return cachedSpawnInterval;
    }

    public float GetCurrentPatientSpeed()
    {
        EnsureCacheUpToDate();
        return cachedSpeed;
    }

    private void EnsureCacheUpToDate()
    {
        if(cachedFrame == Time.frameCount) return;

        cachedFrame = Time.frameCount;
        cachedSpawnInterval = difficultyCurves.spawnIntervalCurve.Evaluate(elapsedTime);
        cachedSpeed = difficultyCurves.speedCurve.Evaluate(elapsedTime);
    }
}