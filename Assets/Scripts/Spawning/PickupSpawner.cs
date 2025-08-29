using UnityEngine;

/// Spawns pickups at random X positions at the top of the screen.
public class PickupSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] pickupPrefabs;
    [SerializeField] private float spawnInterval = 8f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnPickup), 2f, spawnInterval);
    }

    private void SpawnPickup()
    {
        int index = Random.Range(0, pickupPrefabs.Length);

        Vector2 min = CameraBoundsService.Instance.MinBounds;
        Vector2 max = CameraBoundsService.Instance.MaxBounds;

        float spawnY = max.y + 1f;
        float spawnX = Random.Range(min.x + 0.5f, max.x - 0.5f);

        Vector3 spawnPos = new(spawnX, spawnY, 0f);
        Instantiate(pickupPrefabs[index], spawnPos, Quaternion.identity);
    }

}
