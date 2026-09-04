using UnityEngine;

public class PatientWarningEffect : MonoBehaviour
{
    [SerializeField] private PatientTimer patientTimer;
    [SerializeField] private float warningThresholdPercent = 0.7f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float scaleAmount = 0.15f;

    private Vector3 baseScale;
    private bool isWarning;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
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
}