using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;  

public class IntroManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI introText;
    [SerializeField] private TextMeshProUGUI skipText; 

    // Các đoạn text
    private string[] introTexts = new string[]
    {
        "In the vast expanse of space, a danger emerges",
        "Dr. Eggman has stolen the Chaos Emeralds",
        "The most powerful artifacts in the universe",
        "But there is one force that stands against him",
        "Metal Sonic",
        "Now, His mission is pursues Eggman through endless asteroid fields",
    };

    [SerializeField] private float delayBetweenTexts = 3f;   // thời gian mỗi câu
    [SerializeField] private float fadeInDuration = 1f;      // thời gian fade
    [SerializeField] private int nextSceneName = 1;

    private int currentTextIndex = 0;
    private Keyboard keyboard;
    private Coroutine introCoroutine;

    void Start()
    {
       keyboard = Keyboard.current;

        introText.alpha = 0f;

        if (skipText != null)
            StartCoroutine(BlinkSkipText());

        // Bắt đầu nhạc nền
        BackgroundMusicManager.Play();

        introCoroutine = StartCoroutine(ShowIntro());
    }

    void Update()
    {
        // Bấm bất kỳ phím nào để skip
        if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
        {
            SkipIntro();
        }
    }

    void SkipIntro()
    {
        if (introCoroutine != null)
        {
            StopCoroutine(introCoroutine);
        }
        SceneManager.LoadSceneAsync("MenuScene");
    }

    IEnumerator BlinkSkipText()
    {
        // chữ nháy nháy bằng cách đổi alpha
        while (true)
        {
            // hiện
            skipText.alpha = 1f;
            yield return new WaitForSeconds(0.6f);

            // ẩn
            skipText.alpha = 0f;
            yield return new WaitForSeconds(0.6f);
        }
    }

    IEnumerator ShowIntro()
    {
        while (currentTextIndex < introTexts.Length)
        {
            introText.text = introTexts[currentTextIndex];

            // fade in
            yield return StartCoroutine(FadeTextIn());

            // chờ giữ nguyên
            yield return new WaitForSeconds(delayBetweenTexts - fadeInDuration);

            // fade out
            yield return StartCoroutine(FadeTextOut());

            currentTextIndex++;
        }

        // xong intro → sang MenuScene
        SceneManager.LoadSceneAsync("MenuScene");
    }

    IEnumerator FadeTextIn()
    {
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            introText.alpha = Mathf.Clamp01(t / fadeInDuration);
            yield return null;
        }
        introText.alpha = 1f;
    }

    IEnumerator FadeTextOut()
    {
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            introText.alpha = Mathf.Clamp01(1f - t / fadeInDuration);
            yield return null;
        }
        introText.alpha = 0f;
    }
}
