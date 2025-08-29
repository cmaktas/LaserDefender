using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Config/Player Config")]
public class PlayerConfig : ScriptableObject
{
    [Header("Movement")]
    public float MoveSpeed = 5f;

    [Header("Health")]
    public int MaxHealth = 100;

    [Header("Combat")]
    public string defaultLaserVariantID = "player_default_laser";
}
