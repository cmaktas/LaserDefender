using System.Collections.Generic;
using UnityEngine;

/// Centralized management of Unity Layer indices and masks using enum-safe access.
/// Prevents typo-based bugs and improves editor-inspector consistency.
public static class LayerMasks
{
    // Enum-safe layer names. Must match Unity's layer names exactly.
    public enum Layer
    {
        Player,
        Enemy,
        Laser,
        Background
    }

    // Maps enum to Unity's internal layer index (int value).
    private static readonly Dictionary<Layer, int> _layerIndices = new()
    {
        { Layer.Player, LayerMask.NameToLayer("Player") },
        { Layer.Enemy, LayerMask.NameToLayer("Enemy") },
        { Layer.Laser, LayerMask.NameToLayer("Laser") },
        { Layer.Background, LayerMask.NameToLayer("Background") }
    };

    // Maps enum to Unity's LayerMask (bitmask form).
    private static readonly Dictionary<Layer, LayerMask> _layerMasks = new()
    {
        { Layer.Player, LayerMask.GetMask("Player") },
        { Layer.Enemy, LayerMask.GetMask("Enemy") },
        { Layer.Laser, LayerMask.GetMask("Laser") },
        { Layer.Background, LayerMask.GetMask("Background") }
    };

    /// Returns the Unity layer index (int) for a given enum-based layer.
    public static int GetLayerIndex(Layer layer)
    {
        return _layerIndices[layer];
    }

    /// Returns the LayerMask (bitmask) for a given enum-based layer.
    public static LayerMask GetMask(Layer layer)
    {
        return _layerMasks[layer];
    }

    /// Applies the given enum layer to the specified GameObject.
    /// Useful for ensuring enum-safe layer assignment instead of string-based.
    public static void ApplyLayer(GameObject obj, Layer layer)
    {
        obj.layer = GetLayerIndex(layer);
    }

    /// Validates all layer names exist in Unity's layer settings.
    /// Called automatically when the game starts.
    [RuntimeInitializeOnLoadMethod]
    private static void ValidateLayers()
    {
        foreach (var pair in _layerIndices)
        {
            if (pair.Value == -1)
            {
                Debug.LogError($"[LayerMasks] Layer not found in Unity settings: {pair.Key}");
            }
        }
    }
}
