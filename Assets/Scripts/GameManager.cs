using UnityEngine;
using System.Collections;

public partial class GameManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject smallEnemy;
    [SerializeField] private GameObject bigEnemy;
    [SerializeField] private GameObject asteroid;
    [SerializeField] private GameObject asteroidNormal;
    [SerializeField] private GameObject asteroidSmall;
    [SerializeField] private GameObject star;
    [SerializeField] private GameObject starBig;
    [SerializeField] private GameObject starBigger;
    [SerializeField] private GameObject enemySpawner;

    [Header("Wave Settings")]
    [Range(0f, 1f)] public float difficulty = 0.2f;
    [Tooltip("Time in seconds between enemy spawns")]
    public float spawnRate = 2f;
    public int wave = 0;
    public int enemiesAmount = 10;
    
    [Header("Asteroid Settings")]
    [Tooltip("Time in seconds between asteroid spawns")]
    public float asteroidSpawnRate = 1f;
    
    [Header("Star Settings")]
    [Tooltip("Time in seconds between star spawn attempts")]
    public float starSpawnRate = 0.8f;
    [Range(0f, 1f)]
    [Tooltip("Probability of spawning a star (0-1)")]
    public float starSpawnProbability = 0.6f;
    
    [Header("Enemy Speed Scaling")]
    [Tooltip("Speed multiplier that increases each wave")]
    public float speedMultiplierPer2Wave = 0.1f;
    
    [Header("Multiplier Scaling")]
    [Tooltip("Multiplier increase per wave (e.g., 0.1 = +0.1X per wave)")]
    public float multiplierIncreasePerWave = 0.1f;
    
    private int enemiesLeft;
    private bool waveComplete = true;
    private float currentSpeedMultiplier = 1.0f;
    // Extra multiplier applied during temporary modes like Invincibility
    [HideInInspector] public float extraSpeedMultiplier = 1.0f;

    [Header("One-Hit Enemy Settings")]
    [SerializeField] private GameObject oneHitEnemyPrefab;
    [SerializeField] private GameObject warningIconPrefab;
    [SerializeField] private float oneHitBaseSpawnInterval = 8f;   // khoảng thời gian spawn ở wave 3
    [SerializeField] private float oneHitSpawnIntervalDecrease = 0.8f; // giảm mỗi wave
    [SerializeField] private float oneHitMinSpawnInterval = 2f;   // giới hạn nhanh nhất

    public bool canSpawn = false;
    private float currentOneHitInterval;
    private bool oneHitSpawning = false;
    private bool _gameWavesBegun = false;

    private void Start()
    {
        // Start star spawning immediately (runs continuously)
        InvokeRepeating(nameof(SpawnStar), 0.5f, starSpawnRate);
        
        // Update wave counter at start
        UpdateWaveCounter();
        currentOneHitInterval = oneHitBaseSpawnInterval;
        
    }

    private void FixedUpdate()
    {
        // Do not auto-complete waves before spawning is initialized
        if (!canSpawn) return;
        if (enemiesLeft <= 0 && !waveComplete)
        {
            waveComplete = true;
            CompleteWave();
        }
    }

    private void Initialize()
    {
        if (!canSpawn) return; 
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
        InvokeRepeating(nameof(SpawnAsteroid), 0.5f, asteroidSpawnRate);
    }

     // thêm hàm public để Dialog gọi
    public void BeginGameWaves()
    {
        // Dialog can call this more than once; ensure we only start waves once.
        if (_gameWavesBegun)
            return;
        _gameWavesBegun = true;

        // Ensure we always start from wave 0 (displayed as WAVE-1).
        wave = 0;
        waveComplete = true;
        CancelInvoke(nameof(StartNextWave));
        Deinitialize();
        UpdateWaveCounter();

        canSpawn = true;
        StartNextWave();
    }

    private void Deinitialize()
    {
        CancelInvoke(nameof(SpawnEnemy));
        CancelInvoke(nameof(SpawnAsteroid));
    }
    
    private void SpawnEnemy()
    {
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject enemy = PickEnemy();
        
        GameObject spawnedEnemy = Instantiate(enemy, spawnPos, Quaternion.identity);
        
        // Apply speed multiplier based on current wave
        MoveRightLeft movement = spawnedEnemy.GetComponent<MoveRightLeft>();
        if (movement != null)
        {
            movement.moveSpeed *= (currentSpeedMultiplier * extraSpeedMultiplier);
        }
        
        // Randomly enable/disable SineMovement (50% chance)
        SineMovement sineMovement = spawnedEnemy.GetComponent<SineMovement>();
        if (sineMovement != null)
        {
            sineMovement.enabled = Random.value > 0.7f;
        }
        
        // Only decrement wave enemy count when not in invincibility mode
        if (InvincibilityManager.Instance == null || !InvincibilityManager.Instance.IsInvincible)
        {
            enemiesLeft--;
        }
    }
    
    private void SpawnAsteroid()
    {
        GameObject asteroidPrefab = PickAsteroid();
        
        // Skip spawning if null is returned
        if (asteroidPrefab == null)
            return;
        
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject spawnedAsteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
        
        // Apply speed multiplier based on current wave
        MoveRightLeft movement = spawnedAsteroid.GetComponent<MoveRightLeft>();
        if (movement != null)
        {
            movement.moveSpeed *= (currentSpeedMultiplier * extraSpeedMultiplier);
        }
    }
    
    private void SpawnStar()
    {
        if (!canSpawn) return;
        
        // Check spawn probability
        if (Random.value > starSpawnProbability)
            return;
        
        // Choose between Star, StarBig, and StarBigger
        GameObject starPrefab = PickStar();
        
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject spawnedStar = Instantiate(starPrefab, spawnPos, Quaternion.identity);
        
        // Apply speed multiplier based on current wave
        MoveRightLeft movement = spawnedStar.GetComponent<MoveRightLeft>();
        if (movement != null)
        {
            movement.moveSpeed *= (currentSpeedMultiplier * extraSpeedMultiplier);
        }
    }

    
    private Vector3 GetOneHitSpawnPos()
{
    Vector3 basePos = enemySpawner.transform.position;
    float rand = Random.value;
    float xOffset = 10f; // ngoài cạnh phải

    if (rand < 0.2f)
        return basePos + new Vector3(xOffset, 3f, 0);
    else if (rand < 0.4f)
        return basePos + new Vector3(xOffset, 1.5f, 0);
    else if (rand < 0.6f)
        return basePos + new Vector3(xOffset, 0f, 0);
    else if (rand < 0.8f)
        return basePos + new Vector3(xOffset, -1.5f, 0);
    else
        return basePos + new Vector3(xOffset, -3f, 0);
}

