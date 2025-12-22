using UnityEngine;
using UnityEngine.InputSystem;

public partial class Ship : MonoBehaviour
{
    public bool canControl = false; 

    Gun[] guns;

    // thiết lập thông số
    [SerializeField] float moveSpeed = 15;
    int shootCooldownFrames = 0;
    bool moveUp;
    bool moveDown;
    bool moveLeft;
    bool moveRight;
    bool speedUp;
    bool shoot;

    AudioManager audioManager;
    [Header("Stun Settings")]
    [SerializeField] private float stunDuration = 0.5f;
    [SerializeField] private float stunFlickerFrequency = 20f;
    [SerializeField] private float knockbackDistance = 1.5f;
    [Tooltip("Movement speed multiplier applied during stun (flicker duration). 0.5 = 50% speed.")]
    [SerializeField] private float stunMoveMultiplier = 0.75f;
    private bool _isStunned = false;
    private Coroutine _stunRoutine;

    [Header("Damage Animation")]
    [Tooltip("Animator containing Metal_Damage and Idle states. If not assigned, tries to find one under this Ship.")]
    [SerializeField] private Animator shipAnimator;
    [SerializeField] private int animatorLayer = 0;
    [SerializeField] private string damageStateName = "Metal_Damage";
    [SerializeField] private string idleStateName = "Metal_Idle1";

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        // Ensure LivesManager exists
        if (LivesManager.Instance == null)
        {
            var go = new GameObject("LivesManager");
            go.AddComponent<LivesManager>();
        }

