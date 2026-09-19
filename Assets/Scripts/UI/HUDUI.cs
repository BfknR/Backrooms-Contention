using TMPro;
using UnityEngine;

public class HUDUI : MonoBehaviour
{
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    
    private void OnEnable()
    {
        ScoreManager.Instance.OnScoreChanged += HandleScoreChanged;
    }

    private void OnDisable()
    {
        ScoreManager.Instance.OnScoreChanged -= HandleScoreChanged;
    }

    public void Show() => hudPanel.SetActive(true);
    public void Hide() => hudPanel.SetActive(false);

    private void HandleScoreChanged(int newScore)
    {
        scoreText.text = newScore.ToString();
    }
}