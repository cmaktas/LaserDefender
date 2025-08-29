using UnityEngine;
using System.Collections.Generic;

/// Spawns enemies either individually or in short slalom groups with spawn rules.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private EnemyVariant[] enemyVariants;
    [SerializeField] private GameSettings gameSettings;

    private float spawnTimer;
    private bool isGroupSpawning = false;
    private int groupRemaining = 0;
    private EnemyVariant currentGroupVariant;
    private Vector3 currentGroupStartPos;
    private int groupSpawned = 0;

    private readonly Dictionary<string, List<float>> variantWeightPhases = new()
    {
        { "enemy_01", new List<float> { 0.9f, 0.5f, 0.3f, 0.4f } },
        { "enemy_02", new List<float> { 0.1f, 0.3f, 0.3f, 0.4f } },
        { "enemy_03", new List<float> { 0.0f, 0.2f, 0.4f, 0.2f } }
    };

    private void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f || CountActiveEnemies() >= gameSettings.maxEnemiesOnScreen)
            return;

        if (isGroupSpawning)
            HandleGroupSpawning();
        else
            DecideNextSpawnMode();
    }

    private void HandleGroupSpawning()
    {
        SpawnGroupEnemy();
        groupRemaining--;
        groupSpawned++;
        spawnTimer = 0.2f;

        if (groupRemaining <= 0)
            isGroupSpawning = false;
    }

    private void DecideNextSpawnMode()
    {
        bool enterGroupMode = Random.value < 0.5f;

        if (enterGroupMode)
        {
            StartGroupSpawn();
            HandleGroupSpawning();
        }
        else
        {
            SpawnSingleEnemy();
            spawnTimer = gameSettings.baseSpawnInterval;
        }
    }

    private void StartGroupSpawn()
    {
        currentGroupVariant = GetWeightedRandomVariant();
        currentGroupStartPos = GetSafeSpawnPosition(1.5f); // slalom yapacağı için daha fazla margin
        int maxGroup = GetMaxGroupSizeForVariant(currentGroupVariant.ID);
        groupRemaining = Random.Range(2, maxGroup + 1);

        isGroupSpawning = true;
        groupSpawned = 0;
    }

    private void SpawnGroupEnemy()
    {
        Vector3 pos = currentGroupStartPos;
        float phase = groupSpawned * Mathf.PI / 2f;

        // Random amplitude and frequency
        float amplitude = Random.Range(1.2f, 2.5f);
        float frequency = Random.Range(1.5f, 3f);

        GameObject go = Instantiate(enemyPrefab, pos, Quaternion.identity);
        var controller = go.GetComponent<EnemyController>();
        controller.SetVariant(currentGroupVariant, slalom: true, phase: phase, amplitude: amplitude, frequency: frequency);
    }

    private void SpawnSingleEnemy()
    {
        EnemyVariant variant = GetWeightedRandomVariant();
        Vector3 pos = GetSafeSpawnPosition(1f);

        GameObject go = Instantiate(enemyPrefab, pos, Quaternion.identity);
        var controller = go.GetComponent<EnemyController>();
        controller.SetVariant(variant, slalom: false);
        controller.BoostSpeed(2f);
    }

    /// Calculates spawn positions safely within horizontal camera bounds, adjusted for margin.
    private Vector3 GetSafeSpawnPosition(float marginX)
    {
        Vector2 min = CameraBoundsService.Instance.MinBounds;
        Vector2 max = CameraBoundsService.Instance.MaxBounds;

        float x = Random.Range(min.x + marginX, max.x - marginX);
        float y = max.y + 1f;
        return new Vector3(x, y, 0f);
    }

    private int CountActiveEnemies()
    {
        float top = CameraBoundsService.Instance.MaxBounds.y;
        float bottom = CameraBoundsService.Instance.MinBounds.y;

        int count = 0;
        var enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (var enemy in enemies)
        {
            float y = enemy.transform.position.y;
            if (y <= top + 2f && y >= bottom - 2f)
                count++;
        }

        return count;
    }

    private EnemyVariant GetWeightedRandomVariant()
    {
        float time = GetElapsedGameTime();
        Dictionary<string, float> weights = GetVariantWeightsByPhase(time);

        float total = 0;
        foreach (var w in weights.Values) total += w;

        float rand = Random.value * total;
        float cumulative = 0f;

        foreach (var variant in enemyVariants)
        {
            if (!weights.ContainsKey(variant.ID)) continue;

            cumulative += weights[variant.ID];
            if (rand <= cumulative)
                return variant;
        }

        return enemyVariants[0];
    }

    private Dictionary<string, float> GetVariantWeightsByPhase(float time)
    {
        int phase = Mathf.FloorToInt(time / gameSettings.difficultyStepSeconds);

        Dictionary<string, float> result = new();

        foreach (var variant in enemyVariants)
        {
            if (variantWeightPhases.TryGetValue(variant.ID, out var weights))
            {
                int index = Mathf.Min(phase, weights.Count - 1);
                result[variant.ID] = weights[index];
            }
            else
            {
                result[variant.ID] = 0.1f;
            }
        }

        return result;
    }

    private int GetMaxGroupSizeForVariant(string id)
    {
        if (id == "enemy_03") return 1;
        if (id == "enemy_02") return 2;
        if (id == "enemy_01") return 5;
        return 3;
    }

    private float GetElapsedGameTime()
    {
        return Time.timeSinceLevelLoad;
    }
}
