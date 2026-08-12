using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject menuPanel;

    public void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleGameStateChanged;
    }
    public void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState state)
    {
        menuPanel.SetActive(state == GameState.MainMenu);
    }

    public void OnPlayButtonPressed()
    {
        gameManager.StartGame();
    }
}