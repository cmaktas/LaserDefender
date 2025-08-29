using UnityEngine;

[System.Serializable]
public class LaserVariant
{
    public string ID;
    public float Speed = 1f;
    public float Damage = 1f;
    public float FireCooldown = 0.25f;
    public Sprite Sprite;
    public Vector2 ColliderSize;
}
