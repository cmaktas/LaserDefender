using UnityEngine;

[CreateAssetMenu(fileName = "BoostEffect_Shield", menuName = "Boosts/Shield Boost")]
public class ShieldBoostEffect : ScriptableObject, IBoostEffect
{
    public float duration = 10f;

    public void Apply(PlayerController player)
    {
        player.ActivateShield(duration);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShieldUp();
    }
}
