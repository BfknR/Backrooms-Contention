using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RecapController : MonoBehaviour
{
    private readonly List<RecapPatient> redPile = new List<RecapPatient>();
    private readonly List<RecapPatient> bluePile = new List<RecapPatient>();
    [SerializeField] private RecapPatient recapPatientPrefab;
    [SerializeField] private RectTransform recapContainer;

    [SerializeField] private RectTransform redPileTarget;
    [SerializeField] private RectTransform bluePileTarget;
    [SerializeField] private CountingText totalCountText;
    [SerializeField] private CountingText maxRecordText;
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private float spacing = 100f; 
    [FormerlySerializedAs("maxPerRow")]
    [SerializeField] private int columns = 5;
    [SerializeField] private int rows = 5;
    [SerializeField] private RecapClearEffect clearEffect;

    [SerializeField] private RectTransform spawnPoint;
    [SerializeField] private float spawnInterval = 0.05f;
    [SerializeField] private float flyDuration = 0.4f;


    private int _previousMaxRecord;
    private int _totalSpawned;

    public event Action OnRecapFinished;

    // Falls back to a component on this object, then to the shrink effect, so it works without scene wiring.
    private RecapClearEffect ClearEffect
    {
        get
        {
            if (clearEffect == null)
                clearEffect = GetComponent<RecapClearEffect>();
            if (clearEffect == null)
                clearEffect = gameObject.AddComponent<ShrinkRecapClearEffect>();
            return clearEffect;
        }
    }

    private Vector2 GetGridPosition(Vector2 origin, int index)
    {
        int row = index / columns;
        int col = index % columns;
        return origin + new Vector2(col * spacing, -row * spacing);
    }

    public IEnumerator PlayRecap(int previousHighScore)
    {
        ToggleButtons(false);
        _previousMaxRecord = previousHighScore;

        int red = ScoreManager.Instance.RedCount;
        int blue = ScoreManager.Instance.BlueCount;

        maxRecordText.SetStartingValue(_previousMaxRecord);

        yield return SpawnPile(PatientColor.Red, red, redPile, redPileTarget);
        yield return SpawnPile(PatientColor.Blue, blue, bluePile, bluePileTarget);

        yield return new WaitForSeconds(flyDuration);
        ToggleButtons(true);
        OnRecapFinished?.Invoke();
    }

    private IEnumerator SpawnPile(PatientColor color, int count, List<RecapPatient> pile, RectTransform target)
    {
        int capacity = columns * rows;

        for (int i = 0; i < count; i++)
        {
            if (pile.Count >= capacity)
                yield return ClearPile(pile);

            SpawnRecapPatient(color, GetGridPosition(target.anchoredPosition, pile.Count), pile);
            IncrementTotalCount();
            HapticsManager.Instance.LightTap();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private IEnumerator ClearPile(List<RecapPatient> pile)
    {
        // Let the last patient land so the full pile is seen before it disappears.
        yield return new WaitForSeconds(Mathf.Max(0f, flyDuration - spawnInterval));

        // The effect owns (and destroys) the patients it receives, so hand it a copy.
        List<RecapPatient> toClear = new List<RecapPatient>(pile);
        pile.Clear();
        yield return ClearEffect.Play(toClear);
    }

    private void SpawnRecapPatient(PatientColor color, Vector2 targetAnchoredPos, List<RecapPatient> pile)
    {
        RecapPatient recap = Instantiate(recapPatientPrefab, recapContainer);
        RectTransform rt = recap.GetComponent<RectTransform>();
        rt.anchoredPosition = spawnPoint.anchoredPosition;

        recap.SetColor(color);
        rt.DOAnchorPos(targetAnchoredPos, flyDuration).SetEase(Ease.OutBack);
        pile.Add(recap);
    }

    private void IncrementTotalCount()
    {
        totalCountText.Increment();
        _totalSpawned++;
        if(_totalSpawned > _previousMaxRecord)
            maxRecordText.Increment();
    }

    public void ClearRecap()
    {
        DestroyPile(redPile);
        DestroyPile(bluePile);
        _totalSpawned = 0;
        totalCountText.ResetCount();
        maxRecordText.ResetCount();
    }

    private static void DestroyPile(List<RecapPatient> pile)
    {
        foreach (RecapPatient recap in pile)
            Destroy(recap.gameObject);
        pile.Clear();
    }

    private void ToggleButtons(bool active)
    {
        foreach(Button button in menuButtons) button.enabled = active;
    }
}