using UnityEngine;

/// Destroys the object if it goes below a certain Y threshold.
public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float yThreshold = -10f;

    private void Update()
    {
        if (transform.position.y < yThreshold)
        {
            Destroy(gameObject);
        }
    }
}
