using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlatformZone : MonoBehaviour
{
    [SerializeField] private PatientColor zoneColor;
    public PatientColor ZoneColor => zoneColor;

    private List<Patient> _dockedPatients = new List<Patient>();
    private Rect _bounds;

    private void Awake()
    {
        Bounds bounds = GetComponent<SpriteRenderer>().bounds;
        _bounds = new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y);
    }

    public void TryDock(Patient patient)
    {
        if (patient.Color == zoneColor)
        {
            ScoreManager.Instance.Increment(patient.Color);
            patient.Dock(_bounds);
            _dockedPatients.Add(patient);
            if(_dockedPatients.Count == 5) ReleaseDockedPatients();
        }
        else
        {
            GameOverContext.OffendingPatient = patient;
            GameStateManager.Instance.SetState(GameState.GameOver);
        }
    }

    private void ReleaseDockedPatients()
    {
        foreach(Patient patient in _dockedPatients)
            patient.ExitAndDespawn();
        _dockedPatients.Clear();
        HapticsManager.Instance.MediumBuzz();
    }

    internal void Reset()
    {
        _dockedPatients.Clear();
    }
}