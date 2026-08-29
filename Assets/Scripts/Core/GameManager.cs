using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnSeeder spawnSeeder;
    [SerializeField] private TutorialController tutorialController;

    private void Start()
    {
        ConsentManager.Instance.RequestConsent();

        if(!TutorialController.IsTutorialCompleted)
            GameStateManager.Instance.SetState(GameState.Tutorial);
    }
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
        switch (newState)
        {
            case GameState.Playing:
                DifficultyController.Instance.StartTimer();
                spawnSeeder.StartSeeding();
                break;
            case GameState.GameOver:
                PatientPool.Instance.ReleaseAll();
                DifficultyController.Instance.StopTimer();
                break;
            case GameState.Tutorial:
                tutorialController.StartTutorial();
                break;
        }
    }

    public void StartGame()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
    }
}