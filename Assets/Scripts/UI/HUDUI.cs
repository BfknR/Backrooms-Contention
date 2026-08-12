using TMPro;
using UnityEngine;

public class HUDUI : MonoBehaviour
{
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    
    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleGameStateChanged;
        ScoreManager.Instance.OnScoreChanged += HandleScoreChanged;
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleGameStateChanged;
        ScoreManager.Instance.OnScoreChanged -= HandleScoreChanged;       
    }

    private void HandleGameStateChanged(GameState state)
    {
        hudPanel.SetActive(state == GameState.Playing);
    }

    private void HandleScoreChanged(int newScore)
    {
        scoreText.text = newScore.ToString();
    }
}