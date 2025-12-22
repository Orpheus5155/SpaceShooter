using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverAnimationController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image blackScreen;
    [SerializeField] private Image metalCharacter;
    [SerializeField] private CanvasGroup gameOverUI; // Chứa tất cả UI (text + buttons)
    
    [Header("Animation Settings")]
    [SerializeField] private float characterFadeInDuration = 1.5f;
    [SerializeField] private float uiFadeInDuration = 1f;
    [SerializeField] private float delayBeforeCharacter = 0.5f;
    [SerializeField] private float delayBeforeUI = 0.5f;

    private void Start()
    {
        StartCoroutine(PlayGameOverSequence());
    }

    private IEnumerator PlayGameOverSequence()
    {
        // 1. Màn hình đen, ẩn tất cả
        SetAlpha(blackScreen, 1f);
        SetAlpha(metalCharacter, 0f);
        if (gameOverUI != null)
        {
            gameOverUI.alpha = 0f;
        }

        yield return new WaitForSeconds(delayBeforeCharacter);

        // 2. Fade in Metal Sonic
        yield return FadeIn(metalCharacter, characterFadeInDuration);

        yield return new WaitForSeconds(delayBeforeUI);

        // 3. Fade in Game Over UI (text + buttons)
        if (gameOverUI != null)
        {
            yield return FadeInCanvasGroup(gameOverUI, uiFadeInDuration);
        }
    }

    private IEnumerator FadeIn(Image img, float duration)
    {
        if (img == null) yield break;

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

    private IEnumerator FadeInCanvasGroup(CanvasGroup group, float duration)
    {
        if (group == null) yield break;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }

        group.alpha = 1f;
    }

    private void SetAlpha(Image img, float alpha)
    {
        if (img == null) return;
        Color col = img.color;
        col.a = alpha;
        img.color = col;
    }
}
