using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlatformZone : MonoBehaviour
{
    [SerializeField] private PatientColor zoneColor;
    public PatientColor ZoneColor => zoneColor;

    public void TryDock(Patient patient)
    {
        if (patient.Color == zoneColor)
        {
            ScoreManager.Instance.Increment(patient.Color);
            patient.NotifyCorrectlySorted();
            PatientPool.Instance.Release(patient);
        }
        else
        {
            GameStateManager.Instance.SetState(GameState.GameOver);
        }
    }
}