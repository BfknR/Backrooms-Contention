using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
    }
    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState newState)
    {
        gameOverPanel.SetActive(newState == GameState.GameOver);

        if(newState == GameState.GameOver)
        {
            finalScoreText.text = ScoreManager.Instance.CurrentScore.ToString();
            highScoreText.text = ScoreManager.Instance.HighScore.ToString();
        }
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