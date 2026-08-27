using System;
using UnityEngine;

public class PatientTimer : MonoBehaviour
{
    [SerializeField] private GameConfig gameConfig;

    private float elapsedTime;
    private bool _isRunning = false;
    public event Action OnTimeout;
    public float ElapsedPercent => elapsedTime / gameConfig.baseTimeoutSeconds;


    public void Initialize()
    {
        elapsedTime = 0f;
        _isRunning = true;
        enabled = true;
    }

    private void Update()
    {
        if(!_isRunning) return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= gameConfig.baseTimeoutSeconds)
        {
            OnTimeout?.Invoke();
            enabled = false;
        }
    }
}