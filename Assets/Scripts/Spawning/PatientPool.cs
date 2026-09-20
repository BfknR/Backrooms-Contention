using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PatientPool : MonoBehaviour
{
    public static PatientPool Instance { get; private set; }

    [SerializeField] private Patient patientPrefab;
    [SerializeField] private int initialPoolSize = 20;

    private readonly Queue<Patient> pool = new Queue<Patient>();

    private readonly List<Patient> _activePatients = new List<Patient>();
    
    public IReadOnlyList<Patient> ActivePatients => _activePatients;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        for (int i = 0; i < initialPoolSize; i++)
        {
            Patient patient = Instantiate(patientPrefab, transform);
            patient.gameObject.SetActive(false);
            pool.Enqueue(patient);
        }
    }

    public Patient Get(PatientColor color, Vector3 position)
    {
        Patient patient = pool.Count > 0
            ? pool.Dequeue()
            : Instantiate(patientPrefab, transform);

        patient.transform.position = position;
        patient.gameObject.SetActive(true);
        patient.Initialize(color);

        _activePatients.Add(patient);

        return patient;
    }

    public void Release(Patient patient)
    {
        // Releasing twice would queue the same instance twice and hand it out to two spawns.
        if (!_activePatients.Remove(patient)) return;

        patient.Unfreeze();
        patient.gameObject.SetActive(false);
        pool.Enqueue(patient);
    }

    public void ReleaseAll()
    {
        foreach (Patient patient in _activePatients.ToList()) 
            Release(patient);
    }
}