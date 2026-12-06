using UnityEngine;

/// <summary>
/// Spawns Gold, Silver, and Copper coin prefabs at random positions from above
/// at a configurable interval, fall speed, and spawn rate weights.
/// </summary>
public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    [SerializeField] private GameObject goldCoinPrefab;
    [SerializeField] private GameObject silverCoinPrefab;
    [SerializeField] private GameObject copperCoinPrefab;

    [Header("Spawn Parameters (Adjustable)")]
    [Tooltip("Seconds between each spawned coin.")]
    [SerializeField] private float interval = 0.8f;

    [Tooltip("Downward falling speed assigned to spawned coins.")]
    [SerializeField] private float speed = 3.5f;

    [Tooltip("Spawn weight/rate for Gold coin (1000).")]
    [SerializeField] private float goldRate = 10f;

    [Tooltip("Spawn weight/rate for Silver coin (100).")]
    [SerializeField] private float silverRate = 30f;

    [Tooltip("Spawn weight/rate for Copper coin (10).")]
    [SerializeField] private float copperRate = 60f;

    [Header("Spawn Area")]
    [SerializeField] private float spawnY = 8.0f;
    [SerializeField] private float minX = -4.2f;
    [SerializeField] private float maxX = 4.2f;
    [SerializeField] private float minZ = -4.2f;
    [SerializeField] private float maxZ = 4.2f;

    private float timer;
    private bool isSpawning = true;

    public float Interval
    {
        get => interval;
        set => interval = Mathf.Max(0.05f, value);
    }

    public float Speed
    {
        get => speed;
        set => speed = Mathf.Max(0.1f, value);
    }

    public float GoldRate
    {
        get => goldRate;
        set => goldRate = Mathf.Max(0f, value);
    }

    public float SilverRate
    {
        get => silverRate;
        set => silverRate = Mathf.Max(0f, value);
    }

    public float CopperRate
    {
        get => copperRate;
        set => copperRate = Mathf.Max(0f, value);
    }

    private void Update()
    {
        if (!isSpawning)
        {
            return;
        }

        timer += Time.deltaTime;
        float safeInterval = Mathf.Max(0.05f, interval);

        if (timer >= safeInterval)
        {
            timer -= safeInterval;
            SpawnRandomCoin();
        }
    }

    /// <summary>
    /// Starts or resumes spawning coins.
    /// </summary>
    public void StartSpawning()
    {
        isSpawning = true;
    }

    /// <summary>
    /// Stops spawning new coins.
    /// </summary>
    public void StopSpawning()
    {
        isSpawning = false;
    }

    /// <summary>
    /// Spawns one coin chosen by the configured rates at a random position in the spawn area.
    /// </summary>
    public void SpawnRandomCoin()
    {
        GameObject prefab = ChooseCoinPrefab();
        if (prefab == null)
        {
            return;
        }

        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);
        Vector3 spawnPos = new Vector3(x, spawnY, z);

        GameObject spawned = Instantiate(prefab, spawnPos, prefab.transform.rotation);
        if (spawned.TryGetComponent<FallingItem>(out FallingItem item))
        {
            item.Initialize(speed);
        }
    }

    private GameObject ChooseCoinPrefab()
    {
        float g = goldCoinPrefab != null ? Mathf.Max(0f, goldRate) : 0f;
        float s = silverCoinPrefab != null ? Mathf.Max(0f, silverRate) : 0f;
        float c = copperCoinPrefab != null ? Mathf.Max(0f, copperRate) : 0f;

        float total = g + s + c;
        if (total <= 0f)
        {
            if (copperCoinPrefab != null) return copperCoinPrefab;
            if (silverCoinPrefab != null) return silverCoinPrefab;
            return goldCoinPrefab;
        }

        float roll = Random.Range(0f, total);
        if (roll < g)
        {
            return goldCoinPrefab;
        }

        if (roll < g + s)
        {
            return silverCoinPrefab;
        }

        return copperCoinPrefab;
    }
}
