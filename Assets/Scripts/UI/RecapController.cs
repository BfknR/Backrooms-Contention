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
    [SerializeField] private RecapConfettiEffect confettiEffect;
    [SerializeField] private ScreenShake screenShake;

    [SerializeField] private RectTransform spawnPoint;
    [SerializeField] private float spawnInterval = 0.05f;
    [SerializeField] private float flyDuration = 0.4f;

    [SerializeField] private int slowdownCount = 10;
    [SerializeField] private float slowestInterval = 0.5f;
    [SerializeField] private AnimationCurve slowdownCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));

    private int _previousMaxRecord;
    private int _totalSpawned;
    private bool _isNewRecord;

    public event Action OnRecapFinished;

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

        // With no previous record (first game) everything is a "record", so the hype is skipped.
        _isNewRecord = _previousMaxRecord > 0 && red + blue > _previousMaxRecord;
        if (_isNewRecord && (confettiEffect == null || screenShake == null))
            Debug.LogWarning("RecapController: confettiEffect or screenShake is not assigned, so those record effects will be skipped.");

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
            PlayRecordEffects();
            yield return new WaitForSeconds(GetSpawnInterval());
        }
    }

    // Eases from spawnInterval to slowestInterval over the last patients before the old record is reached.
    private float GetSpawnInterval()
    {
        int span = Mathf.Min(slowdownCount, _previousMaxRecord);
        if (!_isNewRecord || span <= 0 || _totalSpawned >= _previousMaxRecord)
            return spawnInterval;

        float t = Mathf.Clamp01((_totalSpawned - (_previousMaxRecord - span)) / (float)span);
        return Mathf.Lerp(spawnInterval, slowestInterval, slowdownCurve.Evaluate(t));
    }

    private void PlayRecordEffects()
    {
        if (!_isNewRecord)
            return;

        if (_totalSpawned == _previousMaxRecord && confettiEffect != null)
            confettiEffect.Play();
        else if (_totalSpawned > _previousMaxRecord && screenShake != null)
            screenShake.Shake();
    }

    private IEnumerator ClearPile(List<RecapPatient> pile)
    {
        // Let the last patient land so the full pile is seen before it disappears.
        yield return new WaitForSeconds(Mathf.Max(0f, flyDuration - spawnInterval));

        // The effect owns (and destroys) the patients it receives, so hand it a copy.
        List<RecapPatient> toClear = new List<RecapPatient>(pile);
        pile.Clear();

        if (clearEffect == null)
        {
            Debug.LogError("RecapController: clearEffect is not assigned, clearing the pile without an effect.");
            DestroyPile(toClear);
            yield break;
        }

        yield return clearEffect.Play(toClear);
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
        if (confettiEffect != null) confettiEffect.Clear();
        if (screenShake != null) screenShake.Stop();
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