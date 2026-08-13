using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private RecapController recapController;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private void OnEnable()
    {
        recapController.OnRecapFinished += HandleRecapFinished;
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
    }
    private void OnDisable()
    {
        recapController.OnRecapFinished -= HandleRecapFinished;
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleRecapFinished()
    {
        gameOverPanel.SetActive(GameStateManager.Instance.CurrentState == GameState.GameOver);

        finalScoreText.text = ScoreManager.Instance.CurrentScore.ToString();
        highScoreText.text = ScoreManager.Instance.HighScore.ToString();
    }
    private void HandleStateChanged(GameState newState)
    {
        if(newState != GameState.GameOver)
            gameOverPanel.SetActive(false);
    }

    public void OnRestartButtonPressed()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
    }

    public void OnMenuButtonPressed()
    {
        GameStateManager.Instance.SetState(GameState.MainMenu);
    }
}