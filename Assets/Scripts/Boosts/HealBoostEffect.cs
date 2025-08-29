using UnityEngine;

[CreateAssetMenu(fileName = "BoostEffect_Heal", menuName = "Boosts/Heal Boost")]
public class HealBoostEffect : ScriptableObject, IBoostEffect
{
    public int healAmount = 25;

    public void Apply(PlayerController player)
    {
        player.Heal(healAmount);
    }
}
