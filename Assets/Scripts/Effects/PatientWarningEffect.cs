using UnityEngine;

public class PatientWarningEffect : MonoBehaviour
{
    [SerializeField] private PatientTimer patientTimer;
    [SerializeField] private float warningThresholdPercent = 0.7f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float scaleAmount = 0.15f;

    private Vector3 baseScale;
    private bool isWarning;

    private bool manualPulseActive;
    private float manualPulseElapsed;
    private float manualPulseDuration;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        if (manualPulseActive)
        {
            manualPulseElapsed += Time.deltaTime;
            float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            transform.localScale = baseScale * (1f + pulse * scaleAmount);

            if (manualPulseElapsed >= manualPulseDuration)
            {
                manualPulseActive = false;
                transform.localScale = baseScale;
            }
            return;
        }

        if(patientTimer == null) return;

        float percent = patientTimer.ElapsedPercent;

        if (percent >= 1f)
        {
            transform.localScale = baseScale;
            return;
        }

        if (percent >= warningThresholdPercent)
        {
            isWarning = true;
            float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            transform.localScale = baseScale * (1f + pulse * scaleAmount);
        }
        else if (isWarning)
        {
            isWarning = false;
            transform.localScale = baseScale;
        }
    }

    public void PlayManualPulse(float duration)
    {
        manualPulseActive = true;
        manualPulseElapsed = 0f;
        manualPulseDuration = duration;
    }

    public void Stop()
    {
        manualPulseActive = false;
        isWarning = false;
        transform.localScale = baseScale;
        enabled = false;
    }
}