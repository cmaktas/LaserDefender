using UnityEngine;

/// Destroys the attached GameObject after a delay.
public class DestroyAfter : MonoBehaviour
{
    [Tooltip("Time in seconds before the GameObject is destroyed.")]
    [SerializeField] private float lifetime = 1f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
