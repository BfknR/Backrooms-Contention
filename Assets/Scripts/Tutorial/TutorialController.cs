using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TutorialStep
{
    public enum StepType { Dialogue, SpawnBlue, SpawnRed, WaitForSort}

    public StepType type;
    [TextArea] public string text;
    public bool blockScreen;
}

public class TutorialController : MonoBehaviour
{
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private List<TutorialStep> steps;
    [SerializeField] private DoorSpawner tutorialSpawnPoint;
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private GameObject redPlatform;
    [SerializeField] private GameObject bluePlatform;

    private Patient currentTutorialPatient;
    private bool waitingForAdvance;

    private const string TutorialCompletedKey = "TutorialCompleted";
    public static bool IsTutorialCompleted => PlayerPrefs.GetInt(TutorialCompletedKey, 0) == 1;


    private void Start()
    {
        //StartCoroutine(RunTutorial());
    }

    public void StartTutorial()
    {
        redPlatform.SetActive(false);
        bluePlatform.SetActive(false);
        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        foreach(TutorialStep step in steps)
        {
            switch (step.type)
            {
                case TutorialStep.StepType.Dialogue:
                    yield return ShowLine(step);
                    break;
                case TutorialStep.StepType.SpawnBlue:
                    SpawnTutorialPatient(PatientColor.Blue);
                    redPlatform.SetActive(false);
                    bluePlatform.SetActive(true);
                    break;
                case TutorialStep.StepType.SpawnRed:
                    SpawnTutorialPatient(PatientColor.Red);
                    redPlatform.SetActive(true);
                    bluePlatform.SetActive(false);
                    break;
                case TutorialStep.StepType.WaitForSort:
                    dialogueUI.Hide();
                    yield return WaitForCorrectSort();
                    break;
            }
        }

        redPlatform.SetActive(true);
        bluePlatform.SetActive(true);
        PlayerPrefs.SetInt(TutorialCompletedKey, 1);
        GameStateManager.Instance.SetState(GameState.Playing);
        dialogueUI.Hide();
        InputBlocker.SetBlocking(false);
    }

    private IEnumerator ShowLine(TutorialStep step)
    {
        waitingForAdvance = true;
        dialogueUI.ShowLine(step.text, step.blockScreen, () => waitingForAdvance = false);
        yield return new WaitUntil(() => !waitingForAdvance);
    }

    private void SpawnTutorialPatient(PatientColor color)
    {
        Rect bounds = ScreenBounds.GetCenterZone(gameConfig);
        Vector3 entryTarget = new Vector3(
        UnityEngine.Random.Range(bounds.xMin, bounds.xMax),
        UnityEngine.Random.Range(bounds.yMin, bounds.yMax), 0f);

        currentTutorialPatient = PatientPool.Instance.Get(color, tutorialSpawnPoint.transform.position, entryTarget);
        currentTutorialPatient.StopTimer();
    }
    private IEnumerator WaitForCorrectSort()
    {
        InputBlocker.SetBlocking(false);
        bool sorted = false;
        currentTutorialPatient.OnCorrectlySorted += () => sorted = true;

        yield return new WaitUntil(() => sorted);
        currentTutorialPatient = null;
    }
}