using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Orchestrates the invincibility mode: fades Speed Trail in/out,
/// grants invulnerability, boosts spawns and speeds, then restores.
/// Background fade is intentionally omitted.
/// </summary>
public class InvincibilityManager : MonoBehaviour
{
    public static InvincibilityManager Instance { get; private set; }

    [Header("Scene References")]
    [Tooltip("Speed Trail object (e.g., particle trails) that fades in/out.")]
    public GameObject speedTrailObject;

    [Tooltip("GameManager reference to adjust spawn rates and speed.")]
    public GameManager gameManager;

    [Header("Settings")]
    public float invincibilityDuration = 25f;
    public float fadeDuration = 1.0f;

    [Header("Animation")]
    [Tooltip("Animator that contains InvincibleWindUp/Invincible/Idle states. If not assigned, tries to find one under the Player tag.")]
    [SerializeField] private Animator playerAnimator;

    [Tooltip("Animator layer index to play states on.")]
    [SerializeField] private int animatorLayer = 0;

    [Tooltip("State name entered immediately when invincibility starts.")]
    [SerializeField] private string windupStateName = "InvincibleWindUp";

    [Tooltip("State name entered after windup, held until invincibility ends.")]
    [SerializeField] private string invincibleStateName = "Invincible";

    [Tooltip("State name to return to when invincibility ends.")]
    [SerializeField] private string idleStateName = "Idle";

    [Tooltip("If the windup state length can't be read, wait this long before switching to Invincible.")]
    [SerializeField] private float windupFallbackSeconds = 0.5f;

    public bool IsInvincible { get; private set; }
    public bool CollectedThisWave { get; private set; }

