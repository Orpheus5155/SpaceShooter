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
            if (!string.IsNullOrEmpty(collectorTag) && !other.CompareTag(collectorTag))
                return;

            var shield = other.GetComponent<PlayerShield>();
            if (shield == null)
            {
                var psGO = GameObject.FindGameObjectWithTag("Player");
                if (psGO != null) shield = psGO.GetComponent<PlayerShield>();
            }

            if (shield != null)
            {
                shield.ActivateShield();
                if (destroyOnCollect)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
