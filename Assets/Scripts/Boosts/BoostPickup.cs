using UnityEngine;

// Triggers any boost effect when picked up by the player
public class BoostPickup : MonoBehaviour
{
    [SerializeField] private ScriptableObject boostEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[BoostPickup] Triggered by: {other.name}");
        PlayerController playerController = other.GetComponent<PlayerController>();
        if (!other.CompareTag("Player")) return;

        if (boostEffect is IBoostEffect effect)
        {
            effect.Apply(playerController);
            Destroy(gameObject);
        }
    }
}
