using System;
using UnityEngine;

public class PatientTimer : MonoBehaviour
{
    private float elapsedTime;
    private bool _isRunning = false;
    private float _baseTimeoutSeconds;
    public event Action OnTimeout;
    public float ElapsedPercent => elapsedTime / _baseTimeoutSeconds;


    public void Initialize(float baseTimeoutSeconds)
    {
        _baseTimeoutSeconds = baseTimeoutSeconds;
        elapsedTime = 0f;
        _isRunning = true;
        enabled = true;
    }

    public void Toggle(bool isRunning) => _isRunning = isRunning;

    private void Update()
    {
        if(!_isRunning) return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= _baseTimeoutSeconds)
        {
            OnTimeout?.Invoke();
            enabled = false;
        }
    }
}