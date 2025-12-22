using System.Collections;
using UnityEngine;

namespace SpaceShooter
{
    /// <summary>
    /// Powerups component for the player. Currently implements a one-time Shield
    /// and is future-ready to host additional effects.
    /// </summary>
    [DisallowMultipleComponent]
    public class Powerups : MonoBehaviour
    {
        [Header("Shield Visuals")]
        [Tooltip("Assign the Shield GameObject (contains a SpriteRenderer). It will be instantiated and parented.")]
        public GameObject shieldVisualObject;

        [Header("Shield Behavior")]
        public float shieldFlickerDuration = 1.0f;
        public float shieldFlickerFrequency = 20f;
        public bool shieldActivateOnEnable = false;
        public bool shieldDestroyProjectilesOnContact = true;
        public string[] shieldDamagingTags = new string[] { "Enemy" };

        public bool ShieldActive => _shieldActive;
        public bool ShieldConsuming => _shieldConsuming;

        private bool _shieldActive;
        private bool _shieldConsuming;
        private GameObject _shieldGO;
        private SpriteRenderer _shieldSR;
        private Coroutine _shieldConsumeRoutine;

        void Awake()
        {
            EnsureShieldVisual();
            SetShieldVisualEnabled(false);
        }

        void OnEnable()
        {
            if (shieldActivateOnEnable)
            {
                ActivateShield();
            }
        }

        // ===== Shield API =====
        public void ActivateShield()
        {
            if (_shieldActive || _shieldConsuming) return;
            _shieldActive = true;
            SetShieldVisualEnabled(true);
        }

        public bool TryConsumeShield()
        {
            if (_shieldConsuming) return true;
            if (!_shieldActive) return false;
            StartShieldConsume();
            return true;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!_shieldActive) return;
            if (IsDamaging(collision.collider))
            {
                if (_shieldConsuming)
                {
                    BlockContact(collision.collider);
                    return;
                }
                HandleContact(collision.collider);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!_shieldActive) return;
            if (IsDamaging(other))
            {
                if (_shieldConsuming)
                {
                    BlockContact(other);
                    return;
                }
                HandleContact(other);
            }
        }

        private void HandleContact(Collider2D other)
        {
            if (shieldDestroyProjectilesOnContact && other != null)
            {
                if (HasAnyTag(other.gameObject, shieldDamagingTags))
                {
                    var rb = other.attachedRigidbody;
                    if (rb != null)
                    {
                        Destroy(other.gameObject);
                    }
                }
            }

            StartShieldConsume();
        }

        private void BlockContact(Collider2D other)
        {
            if (!shieldDestroyProjectilesOnContact || other == null) return;
            if (HasAnyTag(other.gameObject, shieldDamagingTags))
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
            if (HasAnyTag(col.gameObject, shieldDamagingTags)) return true;
            var hasDamage = col.GetComponent("Damage") != null || col.GetComponent("Projectile") != null;
            return hasDamage;
        }

        private bool HasAnyTag(GameObject go, string[] tags)
        {
            if (go == null || tags == null) return false;
            var currentTag = go.tag;
            foreach (var t in tags)
            {
                if (!string.IsNullOrEmpty(t) && currentTag == t)
                    return true;
            }
            return false;
        }

        private void StartShieldConsume()
        {
            _shieldConsuming = true;
            if (_shieldConsumeRoutine != null)
            {
                StopCoroutine(_shieldConsumeRoutine);
            }
            _shieldConsumeRoutine = StartCoroutine(ShieldConsumeRoutine());
        }

        private IEnumerator ShieldConsumeRoutine()
        {
            float t = 0f;
            SetShieldVisualEnabled(true);
            while (t < shieldFlickerDuration)
            {
                t += Time.deltaTime;
                if (_shieldSR != null)
                {
                    bool on = Mathf.FloorToInt(t * shieldFlickerFrequency) % 2 == 0;
                    _shieldSR.enabled = on;
                }
                yield return null;
            }

            _shieldActive = false;
            _shieldConsuming = false;
            SetShieldVisualEnabled(false);
            _shieldConsumeRoutine = null;
        }

        public void Anim_SetSortingOrder0()
        {
            if (_shieldSR != null) _shieldSR.sortingOrder = 0;
        }

        public void Anim_SetSortingOrder1()
        {
            if (_shieldSR != null) _shieldSR.sortingOrder = 1;
        }

        private void EnsureShieldVisual()
        {
            if (_shieldGO != null) return;

            if (shieldVisualObject == null)
            {
                Debug.LogError("Powerups requires a shieldVisualObject assigned in the Inspector for shield functionality.");
                return;
            }

            _shieldGO = Instantiate(shieldVisualObject);
            _shieldGO.name = "ShieldVisual";
            _shieldGO.transform.SetParent(transform, false);
            _shieldGO.transform.localPosition = Vector3.zero;

            _shieldSR = _shieldGO.GetComponent<SpriteRenderer>();
            if (_shieldSR == null)
            {
                _shieldSR = _shieldGO.AddComponent<SpriteRenderer>();
            }

            if (_shieldGO.GetComponent<ShieldVisualEvents>() == null)
            {
                _shieldGO.AddComponent<ShieldVisualEvents>();
            }

            _shieldSR.sortingOrder = 10;
            _shieldSR.enabled = false;
        }

        private void SetShieldVisualEnabled(bool enabled)
        {
            if (_shieldSR != null)
            {
                _shieldSR.enabled = enabled;
            }
            else if (_shieldGO != null)
            {
                _shieldGO.SetActive(enabled);
            }
        }
    }
}
