using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnSeeder spawnSeeder;
    [SerializeField] private DoorActivationController doorActivationController;
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private RecapController recapController;

    private void Start()
    {
        ConsentManager.Instance.RequestConsent();

        if(!TutorialController.IsTutorialCompleted)
            GameStateManager.Instance.SetState(GameState.Tutorial);
        else
            AdMobService.Instance.ShowBanner();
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
                ScoreManager.Instance.ResetScore();
                AdMobService.Instance.HideBanner();
                DifficultyController.Instance.StartTimer();
                spawnSeeder.StartSeeding();
                doorActivationController.ResetAndStart();
                ScoreManager.Instance.ResetScore();
                recapController.ClearRecap();
                break;
            case GameState.GameOver:
                PatientPool.Instance.ReleaseAll();
                DifficultyController.Instance.StopTimer();
                AnalyticsService.Instance.LogEvent("game_over", "score", (long)ScoreManager.Instance.CurrentScore);
                AdMobService.Instance.ShowInterstitial();
                int previousHighScore = ScoreManager.Instance.HighScore;
                ScoreManager.Instance.CheckHighScore();
                StartCoroutine(recapController.PlayRecap(previousHighScore));
                break;
            case GameState.Tutorial:
                tutorialController.StartTutorial();
                break;
            case GameState.MainMenu:
                AdMobService.Instance.ShowBanner();
                break;
        }
    }

    public void StartGame()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
        AnalyticsService.Instance.LogEvent("game_started");
    }
}