        // Ensure AsteroidBreakVFXManager exists
        if (AsteroidBreakVFXManager.Instance == null)
        {
            var vfx = new GameObject("AsteroidBreakVFX");
            vfx.AddComponent<AsteroidBreakVFXManager>();
        }

        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.RegisterPlayer(this);
        }

        if (shipAnimator == null)
        {
            shipAnimator = GetComponentInChildren<Animator>(true);
        }

        // Ensure StarBurstManager exists
        if (StarBurstManager.Instance == null)
        {
            var existing = UnityEngine.Object.FindFirstObjectByType<StarBurstManager>();
            if (existing == null)
            {
                var go = new GameObject("StarBurstManager");
                go.AddComponent<StarBurstManager>();
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        guns = transform.GetComponentsInChildren<Gun>();
    }

    // Update is called once per frame   
    void Update()
    {
        if (!canControl) return; 

        moveUp = Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed;
        moveDown = Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed;
        moveLeft = Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed;
        moveRight = Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed;
        speedUp = Keyboard.current.shiftKey.isPressed;
        shoot = Keyboard.current.spaceKey.isPressed;
        
        // check đạn bắn mỗi 0.2s
        if (shootCooldownFrames > 0)
        {
            shootCooldownFrames--;
        }
        
        bool canShootNow = (InvincibilityManager.Instance == null || !InvincibilityManager.Instance.IsInvincible);
        if (shoot && canShootNow && shootCooldownFrames == 0)
        {
            shootCooldownFrames = 18; // 12@60 frame = 0.2s
            foreach(Gun gun in guns)
            {
                gun.Shoot();
                audioManager.PlaySFX(audioManager.gunshot);
            }
        }
    }

    private void FixedUpdate()
    {
         if (!canControl) return; 
         
        Vector2 pos = transform.position;

        float moveAmount = moveSpeed * Time.fixedDeltaTime;
        if (speedUp)
        {
            moveAmount *= 1.5f;
        }

        // During stun, do not block movement completely; slow it by 50%.
        if (_isStunned)
        {
            moveAmount *= Mathf.Clamp01(stunMoveMultiplier);
        }

        Vector2 move = Vector2.zero;

        if (moveUp)
        {
            move.y += moveAmount;
        }
        if (moveDown)
        {
            move.y -= moveAmount;
        }
        if (moveLeft)
        {
            move.x -= moveAmount;
        }
        if (moveRight)
        {
            move.x += moveAmount;
        }

        // sửa tốc độ di chuyển chéo
        float moveMagnitude = Mathf.Sqrt(move.x * move.x + move.y * move.y);
        if (moveMagnitude > moveAmount)
        {
            float ratio = moveAmount / moveMagnitude;
            move *= ratio;
        }

        Debug.Log(move);
        Debug.Log(moveAmount);

        // boundary play field
        pos += move;
        if (pos.x <= 1.5f)
        {
            pos.x = 1.5f;
        }
        if (pos.x >= 16f)
        {
            pos.x = 16f;
        }
        if (pos.y <= 1)
        {
            pos.y = 1;
        }
        if (pos.y >= 9)
        {
            pos.y = 9;
        }

        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        Debug.Log($"Ship collision detected with: {collision.gameObject.name}");

        // Ignore damage/collisions while a death sequence is active
        if (LivesManager.Instance != null && LivesManager.Instance.IsDeathSequenceActive)
            return;
        
        // Check for collectible items (stars)
        Collectible collectible = collision.GetComponent<Collectible>();
        if (collectible != null)
        {
            // During invincibility: ensure score is added
            if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            {
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(10, collectible.transform.position);
                }
            }
            // Collectible will handle score and destroy itself
            return;
        }

        // During flickering (stun duration), the player is invulnerable.
        // Still allow collectibles above; everything else is ignored.
        if (_isStunned)
        {
            // Prevent enemy bullets from repeatedly colliding while stunned.
            Bullet b = collision.GetComponent<Bullet>();
            if (b != null && b.isEnemy)
            {
                Destroy(b.gameObject);
            }
            return;
        }
        
        // Check for enemy bullets
        Bullet bullet = collision.GetComponent<Bullet>();
        if (bullet != null)
        {
            if (bullet.isEnemy)
            {
                // During invincibility: bullets add score and do not damage
                if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
                {
                    if (ScoreManager.Instance != null)
                    {
                        ScoreManager.Instance.AddScore(5, bullet.transform.position);
                    }
                    Destroy(bullet.gameObject);
                    return;
                }
                // Enemy bullet: consume shield if present; else burst stars
                var shield = GetComponent<SpaceShooter.PlayerShield>();
                if (shield != null && shield.TryConsumeShield())
                {
                    // Shield absorbed hit
                    Destroy(bullet.gameObject);
                    return;
                }

                // Ring rule: player only dies when taking damage while having 0 rings.
                if (LivesManager.Instance != null && LivesManager.Instance.TryConsumeRingsOnHit(transform))
                {
                    StartStun();
                    Destroy(bullet.gameObject);
                    return;
                }

                // Fatal damage
                if (LivesManager.Instance != null)
                {
                    LivesManager.Instance.HandlePlayerFatalDamage(this);
                }
                Destroy(bullet.gameObject);
                return;
            }
        }

        // === ONE-HIT ENEMY: CHẠM LÀ CHẾT (TRỪ KHI INVINCIBLE / SHIELD) ===
    OneHitEnemy oneHit = collision.GetComponent<OneHitEnemy>();
    if (oneHit != null)
    {
        // Nếu đang invincible thì bỏ qua va chạm
        if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            return;

        // Nếu có shield và shield chặn được
        var shield = GetComponent<SpaceShooter.PlayerShield>();
        if (shield != null && shield.TryConsumeShield())
        {
            // Shield ăn đòn, player không chết, tên lửa vẫn bay tiếp
            return;
        }

        // Ring rule: player only dies when taking damage while having 0 rings.
        if (LivesManager.Instance != null && LivesManager.Instance.TryConsumeRingsOnHit(transform))
        {
            StartStun();
            return;
        }

        // Fatal damage
        if (LivesManager.Instance != null)
        {
            LivesManager.Instance.HandlePlayerFatalDamage(this);
        }
        }

        // Check for destructible enemies/asteroids
        Destructible destructible = collision.GetComponent<Destructible>();
        if (destructible != null)
        {
            // Check if this is an asteroid by name
            string objName = destructible.gameObject.name.ToLower();
            bool isAsteroid = objName.Contains("asteroid");
        
            int damage = GetCollisionDamage(destructible.gameObject);
            // During invincibility: award score and destroy without damage
            if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            {
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(Mathf.Max(1, damage) * 10, destructible.transform.position);
                }
                if (isAsteroid)
                {
                    var clip = audioManager.asteroidDestroy != null ? audioManager.asteroidDestroy : audioManager.enemyDestroy;
                    if (clip != null) audioManager.PlaySFX(clip);
                }
                audioManager.PlaySFX(audioManager.enemyDestroy);
                Destroy(destructible.gameObject);
                return;
            }
            
            // Consume shield if present; else burst stars
            var shield = GetComponent<SpaceShooter.PlayerShield>();
            if (shield != null && shield.TryConsumeShield())
            {
                Destroy(destructible.gameObject);
                return;
            }

            // Asteroid breaking VFX on damaging contact
            if (isAsteroid)
            {
                int pieces = GetAsteroidBreakPieceCount(destructible.gameObject.name);
                if (AsteroidBreakVFXManager.Instance != null)
                {
                    AsteroidBreakVFXManager.Instance.SpawnBreakPieces(destructible.transform.position, pieces);
                }
            }

            // Ring rule: player only dies when taking damage while having 0 rings.
            if (LivesManager.Instance != null && LivesManager.Instance.TryConsumeRingsOnHit(transform))
            {
                StartStun();
                if (isAsteroid)
                {
                    var clip = audioManager.asteroidDestroy != null ? audioManager.asteroidDestroy : audioManager.enemyDestroy;
                    if (clip != null) audioManager.PlaySFX(clip);
                }
                Destroy(destructible.gameObject);
                return;
            }

            // Fatal damage
            if (LivesManager.Instance != null)
            {
                LivesManager.Instance.HandlePlayerFatalDamage(this);
            }
        
            Destroy(destructible.gameObject);
        }

        

    }

    // Handle non-trigger collisions the same as triggers (e.g., BulletType2 using non-trigger collider)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleChildTriggerEnter(collision.collider);
    }

    // Called by ShipColliderForwarder when the child collider detects a trigger
    public void HandleChildTriggerEnter(Collider2D collision)
    {
        OnTriggerEnter2D(collision);
    }
    
    private int GetCollisionDamage(GameObject obj)
    {
        // Determine damage based on object name
        string objName = obj.name.ToLower();
        // Check AsteroidSmall BEFORE generic "asteroid" to avoid false matches
        if (objName.Contains("asteroidsmall"))
        {
            return 3; // AsteroidSmall deals 3 damage
        }
        else if (objName.Contains("asteroidnormal"))
        {
            return 5; // AsteroidNormal deals 5 damage
        }
        else if (objName.Contains("asteroid"))
        {
            return 7; // Asteroid (large) deals 7 damage
        }
        else if (objName.Contains("enemytype1") || objName.Contains("smallenemy"))
        {
            return 4; // EnemyType1 deals 4 damage
        }
        else if (objName.Contains("enemytype2") || objName.Contains("bigenemy"))
        {
            return 6; // EnemyType2 deals 6 damage
        }
        return 3;
    }

    private int GetAsteroidBreakPieceCount(string objName)
    {
        if (string.IsNullOrEmpty(objName))
            return 6;

        string lower = objName.ToLower();
        if (lower.Contains("asteroidsmall"))
            return 2;
        if (lower.Contains("asteroidnormal"))
            return 4;

        // Default (big)
        return 6;
    }
}

