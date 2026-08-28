using Unity.VisualScripting;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private int testRedCount = 5;
    [SerializeField] private int testBlueCount = 3;

    private int testNumber = 1;

    private void OnGUI()
    {
        if (GUI.Button(new Rect(20, 20, 160, 60), "Game Start"))
            gameManager.StartGame();
        if (GUI.Button(new Rect(20, 90, 160, 60), "Start Timer"))
            DifficultyController.Instance.StartTimer();

        if (GUI.Button(new Rect(20, 160, 160, 60), "Stop Timer"))
            DifficultyController.Instance.StopTimer();

        if (GUI.Button(new Rect(20, 230, 160, 60), "Spawn Red"))
            SpawnTestPatient(PatientColor.Red);

        if (GUI.Button(new Rect(20, 300, 160, 60), "Spawn Blue"))
            SpawnTestPatient(PatientColor.Blue);
        if (GUI.Button(new Rect(20, 370, 160, 60), "Set Score"))
        {
            for (int i = 0; i < testRedCount; i++)
                ScoreManager.Instance.Increment(PatientColor.Red);
            for (int i = 0; i < testBlueCount; i++)
                ScoreManager.Instance.Increment(PatientColor.Blue);
        }
        if(GUI.Button(new Rect(20, 440, 160, 60), "Next text"))
        {
            NextLine();
        }
    }

    private void NextLine() => dialogueUI.ShowLine("Test line nº" + testNumber++, true, NextLine);

    private void SpawnTestPatient(PatientColor color)
    {
        Rect bounds = ScreenBounds.GetCenterZone(gameConfig);
        Vector3 spawnPos = new Vector3(bounds.center.x, bounds.center.y, 0f);
        Vector3 entryTarget = new Vector3(
            Random.Range(bounds.xMin, bounds.xMax),
            Random.Range(bounds.yMin, bounds.yMax),
            0f
        );
        Patient patient = PatientPool.Instance.Get(color, spawnPos, entryTarget);
    }
}