    private float _origEnemyRate, _origAsteroidRate, _origStarRate, _origStarProb;
    private float _origExtraSpeedMult;
    private List<Renderer> _trailRenderers = new List<Renderer>();
    private List<UnityEngine.UI.Image> _trailImages = new List<UnityEngine.UI.Image>();
    private Coroutine _modeRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        CacheRenderers();
        CacheAnimator();
        // Start with speed trail invisible
        SetAlphaOnRenderers(_trailRenderers, 0f);
        SetAlphaOnImages(_trailImages, 0f);
    }

    private void CacheAnimator()
    {
        if (playerAnimator != null)
            return;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            return;

        playerAnimator = player.GetComponentInChildren<Animator>(true);
    }

    private void CacheRenderers()
    {
        _trailRenderers.Clear();
        _trailImages.Clear();

        if (speedTrailObject != null)
        {
            var rlist = speedTrailObject.GetComponentsInChildren<Renderer>(true);
            _trailRenderers.AddRange(rlist);
            var ilist = speedTrailObject.GetComponentsInChildren<UnityEngine.UI.Image>(true);
            _trailImages.AddRange(ilist);
        }
        // Debug: warn if nothing to fade on trail
        if ((speedTrailObject == null) || (_trailRenderers.Count == 0 && _trailImages.Count == 0))
        {
            Debug.LogWarning("[InvincibilityManager] No Renderers or UI Images found under Speed Trail object. Assign the correct trail parent.");
        }
    }

    public void ActivateInvincibility(float? durationOverride = null)
    {
        // If already invincible or already collected this wave, ignore
        if (IsInvincible || CollectedThisWave)
            return;
        // Mark collected for current wave (blocks further spawns until reset)
        CollectedThisWave = true;
        float dur = durationOverride.HasValue ? durationOverride.Value : invincibilityDuration;
        if (_modeRoutine != null) StopCoroutine(_modeRoutine);
        _modeRoutine = StartCoroutine(InvincibilityRoutine(dur));
    }

    private IEnumerator InvincibilityRoutine(float duration)
    {
        // Save originals
        if (gameManager != null)
        {
            _origEnemyRate = gameManager.spawnRate;
            _origAsteroidRate = gameManager.asteroidSpawnRate;
            _origStarRate = gameManager.starSpawnRate;
            _origStarProb = gameManager.starSpawnProbability;
            _origExtraSpeedMult = gameManager.extraSpeedMultiplier;
        }

        // Enter mode
        IsInvincible = true;

        CacheAnimator();

        // Animation: Any State -> InvincibleWindUp -> Invincible
        float windupSeconds = 0f;
        bool switchedToInvincible = false;
        if (TryPlayState(playerAnimator, windupStateName))
        {
            // Wait one frame so Animator can evaluate the state before reading its length.
            yield return null;
            windupSeconds = GetCurrentStateLengthSeconds(playerAnimator, windupStateName, windupFallbackSeconds);
        }
        else
        {
            // If windup state doesn't exist, go straight to Invincible.
            switchedToInvincible = TryPlayState(playerAnimator, invincibleStateName);
            windupSeconds = 0f;
        }

        // Audio: fade BGM down, play invincibility clip, then fade up at end (handled via AudioManager routine)
        var audioGO = GameObject.FindGameObjectWithTag("Audio");
        var audioMgr = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
        if (audioMgr != null)
        {
            audioMgr.PlayInvincibilitySequence(fadeDuration * 0.5f);
        }
        if (gameManager != null)
        {
            gameManager.SetSpawnSettings(enemyRate: 0.2f, asteroidRate: 0.2f, starRate: 0.2f, starProb: 1f);
            gameManager.SetExtraSpeedMultiplier(3f);
            gameManager.RefreshSpawnIntervals();
        }

        // Ensure trail object is active for fade-in
        if (speedTrailObject != null) speedTrailObject.SetActive(true);
        yield return StartCoroutine(FadeTrail(0f, 1f));

        // Wait during invincibility, but begin hard-stop 0.5s before end
        float t = 0f;
        bool preStopEngaged = false;
        while (t < duration)
        {
            t += Time.deltaTime;

            if (!switchedToInvincible && t >= windupSeconds)
            {
                switchedToInvincible = true;
                TryPlayState(playerAnimator, invincibleStateName);
            }

            // Begin hard stop window shortly before invincibility ends
            if (!preStopEngaged && (duration - t) <= 0.5f)
            {
                preStopEngaged = true;
                if (gameManager != null)
                {
                    gameManager.canSpawn = false;
                    gameManager.CancelInvoke("SpawnEnemy");
                    gameManager.CancelInvoke("SpawnAsteroid");
                    gameManager.CancelInvoke("SpawnStar");
                }
            }
            yield return null;
        }

        // Exit: fade out trail
        yield return StartCoroutine(FadeTrail(1f, 0f));
        if (speedTrailObject != null) speedTrailObject.SetActive(false);

        // Restore spawns and speed
        // Continue hard stop for a short delay after invincibility ends
        if (gameManager != null)
        {
            gameManager.canSpawn = false;
            // Cancel current repeating invokes to ensure a hard stop window
            gameManager.CancelInvoke("SpawnEnemy");
            gameManager.CancelInvoke("SpawnAsteroid");
            gameManager.CancelInvoke("SpawnStar");
        }
        yield return new WaitForSeconds(0.75f);
        if (gameManager != null)
        {
            gameManager.SetSpawnSettings(_origEnemyRate, _origAsteroidRate, _origStarRate, _origStarProb);
            gameManager.SetExtraSpeedMultiplier(_origExtraSpeedMult);
            gameManager.canSpawn = true;
            gameManager.RefreshSpawnIntervals();
        }

        // Animation: return to Idle
        TryPlayState(playerAnimator, idleStateName);

        IsInvincible = false;
        _modeRoutine = null;
    }

    private bool TryPlayState(Animator animator, string stateName)
    {
        if (animator == null) return false;
        if (string.IsNullOrWhiteSpace(stateName)) return false;
        if (animatorLayer < 0) return false;

        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(animatorLayer, hash))
            return false;

        animator.Play(hash, animatorLayer, 0f);
        return true;
    }

    private float GetCurrentStateLengthSeconds(Animator animator, string expectedStateName, float fallbackSeconds)
    {
        if (animator == null) return Mathf.Max(0f, fallbackSeconds);
        if (string.IsNullOrWhiteSpace(expectedStateName)) return 0f;

        var info = animator.GetCurrentAnimatorStateInfo(animatorLayer);
        if (!info.IsName(expectedStateName))
            return Mathf.Max(0f, fallbackSeconds);

        // Length is in seconds at speed=1; if something odd happens, fall back.
        if (info.length <= 0f)
            return Mathf.Max(0f, fallbackSeconds);

        return info.length;
    }

    // Called by GameManager at start of each wave
    public void ResetWaveInvincibilityState()
    {
        CollectedThisWave = false;
    }

    private IEnumerator FadeTrail(float from, float to)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float k = Mathf.Clamp01(elapsed / fadeDuration);
            float a = Mathf.Lerp(from, to, k);
            SetAlphaOnRenderers(_trailRenderers, a);
            SetAlphaOnImages(_trailImages, a);
            yield return null;
        }
    }

    private void SetAlphaOnRenderers(List<Renderer> renderers, float a)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            var r = renderers[i];
            if (r is SpriteRenderer spriteR)
            {
                Color c = spriteR.color; c.a = a; spriteR.color = c;
            }
            else
            {
                var mat = r.material;
                if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color; c.a = a; mat.color = c;
                }
            }
        }
    }

    private void SetAlphaOnImages(List<UnityEngine.UI.Image> images, float a)
    {
        for (int i = 0; i < images.Count; i++)
        {
            var img = images[i];
            Color c = img.color; c.a = a; img.color = c;
        }
    }
}
