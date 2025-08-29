using System.Collections.Generic;
using UnityEngine;

/// Base class for all laser configurations
public abstract class LaserConfig : ScriptableObject
{
    [Header("Lifetime Settings")]
    public float Lifetime = 3f;

    [Header("Variants")]
    public List<LaserVariant> Variants = new();

    /// Called when the ScriptableObject is loaded into memory.
    private void OnEnable()
    {
        if (Lifetime <= 1f)
            Debug.LogError($"[LaserConfig] Lifetime for {name} seems too low: {Lifetime}");
    }
}
