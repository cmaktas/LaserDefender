using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Controls UI updates for player health, score, and boost effects in Game Overlay.
public class GameOverlayUIController : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private PlayerController player;

    [Header("Score")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Start()
    {
        player.onHealthChanged += UpdateHealthUI;
        ScoreService.Instance.OnScoreChanged += UpdateScoreUI;

        UpdateHealthUI(playerConfig.MaxHealth, playerConfig.MaxHealth);
        UpdateScoreUI(0);
    }

    private void UpdateHealthUI(int current, int max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;

        healthText.text = $"{current}/{max}";
    }

    private void UpdateScoreUI(int newScore)
    {
        scoreText.text = $"Score: {newScore:0000}";
    }
}
