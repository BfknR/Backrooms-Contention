using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SpawnSeeder spawnSeeder;
    [SerializeField] private DoorActivationController doorActivationController;
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private RecapController recapController;
    [SerializeField] private LoadingScreenController loadingScreenController;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private PlatformZone[] platforms;
    [SerializeField] private float wrongPlatformWarningDuration = 0.6f;
    [SerializeField] private float deathStaggerDelay = 0.15f;
    [Tooltip("Safety net: the longest the game-over sequence waits for patients to finish dying before force-releasing them.")]
    [SerializeField] private float deathWaitTimeout = 5f;

#if UNITY_EDITOR
    [Header("DEBUG - Editor Only")]
    [SerializeField] private bool debugForceTutorial;
    [SerializeField] private bool debugSkipLoadingScreen;

    public bool DebugForceTutorial => debugForceTutorial;
    public bool DebugSkipLoadingScreen => debugSkipLoadingScreen;
#endif

    private void Start()
    {
        ConsentManager.Instance.RequestConsent();

        Application.targetFrameRate = 60;
        Camera.main.transparencySortMode = TransparencySortMode.Orthographic;

        uiManager.HideAll();

#if UNITY_EDITOR
        if (debugSkipLoadingScreen)
        {
            loadingScreenController.gameObject.SetActive(false);
            DecideInitialState();
            return;
        }
#endif

        loadingScreenController.OnLoadingComplete += OnLoadingFinished;
        loadingScreenController.StartLoading();

    }

    private void OnLoadingFinished()
    {
        loadingScreenController.OnLoadingComplete -= OnLoadingFinished;
        DecideInitialState();
    }

    private void DecideInitialState()
    {
#if UNITY_EDITOR
        if (debugForceTutorial)
        {
            GameStateManager.Instance.SetState(GameState.Tutorial);
            return;
        }
#endif
        if(!TutorialController.IsTutorialCompleted)
            GameStateManager.Instance.SetState(GameState.Tutorial);
        else
        {
            // MainMenu is the default state, so SetState fires no event on first entry
            uiManager.ShowMainMenu();
            AdMobService.Instance.ShowBanner();
            GameStateManager.Instance.SetState(GameState.MainMenu);
        }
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
                uiManager.ShowHUD();
                ScoreManager.Instance.ResetScore();
                AdMobService.Instance.HideBanner();
                DifficultyController.Instance.StartTimer();
                spawnSeeder.StartSeeding();
                doorActivationController.ResetAndStart();
                recapController.ClearRecap();
                break;
            case GameState.GameOver:
                uiManager.HideAll(); // game-over panel is shown by PlayGameOverSequence
                foreach(PlatformZone platform in platforms) platform.Reset();
                DifficultyController.Instance.StopTimer();
                AnalyticsService.Instance.LogEvent("game_over", "score", ScoreManager.Instance.CurrentScore);
                int previousHighScore = ScoreManager.Instance.HighScore;
                ScoreManager.Instance.CheckHighScore();
                StartCoroutine(PlayGameOverSequence(previousHighScore));
                break;
            case GameState.Tutorial:
                uiManager.HideAll();
                tutorialController.StartTutorial();
                break;
            case GameState.MainMenu:
                uiManager.ShowMainMenu();
                AdMobService.Instance.ShowBanner();
                break;
        }
    }

    private IEnumerator PlayGameOverSequence(int previousHighScore)
    {
        InputBlocker.SetBlocking(true);

        Patient offender = GameOverContext.OffendingPatient;
        GameOverContext.OffendingPatient = null;

        List<Patient> others = new List<Patient>(PatientPool.Instance.ActivePatients);
        others.Remove(offender);

        foreach (Patient p in others)
            p.Pause();

        if (offender != null)
        {
            offender.PlayWarning(wrongPlatformWarningDuration);
            yield return new WaitForSeconds(wrongPlatformWarningDuration);

            offender.Kill();
            yield return WaitUntilOrTimeout(() => offender.State == PatientState.Pooled, deathWaitTimeout);
        }

        foreach (Patient p in others)
        {
            p.Kill();
            yield return new WaitForSeconds(deathStaggerDelay);
        }

        // A patient releases itself once its death animation ends. Waiting on that state, rather than
        // counting death events, means a patient that never signals cannot stall the game over.
        yield return WaitUntilOrTimeout(() => others.TrueForAll(p => p.State == PatientState.Pooled), deathWaitTimeout);

        AdMobService.Instance.ShowInterstitial();

        PatientPool.Instance.ReleaseAll(); // safety net for any stragglers not captured above

        uiManager.ShowGameOver(); // must be visible before the recap spawns its patients
        yield return StartCoroutine(recapController.PlayRecap(previousHighScore));
        
        ReviewPrompter.Instance.TryPrompt(true);
        InputBlocker.SetBlocking(false);
    }

    private static IEnumerator WaitUntilOrTimeout(Func<bool> condition, float timeout)
    {
        float elapsed = 0f;
        while (!condition() && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    public void StartGame()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
        AnalyticsService.Instance.LogEvent("game_started");
    }
}