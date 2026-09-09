using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RecapController : MonoBehaviour
{
    private readonly List<RecapPatient> spawnedRecapPatients = new List<RecapPatient>();
    [SerializeField] private RecapPatient recapPatientPrefab;
    [SerializeField] private RectTransform recapContainer;

    [SerializeField] private RectTransform redPileTarget;
    [SerializeField] private RectTransform bluePileTarget;
    [SerializeField] private CountingText totalCountText;
    [SerializeField] private CountingText maxRecordText;
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private float spacing = 100f; 
    [SerializeField] private int maxPerRow = 8;

    [SerializeField] private RectTransform spawnPoint;
    [SerializeField] private float spawnInterval = 0.05f;
    [SerializeField] private float flyDuration = 0.4f;


    private int _previousMaxRecord;

    public event Action OnRecapFinished;

    private Vector2 GetGridPosition(Vector2 origin, int index)
    {
        int row = index / maxPerRow;
        int col = index % maxPerRow;
        return origin + new Vector2(col * spacing, -row * spacing);
    }

    public IEnumerator PlayRecap(int previousHighScore)
    {
        ToggleButtons(false);
        _previousMaxRecord = previousHighScore;

        int red = ScoreManager.Instance.RedCount;
        int blue = ScoreManager.Instance.BlueCount;

        maxRecordText.SetStartingValue(_previousMaxRecord);

        for (int i = 0; i < red; i++)
        {
            SpawnRecapPatient(PatientColor.Red, GetGridPosition(redPileTarget.anchoredPosition, i));
            IncrementTotalCount();
            yield return new WaitForSeconds(spawnInterval);
        }

        for (int i = 0; i < blue; i++)
        {
            SpawnRecapPatient(PatientColor.Blue, GetGridPosition(bluePileTarget.anchoredPosition, i));
            IncrementTotalCount();
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(flyDuration);
        ToggleButtons(true);
        OnRecapFinished?.Invoke();
    }

    private void SpawnRecapPatient(PatientColor color, Vector2 targetAnchoredPos)
    {
        RecapPatient recap = Instantiate(recapPatientPrefab, recapContainer);
        RectTransform rt = recap.GetComponent<RectTransform>();
        rt.anchoredPosition = spawnPoint.anchoredPosition;

        recap.SetColor(color);
        rt.DOAnchorPos(targetAnchoredPos, flyDuration).SetEase(Ease.OutBack);
        spawnedRecapPatients.Add(recap);
    }

    private void IncrementTotalCount()
    {
        totalCountText.Increment();
        if(spawnedRecapPatients.Count > _previousMaxRecord)
            maxRecordText.Increment();
    }

    public void ClearRecap()
    {
        foreach (RecapPatient recap in spawnedRecapPatients)
            Destroy(recap.gameObject);
        spawnedRecapPatients.Clear();
        totalCountText.ResetCount();
        maxRecordText.ResetCount();
    }

    private void ToggleButtons(bool active)
    {
        foreach(Button button in menuButtons) button.enabled = active;
    }
}