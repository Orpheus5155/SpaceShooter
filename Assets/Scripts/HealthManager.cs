using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HealthManager : MonoBehaviour
{

    [SerializeField] private SceneController _sceneController;

    [SerializeField] private int maxHealth = 15;
    private int currentHealth;

    [SerializeField] private Transform healthBarContainer;

    AudioManager audioManager;

    private Transform[] healthPoints;
    private bool lowHealthWarningShown = false;
    private bool _postHitInvulnerable = false;
    private Coroutine _postHitRoutine;
    [Header("Post-Hit Invulnerability")]
    [Tooltip("Duration of temporary invulnerability after taking damage (seconds)")]
    public float postHitInvulnDuration = 0.5f;
    [Tooltip("Flicker frequency during post-hit invulnerability (toggles per second)")]
    public float postHitFlickerFrequency = 20f;
    
    private static HealthManager instance;
    private SpaceShooter.PlayerShield playerShield;
    
    public static HealthManager Instance
    {
        get { return instance; }
    }

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        // Singleton pattern
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Try to locate PlayerShield on this GameObject first, then by Player tag.
        playerShield = GetComponent<SpaceShooter.PlayerShield>();
        if (playerShield == null)
        {
            var playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null)
            {
                playerShield = playerGO.GetComponent<SpaceShooter.PlayerShield>();
            }
        }
    }
    
    private void Start()
    {
        currentHealth = maxHealth;
        GatherHealthPoints();
    }
    
    private void GatherHealthPoints()
    {
        int childCount = healthBarContainer.childCount;
        
        if (childCount == 0)
        {
            return;
        }
        
        // Store references to all child health points
        healthPoints = new Transform[childCount];
        
        for (int i = 0; i < childCount; i++)
        {
            healthPoints[i] = healthBarContainer.GetChild(i);
        }
        
        // Update maxHealth to match actual number of health points
        maxHealth = childCount;
        currentHealth = maxHealth;
    }
    
    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        // Temporary post-hit invulnerability
        if (_postHitInvulnerable)
            return;

        // Global invincibility overrides damage
        if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            return;

        // If shield is active, consume this hit and skip health reduction.
        if (playerShield != null && playerShield.TryConsumeShield())
            return;
        
        // Destroy health points from right to left (last to first)
        for (int i = 0; i < damage; i++)
        {
            if (currentHealth > 0)
            {
                int indexToDestroy = currentHealth - 1; // Get the rightmost active health point
                
                if (indexToDestroy >= 0 && indexToDestroy < healthPoints.Length && healthPoints[indexToDestroy] != null)
                {
                    Destroy(healthPoints[indexToDestroy].gameObject);
                    healthPoints[indexToDestroy] = null;
                }
                
                currentHealth--;
            }
        }
        
        currentHealth = Mathf.Max(currentHealth, 0); // Clamp to 0
        
        // Show LOW HEALTH warning when health reaches 5 or below (only once, permanent and blinking)
        if (currentHealth <= 5 && currentHealth > 0 && !lowHealthWarningShown)
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.ShowLowHealthWarning();
                lowHealthWarningShown = true;
                if (audioManager != null)
                {
                    audioManager.PlaySFXLoop(audioManager.lowHealthWarning);
                }
            }
        }
        
        // Trigger post-hit invulnerability + flicker if not globally invincible
        if (!_postHitInvulnerable && (InvincibilityManager.Instance == null || !InvincibilityManager.Instance.IsInvincible))
        {
            StartPostHitInvulnerability();
        }

        // Check for death
        if (currentHealth <= 0)
        {
            OnPlayerDeath();
        }
    }

    private void StartPostHitInvulnerability()
    {
        if (_postHitRoutine != null)
        {
            StopCoroutine(_postHitRoutine);
        }
        _postHitRoutine = StartCoroutine(PostHitInvulnerabilityRoutine());
    }

    private System.Collections.IEnumerator PostHitInvulnerabilityRoutine()
    {
        _postHitInvulnerable = true;
        float t = 0f;
        // Gather player sprite renderers
        var playerGO = GameObject.FindGameObjectWithTag("Player");
        SpriteRenderer[] spriteRenderers;
        if (playerGO != null)
        {
            var all = playerGO.GetComponentsInChildren<SpriteRenderer>(true);
            var filtered = new System.Collections.Generic.List<SpriteRenderer>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                var sr = all[i];
                // Exclude shield visual sprites from flicker
                bool isShieldVisual = (sr.gameObject.name != null && sr.gameObject.name.Contains("ShieldVisual"));
                if (!isShieldVisual)
                {
                    filtered.Add(sr);
                }
            }
            spriteRenderers = filtered.ToArray();
        }
        else
        {
            spriteRenderers = new SpriteRenderer[0];
        }

        while (t < postHitInvulnDuration)
        {
            t += Time.deltaTime;
            bool on = Mathf.FloorToInt(t * postHitFlickerFrequency) % 2 == 0;
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] != null)
                {
                    spriteRenderers[i].enabled = on;
                }
            }
            yield return null;
        }

        // Ensure renderers visible and clear state
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].enabled = true;
            }
        }
        _postHitInvulnerable = false;
        _postHitRoutine = null;
    }

    public bool IsPostHitInvulnerable()
    {
        return _postHitInvulnerable;
    }
    
    private void OnPlayerDeath()
    {
        // Show status text
        if (ScoreManager.Instance != null)
        {
            // Save the final score for the Game Over scene
            int finalScore = ScoreManager.Instance.GetScore();
            PlayerPrefs.SetInt("FinalScore", finalScore);
            PlayerPrefs.Save();
        }
        
        // Disable player controls or trigger game over
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Optionally destroy player or disable controls
            // Destroy(player);
            player.SetActive(false);
            _sceneController.LoadScene("GameOver");
        }
    }
    
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public int GetMaxHealth()
    {
        return maxHealth;
    }
}
