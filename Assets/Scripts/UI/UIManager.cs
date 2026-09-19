using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private MainMenuUI mainMenu;
    [SerializeField] private HUDUI hud;
    [SerializeField] private GameOverUI gameOver;

    public void HideAll()
    {
        mainMenu.Hide();
        hud.Hide();
        gameOver.Hide();
    }

    public void ShowMainMenu()
    {
        HideAll();
        mainMenu.Show();
    }

    public void ShowHUD()
    {
        HideAll();
        hud.Show();
    }

    public void ShowGameOver()
    {
        HideAll();
        gameOver.Show();
    }
}
