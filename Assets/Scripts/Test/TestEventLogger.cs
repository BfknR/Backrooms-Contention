using UnityEngine;

public class TestEventLogger : MonoBehaviour
{
    [SerializeField] private PatientTimer testPatientTimer;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;

        if (testPatientTimer != null)
            testPatientTimer.OnTimeout += HandleTimeout;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;

        if (testPatientTimer != null)
            testPatientTimer.OnTimeout -= HandleTimeout;
    }

    private void HandleStateChanged(GameState newState)
    {
    }

    private void HandleTimeout()
    {
    }
}