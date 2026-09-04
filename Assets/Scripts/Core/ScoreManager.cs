using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private const string HighScoreKey = "HighScore";

    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }
    public int RedCount { get; private set; }
    public int BlueCount { get; private set; }
    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        HighScore = 10;
    }

    public void Increment(PatientColor color)
    {
        if(color == PatientColor.Red) RedCount++;
        else if(color == PatientColor.Blue) BlueCount++;

        CurrentScore++;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        RedCount = BlueCount = 0;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void CheckHighScore()
    {
        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
        }
    }
}