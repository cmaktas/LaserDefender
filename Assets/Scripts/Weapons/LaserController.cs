using UnityEngine;
using System.Collections;

/// Controls laser movement and visual setup based on config
public class LaserController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D boxCollider;

    private float speed;
    private float lifetime;
    private float damage;
    private Vector2 direction;

    public int Damage => Mathf.RoundToInt(damage);

    // Applies configuration to the laser (speed, damage, sprite, collider, etc.)
    public void Initialize(LaserConfig config, string variantID, Vector2 dir)
    {
        direction = dir;
        lifetime = config.Lifetime;

        var variant = config.Variants.Find(v => v.ID == variantID);
        if (variant == null)
        {
            Debug.LogWarning($"[LaserController] Variant with ID '{variantID}' not found.");
            return;
        }

        speed = variant.Speed;
        damage = variant.Damage;

        if (spriteRenderer != null)
            spriteRenderer.sprite = variant.Sprite;

        if (boxCollider != null)
            boxCollider.size = spriteRenderer.sprite.bounds.size;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(speed * Time.deltaTime * direction);
    }

    /// Delays destruction of the laser to give time for visual overlap
    public void DelayedDestroy(float delaySeconds = 0.1f)
    {
        StartCoroutine(DelayedDestroyRoutine(delaySeconds));
    }

    private IEnumerator DelayedDestroyRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
