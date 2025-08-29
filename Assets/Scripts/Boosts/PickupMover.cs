using UnityEngine;

/// Moves the pickup object downward at a constant speed.
public class PickupMover : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 2f;

    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
    }
}
