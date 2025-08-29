using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Services")]
    [SerializeField] private GameOverUIController gameOverUIController;
    [SerializeField] private GameOverlayUIController gameOverlayUIController;
    [SerializeField] private ScoreService scoreService;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private CameraBoundsService cameraBounds;

    public GameOverUIController GameOverUI => gameOverUIController;
    public GameOverlayUIController GameOverlayUI => gameOverlayUIController;
    public ScoreService ScoreService => scoreService;
    public AudioManager AudioManager => audioManager;
    public CameraBoundsService CameraBounds => cameraBounds;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

