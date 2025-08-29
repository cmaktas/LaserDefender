using UnityEngine;
using System;

public class ScoreService : MonoBehaviour
{
    public static ScoreService Instance { get; private set; }

    public event Action<int> OnScoreChanged;

    private int currentScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        OnScoreChanged?.Invoke(currentScore);
    }

    public int GetScore() => currentScore;

    public void ResetScore()
    {
        currentScore = 0;
        OnScoreChanged?.Invoke(currentScore);
    }
}
