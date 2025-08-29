using System.Collections;
using UnityEngine;

/// Controls movement, visuals, and combat for an enemy ship.
public class EnemyController : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private EnemyLaserConfig laserConfig;
    [SerializeField] private GameObject laserPrefab;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;

    private EnemyVariant currentVariant;
    private string laserVariantID;
    private float fireTimer;
    private int currentHealth;
    private float moveSpeed;

    private Transform firePoint;
    private Vector3 startPosition;

    // Movement flags
    private bool isSlalom;
    private float slalomAmplitude;
    private float slalomFrequency;
    private float slalomPhaseOffset;

    /// Sets the enemy's stats and visual template based on variant.
    public void SetVariant(EnemyVariant variant, bool slalom = false, float phase = 0f, float amplitude = 1f, float frequency = 1f)
    {
        if (variant == null || variant.VisualTemplatePrefab == null)
        {
            Debug.LogError("[EnemyController] Variant or VisualTemplatePrefab is null!");
            return;
        }

        currentVariant = variant;

        GameObject visual = Instantiate(variant.VisualTemplatePrefab, transform);
        visual.transform.localPosition = Vector3.zero;

        PolygonCollider2D templateCollider = visual.GetComponent<PolygonCollider2D>();
        firePoint = visual.transform.Find("FirePoint");

        if (!templateCollider || !firePoint)
        {
            Debug.LogError("[EnemyController] Visual template missing collider or FirePoint!");
            return;
        }

        PolygonCollider2D ownCollider = GetComponent<PolygonCollider2D>();
        if (ownCollider && templateCollider)
        {
            ownCollider.pathCount = templateCollider.pathCount;
            for (int i = 0; i < templateCollider.pathCount; i++)
                ownCollider.SetPath(i, templateCollider.GetPath(i));
        }

        laserVariantID = variant.LaserVariantID;
        currentHealth = variant.MaxHealth;
        moveSpeed = variant.MoveSpeed;

        startPosition = transform.position;

        isSlalom = slalom;
        slalomPhaseOffset = phase;
        slalomAmplitude = amplitude;
        slalomFrequency = frequency;
    }

    private void Update()
    {
        HandleMovement();
        HandleFiring();
    }

    /// Moves enemy in a downward slalom or straight path.
    private void HandleMovement()
    {
        Vector3 pos = transform.position;

        if (isSlalom)
        {
            float maxLeft = startPosition.x - CameraBoundsService.Instance.MinBounds.x;
            float maxRight = CameraBoundsService.Instance.MaxBounds.x - startPosition.x;
            float safeAmplitude = Mathf.Min(maxLeft, maxRight) * 1.2f;

            float xOffset = Mathf.Sin(Time.time * slalomFrequency + slalomPhaseOffset) * Mathf.Min(slalomAmplitude, safeAmplitude);
            pos.x = startPosition.x + xOffset;
        }

        pos += Vector3.down * moveSpeed * Time.deltaTime;
        transform.position = pos;
    }

    /// Fires a laser downward based on cooldown and variant.
    private void HandleFiring()
    {
        if (firePoint == null) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            GameObject laser = Instantiate(laserPrefab, firePoint.position, Quaternion.identity);
            LayerMasks.ApplyLayer(laser, LayerMasks.Layer.Laser);
            laser.GetComponent<LaserController>().Initialize(laserConfig, laserVariantID, Vector2.down);

            var data = laserConfig.Variants.Find(v => v.ID == laserVariantID);
            fireTimer = data != null ? data.FireCooldown : 0.5f;
        }
    }

    /// Takes damage and destroys the enemy if health drops to zero.
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            GameManager.Instance.ScoreService.AddScore(currentVariant.ScoreValue);
            DelayedDestroy(); // Default: 0.5f saniye sonra sil
        }
    }

    /// Triggers delayed destruction of enemy object.
    private void DelayedDestroy(float delaySeconds = 0.2f)
    {
        if (explosionEffect != null)
        {
            // Instantiate explosion at enemy's position
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        StartCoroutine(DelayedDestroyRoutine(delaySeconds));
    }


    private IEnumerator DelayedDestroyRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }


    /// Boosts the enemy ship's downward movement speed.
    public void BoostSpeed(float multiplier)
    {
        moveSpeed *= multiplier;
    }

    /// Handles collision with player laser and takes appropriate damage.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("PlayerLaser")) return;

        var laser = other.GetComponent<LaserController>();
        if (laser == null) return;

        TakeDamage(laser.Damage);

        // Delay laser destruction for better visual overlap
        laser.DelayedDestroy(); // 0.5f default ama override edilebilir
    }
}
