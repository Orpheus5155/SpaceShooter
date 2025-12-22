using UnityEngine;

namespace SpaceShooter
{
    [RequireComponent(typeof(Collider2D))]
    public class ShieldPickup : MonoBehaviour
    {
        [Tooltip("Optional: Limit pickup to objects tagged 'Player'.")]
        public string collectorTag = "Player";

        [Tooltip("Destroy the pickup immediately on collection.")]
        public bool destroyOnCollect = true;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Ignore magnet collider specifically so magnets don't collect this powerup
            var magnet = other.GetComponent<MagnetAttractor>();
            if (magnet != null) return;

            // If a collector tag is specified, accept either the collider's tag or the root's tag.
            if (!string.IsNullOrEmpty(collectorTag))
            {
                bool tagMatches = other.CompareTag(collectorTag) ||
                                  (other.transform.root != null && other.transform.root.CompareTag(collectorTag));
                if (!tagMatches)
                    return;
            }

            // Support child colliders: get PlayerShield from parent hierarchy
            var shield = other.GetComponentInParent<PlayerShield>();
            if (shield == null)
            {
                var psGO = GameObject.FindGameObjectWithTag(collectorTag);
                if (psGO != null) shield = psGO.GetComponent<PlayerShield>();
            }

            if (shield != null)
            {
                shield.ActivateShield();

                var audioGO = GameObject.FindGameObjectWithTag("Audio");
                var audioMgr = audioGO != null ? audioGO.GetComponent<AudioManager>() : null;
                if (audioMgr != null && audioMgr.shieldPickup != null)
                {
                    audioMgr.PlaySFX(audioMgr.shieldPickup);
                }

                if (destroyOnCollect)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
