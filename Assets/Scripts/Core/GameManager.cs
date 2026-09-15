using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnSeeder spawnSeeder;
    [SerializeField] private DoorActivationController doorActivationController;
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private RecapController recapController;
    [SerializeField] private LoadingScreenController loadingScreenController;
    [SerializeField] private PlatformZone[] platforms;

    private void Start()
    {
        ConsentManager.Instance.RequestConsent();

        Application.targetFrameRate = 60;

        loadingScreenController.OnLoadingComplete += OnLoadingFinished;
        loadingScreenController.StartLoading();

        Camera.main.transparencySortMode = TransparencySortMode.Orthographic;
    }

    private void OnLoadingFinished()
    {
        loadingScreenController.OnLoadingComplete -= OnLoadingFinished;

        if(!TutorialController.IsTutorialCompleted)
            GameStateManager.Instance.SetState(GameState.Tutorial);
        else
            GameStateManager.Instance.SetState(GameState.MainMenu);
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
                recapController.ClearRecap();
                break;
            case GameState.GameOver:
                PatientPool.Instance.ReleaseAll();
                foreach(PlatformZone platform in platforms) platform.Reset();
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