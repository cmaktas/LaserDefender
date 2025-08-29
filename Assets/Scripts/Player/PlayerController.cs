using UnityEngine;
using System.Collections;
using System.Linq;

// Handles the movement and firing logic of the player's spaceship.
public class PlayerController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerLaserConfig laserConfig;
    [SerializeField] private GameOverUIController gameOverUI;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private GameObject speedVisual;

    [Header("Bounds")]
    [SerializeField] private float bottomUIOffset = 2f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;
    
    private string currentLaserVariantID;
    private float fireTimer;
    private Coroutine revertCoroutine;
    private float currentMoveSpeed;
    private int currentHealth;
    private bool isShielded;
    private float halfWidth;
    private float halfHeight;
    private Coroutine shieldCoroutine;

    public System.Action<int, int> onHealthChanged;

    private void Awake()
    {
        currentLaserVariantID = playerConfig.defaultLaserVariantID;
        currentMoveSpeed = playerConfig.MoveSpeed;
        currentHealth = playerConfig.MaxHealth;
        halfWidth = spriteRenderer.bounds.extents.x;
        halfHeight = spriteRenderer.bounds.extents.y;
    }

    private void Update()
    {
        HandleMovement();
        HandleFiring();
    }

    private void HandleMovement()
    {
        Vector2 move = inputReader.MoveInput;
        Vector3 movement = new(move.x, move.y, 0f);
        transform.Translate(currentMoveSpeed * Time.deltaTime * movement);

        Vector3 clampedPos = transform.position;
        Vector2 min = CameraBoundsService.Instance.MinBounds;
        Vector2 max = CameraBoundsService.Instance.MaxBounds;

        clampedPos.x = Mathf.Clamp(clampedPos.x, min.x + halfWidth, max.x - halfWidth);
        clampedPos.y = Mathf.Clamp(clampedPos.y, min.y + bottomUIOffset, max.y - halfHeight);

        transform.position = clampedPos;
    }


    private void HandleFiring()
    {
        fireTimer -= Time.deltaTime;

        if (inputReader.IsFiring && fireTimer <= 0f)
        {
            Fire();
            var variant = laserConfig.Variants.Find(v => v.ID == currentLaserVariantID);
            fireTimer = variant != null ? variant.FireCooldown : 0.25f;
        }
    }

    private void Fire()
    {
        GameObject laser = Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
        LayerMasks.ApplyLayer(laser, LayerMasks.Layer.Laser);
        System.Action playLaserSound = currentLaserVariantID == "player_better_damage_laser"
            ? GameManager.Instance.AudioManager.PlayPlayerBetterLaser
            : GameManager.Instance.AudioManager.PlayPlayerDefaultLaser;

        playLaserSound();
        laser.GetComponent<LaserController>().Initialize(laserConfig, currentLaserVariantID, Vector2.up);
    }


    // Laser boost
    public void ActivateLaserBoost(string boostedID, float duration)
    {
        if (revertCoroutine != null)
            StopCoroutine(revertCoroutine);

        currentLaserVariantID = boostedID;
        revertCoroutine = StartCoroutine(RevertLaserAfter(duration));
    }

    private IEnumerator RevertLaserAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        currentLaserVariantID = playerConfig.defaultLaserVariantID;
    }

    // Speed boost
    public void ActivateSpeedBoost(float multiplier, float duration)
    {
        GameManager.Instance.AudioManager.PlaySpeedBoost();
        currentMoveSpeed = playerConfig.MoveSpeed * multiplier;
        if (speedVisual != null)
            speedVisual.SetActive(true);
        StartCoroutine(RevertSpeedAfter(duration));
    }

    private IEnumerator RevertSpeedAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        currentMoveSpeed = playerConfig.MoveSpeed;
        if (speedVisual != null)
            speedVisual.SetActive(false);
    }

    // Shield
    public void ActivateShield(float duration)
    {
        GameManager.Instance.AudioManager.PlayShieldUp();
        isShielded = true;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        // Stop previous shield coroutine if active
        if (shieldCoroutine != null)
            StopCoroutine(shieldCoroutine);

        // Start and keep track of new coroutine
        shieldCoroutine = StartCoroutine(RevertShieldAfter(duration));
    }


    private IEnumerator RevertShieldAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        isShielded = false;
        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        GameManager.Instance.AudioManager.PlayShieldDown();
    }

    // Heal
    public void Heal(int amount)
    {
        GameManager.Instance.AudioManager.PlayHeal();
        currentHealth += amount;
        if (currentHealth > playerConfig.MaxHealth)
            currentHealth = playerConfig.MaxHealth;

        Debug.Log($"[PlayerController] Healed by {amount}, Current Health: {currentHealth}");
        onHealthChanged?.Invoke(currentHealth, playerConfig.MaxHealth);
    }

    /// Detects collision with enemy laser and applies damage.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("EnemyLaser")) return;

        LaserController laser = other.GetComponent<LaserController>();
        if (laser == null)
        {
            Debug.LogWarning("[PlayerController] Enemy laser has no LaserController attached.");
            return;
        }

        int damage = Mathf.CeilToInt(laser.Damage); // Convert float to int damage
        TakeDamage(damage);

        Destroy(other.gameObject); // Optional: destroy laser after hit
    }

    public void TakeDamage(int amount)
    {
        if (isShielded) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        onHealthChanged?.Invoke(currentHealth, playerConfig.MaxHealth);

        if (currentHealth == 0)
            Die();
    }

    private void Die()
    {
        Debug.Log("[PlayerController] Player died.");
        GameManager.Instance.GameOverUI.TriggerGameOverDelayed(1f);
        GameManager.Instance.AudioManager.PlayExplosion();
        if (explosionEffect != null)
        {
            // Instantiate explosion at enemy's position
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

}
