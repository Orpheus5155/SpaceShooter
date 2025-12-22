using UnityEngine;
using SpaceShooter;

public class Collectible : MonoBehaviour
{
    [SerializeField] private int scoreValue = 75;
    [SerializeField] private int starCount = 1;
    public GameObject starCollect;
    Rigidbody2D rb;
    private AudioManager audioManager;
    bool hasTarget;
    Vector3 targetPosition;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private bool enableAutoCollectWhenTargeted = true;
    [SerializeField] private float autoCollectDistance = 0.6f;
    
    private void Awake() {
        rb = GetComponent<Rigidbody2D>();

        var audioGO = GameObject.FindGameObjectWithTag("Audio");
        audioManager = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
    }

    [Tooltip("If the collider belongs to a MagnetAttractor, ignore collection and let attraction handle movement.")]
    public bool ignoreMagnetColliders = true;

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        // If this collision comes from a magnet collider, do not collect
        if (ignoreMagnetColliders)
        {
            // Only ignore when the collider itself (or its same GameObject) has MagnetAttractor.
            // This prevents ignoring Ship's child collider just because the player has a MagnetAttractor somewhere up the hierarchy.
            var magnet = collision.GetComponent<MagnetAttractor>();
            if (magnet != null)
            {
                // Attraction collider: only set target in MagnetAttractor, skip collection here
                return;
            }
        }

        // Check if collided with player (supports child collider via GetComponentInParent)
        Ship ship = collision.GetComponentInParent<Ship>();
        
        if (ship != null)
        {
            
            Collect();
        }
    }

    private void FixedUpdate() 
    {
        if(hasTarget)
        {
            Vector2 targetDirection = (targetPosition - transform.position).normalized;
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(targetDirection.x, targetDirection.y) * moveSpeed;
            }
            else
            {
                // Fallback: move transform if no Rigidbody2D
                transform.position += (Vector3)(targetDirection * moveSpeed * Time.deltaTime);
            }

            if (enableAutoCollectWhenTargeted)
            {
                float dist = Vector3.Distance(transform.position, targetPosition);
                if (dist <= autoCollectDistance)
                {
                    Collect();
                }
            }
        }
    }

    public void SetTarget(Vector3 position)
    {
        targetPosition = position;
        hasTarget = true;
    }

    private void Collect()
    {
        if (audioManager != null && audioManager.ringCollect != null)
        {
            audioManager.PlaySFX(audioManager.ringCollect);
        }
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue, transform.position);
        }
        if (StarCounter.Instance != null)
        {
            StarCounter.Instance.AddStars(starCount);
        }
        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.AddRings(starCount);
        }
        if (starCollect != null)
        {
            Instantiate(starCollect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