// Ship stun helpers
public partial class Ship
{
    private void StartStun()
    {
        if (_isStunned)
            return;

        // No damage reaction while invincibility is active.
        if (InvincibilityManager.Instance != null && InvincibilityManager.Instance.IsInvincible)
            return;

        if (_stunRoutine != null)
        {
            StopCoroutine(_stunRoutine);
        }
        _stunRoutine = StartCoroutine(StunRoutine());
    }

    private System.Collections.IEnumerator StunRoutine()
    {
        _isStunned = true;

        // Animation: Any State -> Metal_Damage (for flicker duration)
        TryPlayState(shipAnimator, damageStateName);

        // Push back immediately to the left and clamp to playfield
        Vector3 pos = transform.position;
        pos.x -= knockbackDistance;
        if (pos.x < 1.5f) pos.x = 1.5f; // match boundary
        transform.position = pos;

        // Flicker sprites
        var allSprites = GetComponentsInChildren<SpriteRenderer>(true);
        float t = 0f;
        while (t < stunDuration)
        {
            t += Time.deltaTime;
            bool on = Mathf.FloorToInt(t * stunFlickerFrequency) % 2 == 0;
            for (int i = 0; i < allSprites.Length; i++)
            {
                var sr = allSprites[i];
                if (sr == null) continue;
                // avoid enabling shield visual inadvertently by name check
                bool isShieldVisual = sr.gameObject.name != null && sr.gameObject.name.Contains("ShieldVisual");
                if (!isShieldVisual)
                {
                    sr.enabled = on;
                }
            }
            yield return null;
        }

        // Ensure sprites visible
        for (int i = 0; i < allSprites.Length; i++)
        {
            var sr = allSprites[i];
            if (sr == null) continue;
            bool isShieldVisual = sr.gameObject.name != null && sr.gameObject.name.Contains("ShieldVisual");
            if (!isShieldVisual)
            {
                sr.enabled = true;
            }
        }

        // Animation: return to Idle (unless invincibility took over)
        if (InvincibilityManager.Instance == null || !InvincibilityManager.Instance.IsInvincible)
        {
            TryPlayState(shipAnimator, idleStateName);
        }

        _isStunned = false;
        _stunRoutine = null;
    }

    private bool TryPlayState(Animator animator, string stateName)
    {
        if (animator == null) return false;
        if (string.IsNullOrWhiteSpace(stateName)) return false;
        if (animatorLayer < 0) return false;

        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(animatorLayer, hash))
            return false;

        animator.Play(hash, animatorLayer, 0f);
        return true;
    }
}
