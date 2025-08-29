using System.Collections.Generic;
using UnityEngine;

/// Handles object movement along a predefined waypoint path.
public class PathFinder : MonoBehaviour
{
    [Header("Wave Configuration")]
    [Tooltip("Path configuration for this enemy.")]
    [SerializeField] private WavePathConfig wavePathConfig;

    private List<Transform> wayPoints;
    private int wayPointIndex = 0;
    private const float reachThreshold = 0.01f;

    void Start()
    {
        InitializePath();
    }

    void Update()
    {
        FollowPath();
    }

    /// Initializes waypoint data and sets the starting position.
    private void InitializePath()
    {
        wayPoints = wavePathConfig.GetWayPoints();
        transform.position = wayPoints[wayPointIndex].position;
    }

    /// Moves the object along the defined path, and destroys it upon completion.
    private void FollowPath()
    {
        if (wayPointIndex >= wayPoints.Count) return;

        Vector3 targetPosition = wayPoints[wayPointIndex].position;
        float delta = wavePathConfig.MoveSpeed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, delta);

        // Use threshold instead of direct float comparison
        if (Vector2.Distance(transform.position, targetPosition) < reachThreshold)
        {
            wayPointIndex++;

            if (wayPointIndex >= wayPoints.Count)
            {
                Destroy(gameObject);
            }
        }
    }
}
