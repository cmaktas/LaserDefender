using UnityEngine;

[CreateAssetMenu(fileName = "BoostEffect_Speed", menuName = "Boosts/Speed Boost")]
public class SpeedBoostEffect : ScriptableObject, IBoostEffect
{
    public float speedMultiplier = 3f;
    public float duration = 10f;

    public void Apply(PlayerController player)
    {
        player.ActivateSpeedBoost(speedMultiplier, duration);
    }
}
