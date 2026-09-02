using UnityEngine;

public class DifficultyController : MonoBehaviour
{
    public static DifficultyController Instance { get; private set; }
    public float SecondDoorActivationTime => difficultyCurves.secondDoorActivationTime; 
    [SerializeField] private DifficultyCurves difficultyCurves;

    private float elapsedTime;
    private bool isRunning;

    private void Awake()
    {
        if(Instance != null & Instance != this)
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
        => difficultyCurves.spawnIntervalCurve.Evaluate(elapsedTime);
    public float GetCurrentPatientSpeed()
        => difficultyCurves.speedCurve.Evaluate(elapsedTime);
}