using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuAnimationController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image blackScreen;
    [SerializeField] private Image blueBackground;
    [SerializeField] private Image character;
    [SerializeField] private Image metalSonicText1;
    [SerializeField] private Image metalSonicText2;
    [SerializeField] private Image rebootedText;
    [SerializeField] private GameObject menuButtons;
    
    [Header("Background")]
    [SerializeField] private MenuStarSpawner starSpawner;
    
    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 2f;
    [SerializeField] private float whiteFlashDuration = 0.3f;
    [SerializeField] private float delayBeforeButtons = 0.5f;

    private void Start()
    {
        // Bật lại nhạc nền nếu chưa chơi (khi quay lại từ Game Over)
        BackgroundMusicManager.Play();
        
        StartCoroutine(PlayMenuSequence());
    }

    private IEnumerator PlayMenuSequence()
    {
        // 1. Màn hình đen, tất cả ẩn
        SetAlpha(blackScreen, 1f);
        SetAlpha(blueBackground, 0f); // Ẩn blue background ban đầu
        SetAlpha(character, 0f);
        SetAlpha(metalSonicText1, 0f);
        SetAlpha(metalSonicText2, 0f);
        SetAlpha(rebootedText, 0f);
        menuButtons.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        // 2. Fade in nhân vật và chữ METAL SONIC
        yield return FadeInTogether(character, metalSonicText1, metalSonicText2, fadeInDuration);

        yield return new WaitForSeconds(0.5f);

        // 3. White flash
        yield return WhiteFlash();

        // 4. Hiện blue background, chữ REBOOTED và menu buttons cùng lúc
        menuButtons.SetActive(true);
        StartCoroutine(FadeIn(blueBackground, 0.5f));
        yield return FadeIn(rebootedText, 0.5f);

        // 5. Bắt đầu spawn ngôi sao
        if (starSpawner) 
        {
            starSpawner.StartSpawning();
        }
    }

    private IEnumerator FadeIn(Image img, float duration)
    {
        float elapsed = 0f;
        Color col = img.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            col.a = Mathf.Lerp(0f, 1f, elapsed / duration);
            img.color = col;
            yield return null;
        }

        col.a = 1f;
        img.color = col;
    }

    private IEnumerator FadeInTogether(Image img1, Image img2, Image img3, float duration)
    {
        float elapsed = 0f;
        Color col1 = img1.color;
        Color col2 = img2.color;
        Color col3 = img3.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            
            col1.a = alpha;
            img1.color = col1;
            
            col2.a = alpha;
            img2.color = col2;
            
            col3.a = alpha;
            img3.color = col3;
            
            yield return null;
        }

        col1.a = 1f;
        img1.color = col1;
        col2.a = 1f;
        img2.color = col2;
        col3.a = 1f;
        img3.color = col3;
    }

    private IEnumerator WhiteFlash()
    {
        SetAlpha(blackScreen, 1f);
        blackScreen.color = Color.white;

        yield return new WaitForSeconds(whiteFlashDuration);

        // Giữ màu đen với alpha = 1 (không ẩn blackScreen)
        blackScreen.color = Color.black;
        SetAlpha(blackScreen, 1f);
    }

    private void SetAlpha(Image img, float alpha)
    {
        if (img == null) return;
        Color col = img.color;
        col.a = alpha;
        img.color = col;
    }
}