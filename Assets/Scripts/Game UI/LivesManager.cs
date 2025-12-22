using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance { get; private set; }

    [Header("Lives")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int ringsPerLife = 300;

    [Header("Death / Respawn")]
    [Tooltip("Optional prefab to spawn after death (beam of light). Spawned 1s after death, destroyed after 2s.")]
    [SerializeField] private GameObject respawnBeamPrefab;

    [Tooltip("Optional Ship prefab to respawn. If not assigned, the current Ship object is reused.")]
    [SerializeField] private GameObject shipPrefab;

    [Tooltip("If set, respawn at this transform position. If not set, uses the player's initial position.")]
    [SerializeField] private Transform respawnPoint;

    [Header("Fixed Respawn")]
    [Tooltip("Player respawns at this exact world position.")]
    [SerializeField] private Vector3 fixedRespawnPosition = new Vector3(3f, 5f, 0f);

    [Header("Death Movement")]
    [Tooltip("On death, the player rises for this long before falling offscreen.")]
    [SerializeField] private float deathRiseSeconds = 0.2f;
    [SerializeField] private float deathRiseSpeed = 6f;
    [Tooltip("Downward speed while falling offscreen on death.")]
    [SerializeField] private float deathFallSpeed = 14f;
    [Tooltip("Y position considered offscreen for despawn.")]
    [SerializeField] private float deathDespawnY = -2f;

    [Header("Player Animation")]
    [SerializeField] private int animatorLayer = 0;
    [SerializeField] private string deathStateName = "Metal_Death";
    [SerializeField] private string respawnIdleStateName = "Metal_Idle1";

    public event Action<int> LivesChanged;
    public event Action<int> RingsChanged;

    public int Lives { get; private set; }
    public int Rings { get; private set; }

    public bool IsDeathSequenceActive => _deathRoutine != null;

    private Coroutine _deathRoutine;
    private Vector3 _cachedRespawnPos;
    private AudioManager _audioManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Lives = Mathf.Max(0, startingLives);
        Rings = 0;

        var audioGO = GameObject.FindGameObjectWithTag("Audio");
        _audioManager = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
    }

    public void RegisterPlayer(Ship ship)
    {
        if (ship == null)
            return;

        // Always respawn at the fixed position (x=3, y=5).
        _cachedRespawnPos = fixedRespawnPosition;
    }

    public void AddRings(int count)
    {
        if (count <= 0)
            return;

        int oldRings = Rings;
        int oldMilestones = ringsPerLife > 0 ? (oldRings / ringsPerLife) : 0;

        Rings += count;
        RingsChanged?.Invoke(Rings);

        int newMilestones = ringsPerLife > 0 ? (Rings / ringsPerLife) : 0;
        int gainedLives = Mathf.Max(0, newMilestones - oldMilestones);
        if (gainedLives > 0)
        {
            Lives += gainedLives;
            LivesChanged?.Invoke(Lives);

            if (_audioManager != null)
            {
                _audioManager.PlayLifeUpSequence(0.25f);
            }
        }
    }

    /// <summary>
    /// If the player has any rings, consume them to prevent death.
    /// Also triggers a ring burst (if configured) and updates UI counters.
    /// Returns true when rings were consumed.
    /// </summary>
    public bool TryConsumeRingsOnHit(Transform playerTransform)
    {
        if (Rings <= 0)
            return false;

        if (_audioManager != null && _audioManager.ringLose != null)
        {
            _audioManager.PlaySFX(_audioManager.ringLose);
        }

        // Burst stars/rings into the world if the burst system is available.
        if (StarBurstManager.Instance != null && playerTransform != null)
        {
            StarBurstManager.Instance.BurstFromPlayer(playerTransform);
        }
        else
        {
            // Fall back to resetting the UI counter if we cannot burst.
            if (StarCounter.Instance != null)
            {
                StarCounter.Instance.ResetStars();
            }
        }

        Rings = 0;
        RingsChanged?.Invoke(Rings);
        return true;
    }

    /// <summary>
    /// Called when the player takes fatal damage (excluding invincibility/shield).
    /// Plays death animation, decrements a life (unless already 0), respawns or loads GameOver.
    /// </summary>
    public void HandlePlayerFatalDamage(Ship ship)
    {
        if (ship == null)
            return;

        if (_deathRoutine != null)
            return;

        // Cache a respawn position the first time we see the player.
        if (_cachedRespawnPos == default)
        {
            RegisterPlayer(ship);
        }

        bool shouldGameOver = (Lives <= 0);
        if (!shouldGameOver)
        {
            Lives = Mathf.Max(0, Lives - 1);
            LivesChanged?.Invoke(Lives);
        }

        _deathRoutine = StartCoroutine(DeathRoutine(ship, shouldGameOver));
    }

    private IEnumerator DeathRoutine(Ship ship, bool shouldGameOver)
    {
        if (_audioManager != null && _audioManager.playerDeath != null)
        {
            _audioManager.PlaySFX(_audioManager.playerDeath);
        }

        // Disable player control + collisions immediately.
        ship.canControl = false;
        var colliders = ship.GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
                colliders[i].enabled = false;
        }

        // Play death animation.
        var animator = ship.GetComponentInChildren<Animator>(true);
        if (!TryPlayState(animator, deathStateName))
        {
            Debug.LogWarning($"[LivesManager] Could not play death state '{deathStateName}'. Check Animator state name/path and layer index.");
        }

        // Death movement: rise briefly, then fall offscreen and despawn.
        // Keep total pre-beam time at ~1s for existing respawn timing.
        float preBeamTargetSeconds = 1f;
        float moveStartTime = Time.time;
        yield return StartCoroutine(DeathMoveAndDespawn(ship));
        float movedSeconds = Time.time - moveStartTime;
        float remaining = Mathf.Max(0f, preBeamTargetSeconds - movedSeconds);
        if (remaining > 0f)
            yield return new WaitForSeconds(remaining);

        if (shouldGameOver)
        {
            LoadGameOver();
            yield break;
        }

        // Spawn beam for 2 seconds.
        GameObject beam = null;
        if (respawnBeamPrefab != null)
        {
            beam = Instantiate(respawnBeamPrefab);
            Destroy(beam, 2f);

            if (_audioManager != null && _audioManager.respawnBeamSpawn != null)
            {
                _audioManager.PlaySFX(_audioManager.respawnBeamSpawn);
            }
        }

        // After beam has been visible for 1 second, respawn player.
        yield return new WaitForSeconds(1f);

        // Respawn: reuse existing ship when possible.
        if (ship == null)
        {
            if (shipPrefab != null)
            {
                var go = Instantiate(shipPrefab, _cachedRespawnPos, Quaternion.identity);
                ship = go.GetComponent<Ship>();
            }
        }

        if (ship != null)
        {
            // If we despawned by deactivating the player object, reactivate it.
            if (!ship.gameObject.activeSelf)
                ship.gameObject.SetActive(true);

            ship.transform.position = _cachedRespawnPos;

            // Re-enable colliders.
            colliders = ship.GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null)
                    colliders[i].enabled = true;
            }

            ship.canControl = true;

            animator = ship.GetComponentInChildren<Animator>(true);
            TryPlayState(animator, respawnIdleStateName);
        }

        _deathRoutine = null;
    }

    private IEnumerator DeathMoveAndDespawn(Ship ship)
    {
        if (ship == null)
            yield break;

        // Rise for a short burst.
        float t = 0f;
        float riseSeconds = Mathf.Max(0f, deathRiseSeconds);
        while (t < riseSeconds)
        {
            t += Time.deltaTime;
            ship.transform.position += Vector3.up * (deathRiseSpeed * Time.deltaTime);
            yield return null;
        }

        // Fall until offscreen (or safety timeout).
        float timeout = 2.5f;
        float fallT = 0f;
        while (ship != null && ship.transform.position.y > deathDespawnY && fallT < timeout)
        {
            fallT += Time.deltaTime;
            ship.transform.position += Vector3.down * (deathFallSpeed * Time.deltaTime);
            yield return null;
        }

        if (ship == null)
            yield break;

        // Despawn visuals by deactivating the root object.
        ship.gameObject.SetActive(false);
    }

    private void LoadGameOver()
    {
        // Prefer SceneController fade if present in the active scene.
        var sc = FindFirstObjectByType<SceneController>();
        if (sc != null)
        {
            sc.LoadScene("GameOver");
        }
        else
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    private bool TryPlayState(Animator animator, string stateName)
    {
        if (animator == null) return false;
        if (string.IsNullOrWhiteSpace(stateName)) return false;
        if (animatorLayer < 0) return false;

        // Ensure Animator is enabled (in case it was disabled elsewhere).
        if (!animator.enabled)
            animator.enabled = true;

        // Some controllers require full path (e.g., "Base Layer.State").
        // We try the raw name first, then common fully-qualified variants.
        animator.Play(stateName, animatorLayer, 0f);
        animator.Play($"Base Layer.{stateName}", animatorLayer, 0f);

        // We can't reliably validate synchronously without an animator update,
        // but returning true signals we issued the play requests.
        return true;
    }
}
