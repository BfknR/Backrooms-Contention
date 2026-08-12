using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private GameManager gameManager;


    private void OnGUI()
    {
        if (GUI.Button(new Rect(20, 20, 160, 60), "Game Start"))
        {
            gameManager.StartGame();
        }
        if (GUI.Button(new Rect(20, 90, 160, 60), "Start Timer"))
            DifficultyController.Instance.StartTimer();

        if (GUI.Button(new Rect(20, 160, 160, 60), "Stop Timer"))
            DifficultyController.Instance.StopTimer();

        if (GUI.Button(new Rect(20, 230, 160, 60), "Spawn Red"))
            SpawnTestPatient(PatientColor.Red);

        if (GUI.Button(new Rect(20, 300, 160, 60), "Spawn Blue"))
            SpawnTestPatient(PatientColor.Blue);
    }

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