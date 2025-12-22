using UnityEngine;

public class AsteroidBreakVFXManager : MonoBehaviour
{
    public static AsteroidBreakVFXManager Instance { get; private set; }

    [Header("Sprites")]
    [SerializeField] private Sprite asteroidBreak1;
    [SerializeField] private Sprite asteroidBreak2;

    [Header("Behavior")]
    [SerializeField] private float pieceLifetime = 1.5f;
    [SerializeField] private float flipPerSecond = 18f;
    [SerializeField] private Vector2 speedXRange = new Vector2(-3.5f, -1.0f);
    [SerializeField] private Vector2 speedYRange = new Vector2(-2.0f, 2.0f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Editor convenience: try to auto-assign sprites if missing.
        // In builds, you should assign these in the inspector.
        if (asteroidBreak1 == null || asteroidBreak2 == null)
        {
            TryAutoAssignSpritesInEditor();
        }
    }

    private void TryAutoAssignSpritesInEditor()
    {
#if UNITY_EDITOR
        if (asteroidBreak1 == null)
            asteroidBreak1 = FindSpriteAssetByName("AsteroidBreak1");
        if (asteroidBreak2 == null)
            asteroidBreak2 = FindSpriteAssetByName("AsteroidBreak2");
#endif
    }

#if UNITY_EDITOR
    private static Sprite FindSpriteAssetByName(string spriteName)
    {
        if (string.IsNullOrWhiteSpace(spriteName))
            return null;

        // Exact name search first.
        string[] guids = UnityEditor.AssetDatabase.FindAssets($"{spriteName} t:Sprite");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
            var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null && sprite.name == spriteName)
                return sprite;
        }

        // Fallback: return the first match if exact name wasn't found.
        if (guids.Length > 0)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        return null;
    }
#endif

    public void SpawnBreakPieces(Vector3 origin, int count)
    {
        if (count <= 0)
            return;

        var s1 = asteroidBreak1;
        var s2 = asteroidBreak2;

        // Fallback attempt if not assigned (only works if you place these in a Resources folder)
        if (s1 == null) s1 = Resources.Load<Sprite>("AsteroidBreak1");
        if (s2 == null) s2 = Resources.Load<Sprite>("AsteroidBreak2");

        if (s1 == null && s2 == null)
        {
            Debug.LogWarning("[AsteroidBreakVFXManager] No break sprites assigned/found. Assign AsteroidBreak1/AsteroidBreak2 in the Inspector (recommended), or place sprites in a Resources folder as 'AsteroidBreak1'/'AsteroidBreak2'.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject($"AsteroidBreakPiece_{i}");
            go.transform.SetParent(transform);
            go.transform.position = new Vector3(origin.x, origin.y, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = (Random.value < 0.5f) ? (s1 != null ? s1 : s2) : (s2 != null ? s2 : s1);

            // Keep above most world sprites by default.
            sr.sortingOrder = 50;

            var piece = go.AddComponent<AsteroidBreakPiece>();
            var vel = new Vector2(
                Random.Range(speedXRange.x, speedXRange.y),
                Random.Range(speedYRange.x, speedYRange.y)
            );
            piece.Initialize(vel, pieceLifetime, flipPerSecond);
        }
    }
}
