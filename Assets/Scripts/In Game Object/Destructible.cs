using UnityEngine;

public class Destructible : MonoBehaviour
{
    AudioManager audioManager;

    public GameObject bulletImpact;

    [SerializeField] private int scoreValue = 100;
    [SerializeField] private int maxHealth = 1;
    
    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }
    
    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    
    private void OnTriggerEnter2D(Collider2D collision) 
    {
        // Handle bullet collision
        Bullet bullet = collision.GetComponent<Bullet>();
        if (bullet != null)
        {
            if (!bullet.isEnemy) {
                // Destroy the bullet
                Destroy(bullet.gameObject);

                // Take damage
                TakeDamage(1);
                Instantiate(bulletImpact, transform.position, Quaternion.identity);
            }
        }
    }
    
    private void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Destroy if health reaches zero
        if (currentHealth <= 0)
        {
            TrySpawnAsteroidBreakVFX();
            PlayDestroySfx();
            AwardScore();
            Destroy(gameObject);
        }
    }

    private void PlayDestroySfx()
    {
        if (audioManager == null)
            return;

        string objName = gameObject.name;
        bool isAsteroid = !string.IsNullOrEmpty(objName) && objName.ToLower().Contains("asteroid");
        if (isAsteroid)
        {
            var clip = audioManager.asteroidDestroy != null ? audioManager.asteroidDestroy : audioManager.enemyDestroy;
            if (clip != null) audioManager.PlaySFX(clip);
            return;
        }

        if (audioManager.enemyDestroy != null)
            audioManager.PlaySFX(audioManager.enemyDestroy);
    }

    private void TrySpawnAsteroidBreakVFX()
    {
        // Only asteroids should spawn break pieces.
        string objName = gameObject.name;
        if (string.IsNullOrEmpty(objName))
            return;

        string lower = objName.ToLower();
        if (!lower.Contains("asteroid"))
            return;

        // Ensure manager exists.
        if (AsteroidBreakVFXManager.Instance == null)
        {
            var existing = Object.FindFirstObjectByType<AsteroidBreakVFXManager>();
            if (existing == null)
            {
                var vfx = new GameObject("AsteroidBreakVFX");
                vfx.AddComponent<AsteroidBreakVFXManager>();
            }
        }

        if (AsteroidBreakVFXManager.Instance == null)
            return;

        int pieces = GetAsteroidBreakPieceCount(objName);
        AsteroidBreakVFXManager.Instance.SpawnBreakPieces(transform.position, pieces);
    }

    private static int GetAsteroidBreakPieceCount(string objName)
    {
        if (string.IsNullOrEmpty(objName))
            return 6;

        string lower = objName.ToLower();
        if (lower.Contains("asteroidsmall"))
            return 2;
        if (lower.Contains("asteroidnormal"))
            return 4;

        return 6;
    }
    
    private void AwardScore()
    {
        if (ScoreManager.Instance != null && scoreValue > 0)
        {
            ScoreManager.Instance.AddScore(scoreValue, transform.position);
        }
    }
}
