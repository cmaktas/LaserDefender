using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Config/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Header("Scrolling")]
    public float backgroundScrollSpeed = 4f;

    [Header("Enemy Spawning")]
    public float baseSpawnInterval = 2f;
    public int maxEnemiesOnScreen = 10;
    
    [Header("Difficulty Scaling")]
    public float difficultyStepSeconds = 60f;
}
