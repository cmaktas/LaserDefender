using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// Defines the path configuration for enemy wave movement using waypoints.
[CreateAssetMenu(fileName = "WavePathConfig", menuName = "Scriptable Objects/Wave Path Config")]
public class WavePathConfig : ScriptableObject
{
    [Header("Path Settings")]
    [Tooltip("Parent object containing all waypoint transforms as children.")]
    [SerializeField] private Transform pathPrefab;

    [Tooltip("Movement speed of the object following this path.")]
    [SerializeField] private float moveSpeed = 5f;

    /// Public read-only access to move speed.
    public float MoveSpeed => moveSpeed;

    /// Returns the first waypoint in the path.
    public Transform GetStartingWayPoint()
    {
        return pathPrefab.GetChild(0);
    }

    /// Returns all child transforms of the path prefab as a list.
    public List<Transform> GetWayPoints()
    {
        return Enumerable.Range(0, pathPrefab.childCount)
                         .Select(i => pathPrefab.GetChild(i))
                         .ToList();
    }
}