private void SpawnOneHitEnemyWithWarning(Vector3 spawnPos)
{
    // 1. Spawn rocket
    GameObject missile = Instantiate(oneHitEnemyPrefab, spawnPos, Quaternion.identity);

    // 2. Spawn warning icon ở rìa màn hình
    if (warningIconPrefab != null && Camera.main != null)
    {
        Vector3 camPos = Camera.main.transform.position;
        Vector3 warningPos = new Vector3(
            camPos.x + 8f,    // cạnh phải, chỉnh cho hợp game bạn
            spawnPos.y,
            0f
        );

        GameObject icon = Instantiate(warningIconPrefab, warningPos, Quaternion.identity);
        WarningIcon warning = icon.GetComponent<WarningIcon>();
        if (warning != null)
        {
            // icon tắt khi rocket x <= camPos.x + 7f (vừa vào màn)
            warning.AttachToMissile(missile.transform, camPos.x + 7f);
        }
    }
}

private IEnumerator OneHitSpawnLoop()
{
    while (true)
    {
        // nếu không được spawn (gameManager.canSpawn = false) thì chờ
        if (!canSpawn)
        {
            yield return null;
            continue;
        }

        // nếu đang invincible thì KHÔNG spawn loại này
        if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
        {
            yield return null;
            continue;
        }

        // chỉ spawn từ wave 2 trở lên
        if (wave >= 1 && oneHitEnemyPrefab != null)
        {
            Vector3 spawnPos = GetOneHitSpawnPos();
            SpawnOneHitEnemyWithWarning(spawnPos);
        }

        // chờ theo interval hiện tại
        yield return new WaitForSeconds(currentOneHitInterval);
    }
}

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 basePos = enemySpawner.transform.position;
        float rand = Random.value;

        if (rand < 0.2f)
            return basePos + new Vector3(0, 3f, 0); // Top lane (20%)
        else if (rand < 0.4f)
            return basePos + new Vector3(0, 1.5f, 0); // Top middle (20%)
        else if (rand < 0.6f)
            return basePos; // Middle (20%)
        else if (rand < 0.8f)
            return basePos + new Vector3(0, -1.5f, 0); // Bottom middle (20%)
        else
            return basePos + new Vector3(0, -3f, 0); // Bottom (20%)
    }


    
    private GameObject PickStar()
    {
        float rand = Random.value;
        
        // 5% chance for StarBigger, 15% for StarBig, 80% for Star
        if (rand < 0.05f)
            return starBigger;
        else if (rand < 0.2f)
            return starBig;
        else
            return star;
    }    

    private GameObject PickEnemy()
    {
        return Random.value > difficulty ? smallEnemy : bigEnemy;
    }
    
    private GameObject PickAsteroid()
    {
        float rand = Random.value;
        
        // 30% chance for AsteroidSmall, 20% for AsteroidNormal, 10% for Asteroid, 40% skip spawn
        if (rand < 0.3f)
            return asteroidSmall;
        else if (rand < 0.5f)
            return asteroidNormal;
        else if (rand < 0.6f)
            return asteroid;
        else
            return null; // 40% chance to skip spawning
    }

    private void CompleteWave()
    {
        Deinitialize();
        wave++;
        enemiesAmount += 3;
        
        // Update wave counter
        UpdateWaveCounter();
        
        // Increase score multiplier each wave
        if (ScoreManager.Instance != null)
        {
            float newMultiplier = 1.0f + (wave * multiplierIncreasePerWave);
            ScoreManager.Instance.SetMultiplier(newMultiplier);
        }
        
        // Increase difficulty each wave (more big enemies)
        if (difficulty < 1f)
        {
            difficulty += 0.02f;
            difficulty = Mathf.Min(difficulty, 1f); // Cap at 1.0
        }
        
        // Increase speed multiplier and spawn rate every 2 waves
        if (wave % 2 == 0)
        {
            currentSpeedMultiplier += speedMultiplierPer2Wave;
            
            if (spawnRate > 0.5f)
            {
                spawnRate -= 0.1f;
            }
        }
        
        Invoke(nameof(StartNextWave), 5f);
    }

    private void StartNextWave()
    {
        if (enemiesAmount <= 0)
        {
            Debug.LogWarning("[GameManager] enemiesAmount is 0 or less. Clamping wave enemy count to 1 to prevent immediate wave completion.");
        }
        enemiesLeft = Mathf.Max(1, enemiesAmount);
        waveComplete = false;
        
        // Reset speed multiplier on first wave
        if (wave == 0)
        {
            currentSpeedMultiplier = 1.0f;
        }

        // Reset per-wave invincibility collection
        if (InvincibilityManager.Instance != null)
        {
            InvincibilityManager.Instance.ResetWaveInvincibilityState();
        }
        Initialize();

        // Từ wave 3 trở đi (wave index 2) bắt đầu hoặc tiếp tục spawn one-hit
        if (wave >= 2 && !oneHitSpawning)
        {
            oneHitSpawning = true;
            StartCoroutine(OneHitSpawnLoop());
        }

        // Càng về sau spawn càng nhanh: giảm interval mỗi wave
        if (wave >= 2)
        {
            currentOneHitInterval = Mathf.Max(
                oneHitMinSpawnInterval,
                oneHitBaseSpawnInterval - oneHitSpawnIntervalDecrease * (wave - 2)
            );
        }
    }

    
    private void UpdateWaveCounter()
    {
        if (WaveCounter.Instance != null)
        {
            WaveCounter.Instance.UpdateWaveDisplay(wave);
        }
    }
}

