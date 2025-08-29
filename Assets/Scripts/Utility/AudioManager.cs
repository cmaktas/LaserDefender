using UnityEngine;

/// Handles all game audio in a centralized and event-driven manner.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("SFX Clips")]
    public AudioClip shieldUpClip;
    public AudioClip shieldDownClip;
    public AudioClip playerDefaultLaserClip;
    public AudioClip playerBetterLaserClip;
    public AudioClip explosionClip;
    public AudioClip healClip;
    public AudioClip gameOverClip;
    public AudioClip buttonClickClip;
    public AudioClip speedBoost;
    public AudioClip mainMusicClip;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0.25f;
    }

    private void Start()
    {
        if (!musicSource.isPlaying)
            PlayMainMusic();
    }

    /// Plays a given sound effect clip once.
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayMainMusic()
    {
        if (mainMusicClip == null) return;

        musicSource.clip = mainMusicClip;
        musicSource.Play();
    }

    /// Shorthand for known events
    public void PlayShieldUp() => PlaySFX(shieldUpClip);
    public void PlayShieldDown() => PlaySFX(shieldDownClip);
    public void PlayExplosion() => PlaySFX(explosionClip);
    public void PlayPlayerDefaultLaser() => PlaySFX(playerDefaultLaserClip);
    public void PlayPlayerBetterLaser() => PlaySFX(playerBetterLaserClip);
    public void PlayHeal() => PlaySFX(healClip);
    public void PlayGameOver() => PlaySFX(gameOverClip);
    public void PlayUIButton() => PlaySFX(buttonClickClip);
    public void PlaySpeedBoost() => PlaySFX(speedBoost);
    
}
