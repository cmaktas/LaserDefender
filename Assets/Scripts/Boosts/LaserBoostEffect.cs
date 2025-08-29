using UnityEngine;

[CreateAssetMenu(fileName = "BoostEffect_Laser", menuName = "Boosts/Laser Variant Boost")]
public class LaserBoostEffect : ScriptableObject, IBoostEffect
{
    public string boostedVariantID;
    public float duration;

    public void Apply(PlayerController player)
    {
        Debug.Log($"[LaserBoostEffect] Applying laser variant boost: {boostedVariantID} for {duration}s");
        player.ActivateLaserBoost(boostedVariantID, duration);
    }
}
