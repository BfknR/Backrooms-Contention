using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    public void Show() => gameOverPanel.SetActive(true);
    public void Hide() => gameOverPanel.SetActive(false);

    public void OnRestartButtonPressed()
    {
        GameStateManager.Instance.SetState(GameState.Playing);
    }

    public void OnMenuButtonPressed()
    {
        GameStateManager.Instance.SetState(GameState.MainMenu);
    }
}