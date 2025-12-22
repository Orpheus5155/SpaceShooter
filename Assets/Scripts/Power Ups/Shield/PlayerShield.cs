using System.Collections;
using UnityEngine;

namespace SpaceShooter
{
    /// <summary>
    /// Attach to the player. Provides a one-time shield that
    /// consumes one instance of damage on collision or via API call.
    /// Shows a shield sprite while active, flickers for 1s on consume,
    /// then deactivates.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerShield : MonoBehaviour
    {
        [Header("Visuals")]
        [Tooltip("Assign the existing Shield GameObject (should contain a SpriteRenderer). The script will parent and use this object.")]
        public GameObject shieldVisualObject;

        [Header("Behavior")]
        [Tooltip("Duration in seconds that the shield flickers before disappearing.")]
        public float flickerDuration = 1.0f;

        [Tooltip("Flicker frequency (toggles per second) during consume.")]
        public float flickerFrequency = 20f;

        [Tooltip("If checked, the shield will auto-activate when this component is enabled.")]
        public bool activateOnEnable = false;

        [Tooltip("If true, destroy projectiles on contact when shield is active.")]
        public bool destroyProjectilesOnContact = true;

        [Tooltip("Tags considered damaging on collision. If all use 'Enemy', keep it as single entry.")]
        public string[] damagingTags = new string[] { "Enemy" };

        public bool IsActive => _isActive;
        public bool IsConsuming => _isConsuming;

        private bool _isActive;
        private bool _isConsuming;
        private GameObject _visualGO;
        private SpriteRenderer _sr;
        private Coroutine _consumeRoutine;

        void Awake()
        {
            EnsureVisual();
            SetVisualEnabled(false);
        }

        void OnEnable()
        {
            if (activateOnEnable)
            {
                ActivateShield();
            }
        }

        /// <summary>
        /// Activates the shield if not already active or consuming.
        /// </summary>
        public void ActivateShield()
        {
            if (_isActive || _isConsuming) return;
            _isActive = true;
            SetVisualEnabled(true);
        }

        /// <summary>
        /// Tries to consume the shield, returning true if damage should be negated.
        /// This is the preferred way for external damage systems to check the shield.
        /// </summary>
        public bool TryConsumeShield()
        {
            // While consuming (flickering), shield is still active and blocks damage
            if (_isConsuming) return true;
            if (!_isActive) return false;
            StartConsume();
            return true;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!_isActive) return;
            if (IsDamaging(collision.collider))
            {
                if (_isConsuming)
                {
                    // During flicker, still block hits but don't restart consume
                    BlockContact(collision.collider);
                    return;
                }
                HandleContact(collision.collider);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!_isActive) return;
            if (IsDamaging(other))
            {
                if (_isConsuming)
                {
                    // During flicker, still block hits but don't restart consume
                    BlockContact(other);
                    return;
                }
                HandleContact(other);
            }
        }

        private void HandleContact(Collider2D other)
        {
            // Optionally destroy projectiles (like bullets) to fully negate damage.
            if (destroyProjectilesOnContact && other != null)
            {
                if (HasAnyTag(other.gameObject, damagingTags))
                {
                    // Only destroy if it appears to be a projectile (heuristic: has Rigidbody2D and is not static).
                    var rb = other.attachedRigidbody;
                    if (rb != null)
                    {
                        // Safe destroy; in case object uses pooling, this may be replaced by a pooled despawn.
                        Destroy(other.gameObject);
                    }
                }
            }

            StartConsume();
        }

        private void BlockContact(Collider2D other)
        {
            if (!destroyProjectilesOnContact || other == null) return;
            if (HasAnyTag(other.gameObject, damagingTags))
            {
                var rb = other.attachedRigidbody;
                if (rb != null)
                {
                    Destroy(other.gameObject);
                }
            }
        }

        private bool IsDamaging(Collider2D col)
        {
            if (col == null) return false;
            // Tag-based fallback
            if (HasAnyTag(col.gameObject, damagingTags)) return true;

            // Component-based hint: common names containing "Damage" or "Projectile"
            // This avoids hard dependency on specific scripts. Adjust as needed.
            var hasDamage = col.GetComponent("Damage") != null || col.GetComponent("Projectile") != null;
            return hasDamage;
        }

        private bool HasAnyTag(GameObject go, string[] tags)
        {
            if (go == null || tags == null) return false;
            // Use string comparison to avoid errors when a tag is not defined in Tag Manager
            var currentTag = go.tag; // returns a string (e.g., "Untagged" if none)
            foreach (var t in tags)
            {
                if (!string.IsNullOrEmpty(t) && currentTag == t)
                    return true;
            }
            return false;
        }

        private void StartConsume()
        {
            _isConsuming = true;
            if (_consumeRoutine != null)
            {
                StopCoroutine(_consumeRoutine);
            }
            _consumeRoutine = StartCoroutine(ConsumeRoutine());
        }

        private IEnumerator ConsumeRoutine()
        {
            float t = 0f;
            SetVisualEnabled(true); // ensure visible before flicker
            while (t < flickerDuration)
            {
                t += Time.deltaTime;
                // Toggle visibility rapidly based on frequency
                if (_sr != null)
                {
                    bool on = Mathf.FloorToInt(t * flickerFrequency) % 2 == 0;
                    _sr.enabled = on;
                }
                yield return null;
            }

            // End: disable shield
            _isActive = false;
            _isConsuming = false;
            SetVisualEnabled(false);
            _consumeRoutine = null;
        }

        // Animation Events support: call these from an Animation Clip on the shield visual
        // at specific timestamps to change render order.
        // Example: at 1.0s, call Anim_SetSortingOrder0; at end, call Anim_SetSortingOrder1.
        public void Anim_SetSortingOrder0()
        {
            if (_sr != null) _sr.sortingOrder = 0;
        }

        public void Anim_SetSortingOrder1()
        {
            if (_sr != null) _sr.sortingOrder = 1;
        }

        private void EnsureVisual()
        {
            if (_visualGO != null) return;

            if (shieldVisualObject == null)
            {
                Debug.LogError("PlayerShield requires a shieldVisualObject assigned in the Inspector.");
                return;
            }

            // Instantiate a runtime instance to avoid parenting the prefab asset itself
            _visualGO = Instantiate(shieldVisualObject);
            _visualGO.name = "ShieldVisual"; // clean runtime name
            _visualGO.transform.SetParent(transform, false);
            _visualGO.transform.localPosition = Vector3.zero;

            _sr = _visualGO.GetComponent<SpriteRenderer>();
            if (_sr == null)
            {
                _sr = _visualGO.AddComponent<SpriteRenderer>();
            }

            // Ensure animation events have a receiver on the visual object
            if (_visualGO.GetComponent<ShieldVisualEvents>() == null)
            {
                _visualGO.AddComponent<ShieldVisualEvents>();
            }

            // Render above player but below UI by default
            _sr.sortingOrder = 10;
            _sr.enabled = false;
        }

        private void SetVisualEnabled(bool enabled)
        {
            if (_sr != null)
            {
                _sr.enabled = enabled;
            }
            else if (_visualGO != null)
            {
                _visualGO.SetActive(enabled);
            }
        }
    }
}
