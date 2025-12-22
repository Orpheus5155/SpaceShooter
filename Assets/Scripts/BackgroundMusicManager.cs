using UnityEngine;
using System.Collections;

public class BackgroundMusicManager : MonoBehaviour
{
    private static BackgroundMusicManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton pattern - chỉ có 1 instance duy nhất
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Giữ qua các scene
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject); // Xóa duplicate
        }
    }

    public void PlayMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void PauseMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.UnPause();
        }
    }

    public void FadeOut(float duration = 1f)
    {
        if (audioSource != null)
        {
            StartCoroutine(FadeOutCoroutine(duration));
        }
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        
        audioSource.Stop();
        audioSource.volume = startVolume; // Reset volume cho lần sau
    }

    // Static method để dễ dàng gọi từ bất kỳ đâu
    public static void Stop()
    {
        if (instance != null)
        {
            instance.StopMusic();
        }
    }

    public static void Play()
    {
        if (instance != null)
        {
            instance.PlayMusic();
        }
    }

    public static void FadeOutMusic(float duration = 1f)
    {
        if (instance != null)
        {
            instance.FadeOut(duration);
        }
    }
}
