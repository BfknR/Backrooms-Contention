using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RecapController : MonoBehaviour
{
    private readonly List<RecapPatient> spawnedRecapPatients = new List<RecapPatient>();
    [SerializeField] private RecapPatient recapPatientPrefab;

    [SerializeField] private Transform redPileTarget;
    [SerializeField] private Transform bluePileTarget;
    [SerializeField] private float spacing = 0.6f;
    [SerializeField] private int maxPerRow = 8;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 0.05f;
    [SerializeField] private float flyDuration = 0.4f;

    public event Action OnRecapFinished;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
    }
    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState newState)
    {
        if(newState == GameState.GameOver)
            StartCoroutine(PlayRecap());
        else
            ClearRecap();
    }

    private Vector3 GetGridPosition(Vector3 origin, int index)
    {
        int row = index / maxPerRow;
        int col = index % maxPerRow;
        return origin + new Vector3(col * spacing, -row * spacing, 0f);
    }

    private IEnumerator PlayRecap()
    {
        int red = ScoreManager.Instance.RedCount;
        int blue = ScoreManager.Instance.BlueCount;

        for (int i = 0; i < red; i++)
        {
            SpawnRecapPatient(PatientColor.Red, GetGridPosition(redPileTarget.position, i));
            yield return new WaitForSeconds(spawnInterval);
        }

        for (int i = 0; i < blue; i++)
        {
            SpawnRecapPatient(PatientColor.Blue, GetGridPosition(bluePileTarget.position, i));
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(flyDuration);
        GameStateManager.Instance.SetState(GameState.GameOver);
        OnRecapFinished?.Invoke();
    }

    private void SpawnRecapPatient(PatientColor color, Vector3 targetPosition)
    {
        RecapPatient recap = Instantiate(recapPatientPrefab, spawnPoint.position, Quaternion.identity);
        recap.SetColor(color);
        recap.transform.DOMove(targetPosition, flyDuration).SetEase(Ease.OutBack);
        spawnedRecapPatients.Add(recap);
    }

    public void ClearRecap()
    {
        foreach (RecapPatient recap in spawnedRecapPatients)
        Destroy(recap.gameObject);
        spawnedRecapPatients.Clear();
    }
}