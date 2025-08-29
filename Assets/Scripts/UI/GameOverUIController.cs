using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

/// Controls the Game Over screen: score, time, and replay.
public class GameOverUIController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI timePlayedText;

    private float gameStartTime;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (gameOverCanvas == null)
        {
            Debug.LogError("[GameOverUIController] GameOverCanvas reference is NULL!");
            return;
        }
        gameStartTime = Time.time;
        gameOverCanvas.SetActive(false);
    }

    /// Triggers Game Over screen with data populated from services.
    public void ShowGameOver()
    {
        Debug.Log("[GameOverUIController] ShowGameOver() called.");

        int score = ScoreService.Instance != null ? ScoreService.Instance.GetScore() : 0;

        float duration = Time.time - gameStartTime;
        int minutes = Mathf.FloorToInt(duration / 60f);
        int seconds = Mathf.FloorToInt(duration % 60f);

        finalScoreText.text = $"Score: {score:D4}";
        timePlayedText.text = $"Time: {minutes:D2}:{seconds:D2}";

        gameOverCanvas.SetActive(true);
    }


    /// Reloads the current scene to replay the game.
    public void OnReplayButtonPressed()
    {
        AudioManager.Instance.PlayUIButton();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void TriggerGameOverDelayed(float delaySeconds)
    {
        StartCoroutine(DelayedShowGameOver(delaySeconds));
    }

    private IEnumerator DelayedShowGameOver(float delaySeconds)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);
        Time.timeScale = 0f;
        AudioManager.Instance.PlayGameOver();
        ShowGameOver();
    }

    public void Hide()
    {
        gameOverCanvas.SetActive(false);
    }
}