// ===== Invincibility helpers (public API) =====
public partial class GameManager
{
    /// <summary>
    /// Updates spawn intervals by cancelling and restarting existing InvokeRepeating calls
    /// using the current values of spawnRate, asteroidSpawnRate, and starSpawnRate.
    /// </summary>
    public void RefreshSpawnIntervals()
    {
        // Enemy
        CancelInvoke(nameof(SpawnEnemy));
        if (canSpawn)
            InvokeRepeating(nameof(SpawnEnemy), 0.2f, spawnRate);

        // Asteroid
        CancelInvoke(nameof(SpawnAsteroid));
        if (canSpawn)
            InvokeRepeating(nameof(SpawnAsteroid), 0.2f, asteroidSpawnRate);

        // Stars run continuously regardless of canSpawn (method checks it)
        CancelInvoke(nameof(SpawnStar));
        InvokeRepeating(nameof(SpawnStar), 0.2f, starSpawnRate);
    }

    /// <summary>
    /// Set temporary boosts for invincibility mode: spawn rates and probabilities.
    /// Afterwards call RefreshSpawnIntervals().
    /// </summary>
    public void SetSpawnSettings(float enemyRate, float asteroidRate, float starRate, float starProb)
    {
        spawnRate = enemyRate;
        asteroidSpawnRate = asteroidRate;
        starSpawnRate = starRate;
        starSpawnProbability = Mathf.Clamp01(starProb);
    }

    /// <summary>
    /// Applies an extra movement speed multiplier used on new spawns.
    /// </summary>
    public void SetExtraSpeedMultiplier(float multiplier)
    {
        extraSpeedMultiplier = Mathf.Max(0.01f, multiplier);
    }
}
