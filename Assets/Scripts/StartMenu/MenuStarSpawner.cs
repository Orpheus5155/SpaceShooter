using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuStarSpawner : MonoBehaviour
{
    [Header("Star Settings")]
    [SerializeField] private Sprite starSprite;
    [SerializeField] private Color starColor = new Color(0.3f, 0.7f, 1f, 0.8f);
    
    [Header("Spawn Settings")]
    [SerializeField] private float spawnRate = 0.3f;
    [SerializeField] private Vector2 starSizeRange = new Vector2(10f, 30f);
    
    [Header("Movement Settings")]
    [SerializeField] private Vector2 speedRange = new Vector2(100f, 300f);
    [SerializeField] private float fadeOutDistance = 200f;
    
    [Header("Spawn Area")]
    [SerializeField] private float spawnXOffset = 100f;
    [SerializeField] private RectTransform spawnArea; // Kéo BlueBackground vào đây
    
    private RectTransform canvasRect;
    private RectTransform rectTransform;
    private bool isSpawning = false;
    private float canvasWidth;
    private float canvasHeight;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvasRect = canvas.GetComponent<RectTransform>();
            canvasWidth = canvasRect.rect.width;
            canvasHeight = canvasRect.rect.height;
        }
    }

    public void StartSpawning()
    {
        if (isSpawning) return;
        isSpawning = true;
        StartCoroutine(SpawnStars());
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    private IEnumerator SpawnStars()
    {
        while (isSpawning)
        {
            SpawnStar();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    private void SpawnStar()
    {
        if (starSprite == null) return;

        GameObject starObj = new GameObject("Star");
        starObj.transform.SetParent(transform, false);

        Image starImage = starObj.AddComponent<Image>();
        starImage.sprite = starSprite;
        starImage.color = starColor;
        starImage.raycastTarget = false;

        RectTransform starRect = starObj.GetComponent<RectTransform>();
        
        float size = Random.Range(starSizeRange.x, starSizeRange.y);
        starRect.sizeDelta = new Vector2(size, size);

        // Spawn trong vùng giới hạn (BlueBackground) nếu có, nếu không dùng toàn màn hình
        float spawnX = canvasWidth / 2 + spawnXOffset;
        float spawnY;
        
        if (spawnArea != null)
        {
            // Lấy kích thước và vị trí của vùng spawn (BlueBackground)
            float areaHeight = spawnArea.rect.height;
            float areaPosY = spawnArea.anchoredPosition.y;
            
            // Spawn random trong vùng xanh
            float minY = areaPosY - areaHeight / 2;
            float maxY = areaPosY + areaHeight / 2;
            spawnY = Random.Range(minY, maxY);
        }
        else
        {
            // Fallback: spawn toàn màn hình
            spawnY = Random.Range(-canvasHeight / 2, canvasHeight / 2);
        }
        
        starRect.anchoredPosition = new Vector2(spawnX, spawnY);

        float speed = Random.Range(speedRange.x, speedRange.y);

        Star starComponent = starObj.AddComponent<Star>();
        starComponent.Initialize(speed, fadeOutDistance, canvasWidth);
    }
}