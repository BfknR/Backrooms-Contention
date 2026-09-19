using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject menuPanel;

    public void Show() => menuPanel.SetActive(true);
    public void Hide() => menuPanel.SetActive(false);

    public void OnPlayButtonPressed()
    {
        gameManager.StartGame();
    }
}