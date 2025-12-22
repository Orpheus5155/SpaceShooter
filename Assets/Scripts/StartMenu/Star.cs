using UnityEngine;
using UnityEngine.UI;

public class Star : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image image;
    private float speed;
    private float fadeOutDistance;
    private float screenWidth;
    private Color originalColor;

    public void Initialize(float speed, float fadeOutDistance, float screenWidth)
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        this.speed = speed;
        this.fadeOutDistance = fadeOutDistance;
        this.screenWidth = screenWidth;
        this.originalColor = image.color;
    }

    private void Update()
    {
        if (rectTransform == null) return;

        Vector2 pos = rectTransform.anchoredPosition;
        pos.x -= speed * Time.deltaTime;
        rectTransform.anchoredPosition = pos;

        float leftEdge = -screenWidth / 2;
        float distanceToEdge = pos.x - leftEdge;
        
        if (distanceToEdge < fadeOutDistance)
        {
            float alpha = Mathf.Clamp01(distanceToEdge / fadeOutDistance);
            Color col = originalColor;
            col.a = originalColor.a * alpha;
            image.color = col;
        }

        if (pos.x < leftEdge - 100f)
        {
            Destroy(gameObject);
        }
    }
}