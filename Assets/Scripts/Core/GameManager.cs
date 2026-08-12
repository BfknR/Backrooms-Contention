using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnSeeder spawnSeeder;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        if (newState == GameState.Playing)
        {
            DifficultyController.Instance.StartTimer();
            spawnSeeder.StartSeeding();
        }
        else if (newState == GameState.GameOver)
        {
            PatientPool.Instance.ReleaseAll();
            DifficultyController.Instance.StopTimer();
        }
    }

    public void StartGame()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
    }
}