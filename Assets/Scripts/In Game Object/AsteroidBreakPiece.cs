using UnityEngine;

public class AsteroidBreakPiece : MonoBehaviour
{
    [SerializeField] private float lifetime = 1.5f;
    [SerializeField] private float flipRate = 18f;
    [SerializeField] private Vector2 velocity = new Vector2(-2.5f, 0.5f);
    [SerializeField] private float drag = 2.0f;

    private SpriteRenderer _sr;
    private float _t;
    private float _flipT;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Vector2 initialVelocity, float pieceLifetime, float flipPerSecond)
    {
        velocity = initialVelocity;
        lifetime = Mathf.Max(0.05f, pieceLifetime);
        flipRate = Mathf.Max(0f, flipPerSecond);
    }

    private void Update()
    {
        _t += Time.deltaTime;
        if (_t >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        // Move with simple damping
        velocity = Vector2.Lerp(velocity, Vector2.zero, drag * Time.deltaTime);
        transform.position += (Vector3)(velocity * Time.deltaTime);

        // Rapid upside-down flip effect
        if (_sr != null && flipRate > 0f)
        {
            _flipT += Time.deltaTime * flipRate;
            bool flip = Mathf.FloorToInt(_flipT) % 2 == 0;
            _sr.flipY = flip;
        }
    }
}
