using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource sfxLoop;

    public AudioClip background;
    public AudioClip gunshot;
    public AudioClip enemyDestroy;
    public AudioClip lowHealthWarning;
    public AudioClip invincibilityClip;

    [Header("Gameplay SFX")]
    public AudioClip ringCollect;
    public AudioClip playerDeath;
    public AudioClip respawnBeamSpawn;
    public AudioClip asteroidDestroy;
    public AudioClip ringLose;

    [Tooltip("Plays shortly after collecting the invincibility pickup (does not affect invincibility music sequence).")]
    public AudioClip invincibilityPickup;

    public AudioClip shieldPickup;
    public AudioClip magnetPickup;

    [Tooltip("Plays when the player gains a life. During this, all audio (including invincibility clip) is faded out and back in.")]
    public AudioClip lifeUp;

    // Remember baseline music volume to restore precisely after sequences
    private float _baselineMusicVolume = 1f;

    private AudioSource _uiSfxSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
        sfxLoop.loop = true;
        _baselineMusicVolume = musicSource.volume;

        // Dedicated one-shot source for UI jingles so we can fade down the main SFX source
        // without silencing the jingle itself.
        if (_uiSfxSource == null)
        {
            _uiSfxSource = gameObject.AddComponent<AudioSource>();
            _uiSfxSource.playOnAwake = false;
            _uiSfxSource.loop = false;
            _uiSfxSource.volume = 1f;
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySFXDelayed(AudioClip clip, float delaySeconds)
    {
        if (clip == null)
            return;

        StartCoroutine(PlaySfxDelayedRoutine(clip, delaySeconds));
    }

    private System.Collections.IEnumerator PlaySfxDelayedRoutine(AudioClip clip, float delaySeconds)
    {
        if (delaySeconds > 0f)
            yield return new WaitForSeconds(delaySeconds);
        PlaySFX(clip);
    }

    public void PlayLifeUpSequence(float fadeDuration = 0.25f)
    {
        StopCoroutineSafe(_lifeUpRoutine);
        _lifeUpRoutine = StartCoroutine(LifeUpRoutine(fadeDuration));
    }

    private Coroutine _lifeUpRoutine;

    private System.Collections.IEnumerator LifeUpRoutine(float fadeDuration)
    {
        if (lifeUp == null)
            yield break;

        // Capture current volumes so we can restore exactly.
        float startMusic = musicSource != null ? musicSource.volume : 1f;
        float startSfx = sfxSource != null ? sfxSource.volume : 1f;
        float startLoop = sfxLoop != null ? sfxLoop.volume : 1f;

        bool invincibilitySequenceActive = (_invRoutine != null);

        // Fade audio down AND start the life-up sound immediately.
        // Requirement: the life-up sound must play while the bg music is fading.
        StartCoroutine(FadeSourceVolume(musicSource, 0f, fadeDuration));
        StartCoroutine(FadeSourceVolume(sfxSource, 0f, fadeDuration));
        StartCoroutine(FadeSourceVolume(sfxLoop, 0f, fadeDuration));

        if (_uiSfxSource == null)
        {
            _uiSfxSource = gameObject.AddComponent<AudioSource>();
            _uiSfxSource.playOnAwake = false;
            _uiSfxSource.loop = false;
            _uiSfxSource.volume = 1f;
        }

        _uiSfxSource.PlayOneShot(lifeUp);

        // Wait until both fade-down completes and the jingle completes.
        float waitSeconds = Mathf.Max(fadeDuration, lifeUp.length);
        if (waitSeconds > 0f)
            yield return new WaitForSeconds(waitSeconds);

        // Ensure we're fully muted before fading back.
        if (musicSource != null) musicSource.volume = 0f;
        if (sfxSource != null) sfxSource.volume = 0f;
        if (sfxLoop != null) sfxLoop.volume = 0f;

        // If invincibility sequence is active, it owns restoring music volume.
        // Restoring here can interfere and (previously) could prevent the invincibility fade-in from happening.
        if (!invincibilitySequenceActive)
        {
            StartCoroutine(FadeSourceVolume(musicSource, startMusic, fadeDuration));
        }
        StartCoroutine(FadeSourceVolume(sfxSource, startSfx, fadeDuration));
        StartCoroutine(FadeSourceVolume(sfxLoop, startLoop, fadeDuration));

        if (fadeDuration > 0f)
            yield return new WaitForSeconds(fadeDuration);

        _lifeUpRoutine = null;
    }

    public void PlaySFXLoop(AudioClip clip)
    {
        sfxLoop.clip = clip;
        sfxLoop.Play();
    }

    public void PlayInvincibilitySequence(float fadeDuration)
    {
        // Capture baseline before starting sequence
        _baselineMusicVolume = musicSource.volume;
        // Only stop our own music coroutines to avoid affecting external routines
        StopCoroutineSafe(_invRoutine);
        _invRoutine = StartCoroutine(InvincibilityMusicRoutine(fadeDuration));
    }

    private Coroutine _invRoutine;

    private System.Collections.IEnumerator InvincibilityMusicRoutine(float fadeDuration)
    {
        // Fade down to 0
        yield return FadeMusicVolume(0f, fadeDuration);
        if (invincibilityClip != null)
        {
            sfxSource.PlayOneShot(invincibilityClip);
            // Wait clip length
            yield return new WaitForSeconds(invincibilityClip.length);
        }
        // Restore exactly to baseline
        yield return FadeMusicVolume(_baselineMusicVolume, fadeDuration);
        _invRoutine = null;
    }

    private System.Collections.IEnumerator FadeMusicVolume(float target, float duration)
    {
        float start = musicSource.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = duration > 0f ? Mathf.Clamp01(t / duration) : 1f;
            musicSource.volume = Mathf.Lerp(start, target, k);
            yield return null;
        }
        musicSource.volume = target;
    }

    private System.Collections.IEnumerator FadeSourceVolume(AudioSource source, float target, float duration)
    {
        if (source == null)
            yield break;

        float start = source.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = duration > 0f ? Mathf.Clamp01(t / duration) : 1f;
            source.volume = Mathf.Lerp(start, target, k);
            yield return null;
        }
        source.volume = target;
    }

    private void StopCoroutineSafe(Coroutine c)
    {
        if (c != null)
        {
            StopCoroutine(c);
        }
    }
}
