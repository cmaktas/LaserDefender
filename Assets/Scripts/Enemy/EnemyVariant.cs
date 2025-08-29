using UnityEngine;

/// Stores visual, movement and combat data for an enemy type.
[CreateAssetMenu(fileName = "EnemyVariant", menuName = "Enemy/Enemy Variant")]
public class EnemyVariant : ScriptableObject
{
    [Header("General")]
    public string ID;
    public int MaxHealth = 10;
    public float MoveSpeed = 1f;
    public string LaserVariantID = "enemy_default_laser";

    [Header("Score")]
    public int ScoreValue = 10;

    [Header("Prefab Template")]
    public GameObject VisualTemplatePrefab;
}
